namespace MiniERP.Infrastructure;

public static class Policies
{
    public const string RequireConfirmedAndActive = "RequireConfirmedAndActive";
    public const string AdminWith2FA = "AdminWith2FA";
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Manager = "Manager";
    public const string User = "User";
}
