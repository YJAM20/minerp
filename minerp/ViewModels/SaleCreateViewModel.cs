using System.ComponentModel.DataAnnotations;

namespace MiniERP.ViewModels
{
    public class SaleCreateViewModel
    {
        public int Id { get; set; }

        [Required] public int CustomerId { get; set; }
        public int? EmployeeId { get; set; }

        [Required] public DateTime SaleDate { get; set; } = DateTime.Now;

        [MaxLength(500)] public string? Notes { get; set; }

        [MinLength(1, ErrorMessage = "Add at least one item")]
        public List<SaleItemViewModel> Items { get; set; } = new();
    }

    public class SaleItemViewModel
    {
        [Required] public int ProductId { get; set; }
        [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
        [Range(0, double.MaxValue)] public decimal UnitPrice { get; set; }
        [Range(0, double.MaxValue)] public decimal Discount { get; set; } = 0m;

        public decimal LineTotal => (UnitPrice * Quantity) - Discount;
    }
}
