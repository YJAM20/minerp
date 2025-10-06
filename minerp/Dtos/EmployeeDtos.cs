using System.ComponentModel.DataAnnotations;

namespace MiniERP.Dtos;

public class EmployeeCreateDto
{
    [Required, StringLength(120)]
    public string FullName { get; set; } = default!;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; set; } = default!;

    [Range(0, 1000000)]
    public decimal Salary { get; set; }
}

public class EmployeeUpdateDto : EmployeeCreateDto
{
    [Required]
    public int Id { get; set; }
}
