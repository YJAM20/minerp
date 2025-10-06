using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MiniERP.Data;
using MiniERP.Infrastructure;
using MiniERP.Infrastructure.Audit;
using MiniERP.Infrastructure.Options;
using MiniERP.Models;
using MiniERP.Services;
using System;
using System.Data;
using System.Text;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// ---- Options (validated) ----
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .ValidateDataAnnotations()
    .Validate(o => !string.IsNullOrWhiteSpace(o.SigningKey), "Jwt:SigningKey is required")
    .ValidateOnStart();

builder.Services.AddOptions<CorsOptions>()
    .Bind(builder.Configuration.GetSection("Cors"))
    .ValidateDataAnnotations()
    .Validate(o => o.AllowedOrigins?.Count > 0, "At least one allowed origin is required.")
    .ValidateOnStart();

builder.Services.AddOptions<AuditOptions>()
    .Bind(builder.Configuration.GetSection("Audit"))
    .ValidateDataAnnotations()
    .ValidateOnStart();

// ---- DbContext ----
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    var cs = builder.Configuration.GetConnectionString("Default")
             ?? throw new InvalidOperationException("Missing connection string: Default");
    opt.UseNpgsql(cs); // Change provider as needed
});

// ---- Identity ----
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opt =>
{
    opt.SignIn.RequireConfirmedEmail = true;
    opt.User.RequireUniqueEmail = true;
    opt.Lockout.MaxFailedAccessAttempts = 5;
    opt.Password.RequireDigit = true;
    opt.Password.RequireUppercase = true;
    opt.Password.RequiredLength = 12;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ---- 2FA policy for Admin ----
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy(Policies.RequireConfirmedAndActive, p =>
        p.RequireAuthenticatedUser()
         .RequireClaim("is_active", "true")
         .RequireClaim("email_confirmed", "true"));

    o.AddPolicy(Policies.AdminWith2FA, p =>
        p.RequireRole(Roles.Admin)
         .RequireClaim("amr", "mfa")); // require multi-factor auth
});

// ---- JWT ----
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer((sp, o) =>
{
    var jwt = sp.GetRequiredService<IOptions<JwtOptions>>().Value;
    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SigningKey));
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.FromMinutes(1),
        ValidIssuer = jwt.Issuer,
        ValidAudience = jwt.Audience,
        IssuerSigningKey = key
    };
});

// ---- MVC & API ----
builder.Services.AddControllersWithViews(opt =>
{
    opt.Filters.Add<AutoValidateAntiforgeryTokenAttribute>(); // MVC only
    opt.Filters.Add<AuditActionFilter>(); // safe, redacted audit logging
}).AddJsonOptions(o =>
{
    o.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Keep for dev/ops; secure in prod with auth.

// ---- CORS ----
builder.Services.AddCors();

// ---- Rate limiting (basic) ----
builder.Services.AddRateLimiter(l =>
{
    l.AddFixedWindowLimiter("fixed", options =>
    {
        options.Window = TimeSpan.FromSeconds(10);
        options.PermitLimit = 100;
        options.QueueLimit = 0;
    });
});

// ---- Observability & Logging ----
// You can wire Serilog/OpenTelemetry externally. We include correlation ID and structured logging.
builder.Services.AddHttpContextAccessor();

// ---- Services ----
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddScoped<ISalesService, SalesService>();
builder.Services.AddScoped<IPurchaseService, PurchaseService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IUnitOfWork, EfUnitOfWork>();

// ---- Antiforgery cookie config (MVC) ----
builder.Services.AddAntiforgery(o =>
{
    o.HeaderName = "X-CSRF-TOKEN";
    o.Cookie.SameSite = SameSiteMode.Lax;
    o.Cookie.HttpOnly = true;
    o.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

var app = builder.Build();

// ---- Security headers / CSP ----
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Content-Type-Options"] = "nosniff";
    ctx.Response.Headers["X-Frame-Options"] = "DENY";
    ctx.Response.Headers["Referrer-Policy"] = "no-referrer";
    ctx.Response.Headers["Permissions-Policy"] = "geolocation=(), microphone=(), camera=()";

    // CSP: adjust if you load from CDNs; prefer self-hosted assets
    ctx.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; script-src 'self' 'nonce-__CSP_NONCE__'; style-src 'self'; img-src 'self' data:; font-src 'self'; object-src 'none'; frame-ancestors 'none'; base-uri 'self'";

    await next();
});

// ---- Correlation ID ----
app.UseMiddleware<CorrelationIdMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Error"); // Razor error page
    app.UseHsts();
}

// ---- ProblemDetails for API ----
app.UseMiddleware<ProblemDetailsMiddleware>();

// ---- HTTPS ----
app.UseHttpsRedirection();

// ---- Static ----
app.UseStaticFiles();

// ---- CORS ----
app.UseCors(policyBuilder =>
{
    var cors = app.Services.GetRequiredService<IOptions<CorsOptions>>().Value;
    policyBuilder
        .WithOrigins(cors.AllowedOrigins.ToArray())
        .WithMethods("GET", "POST", "PUT", "DELETE", "PATCH", "OPTIONS")
        .WithHeaders("Content-Type", "Authorization", "X-CSRF-TOKEN", "X-Correlation-ID")
        .WithExposedHeaders("X-Total-Count", "X-Correlation-ID")
        .DisallowCredentials(); // tighten unless truly needed
});

// ---- Routing/Auth ----
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ---- DB migration gate (NEVER auto-run in prod). Use guarded switch.
if (app.Environment.IsDevelopment() && builder.Configuration.GetValue("Dev:ApplyMigrations", false))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
    await DevSeeder.SeedAsync(scope.ServiceProvider); // dev-only; no secrets
}

app.Run();
