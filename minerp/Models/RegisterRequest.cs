using System.ComponentModel.DataAnnotations;

namespace MiniERP.Models;

public class RegisterRequest
{
    public int Id { get; set; }

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = default!;

    [Required, StringLength(100)]
    public string FirstName { get; set; } = default!;

    [Required, StringLength(100)]
    public string LastName { get; set; } = default!;

    [Required, StringLength(100)]
    public string DesiredRole { get; set; } = "Employee";

    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public bool Approved { get; set; } = false;
    public string? ApprovedByUserId { get; set; }
    public DateTime? ApprovedUtc { get; set; }
}
