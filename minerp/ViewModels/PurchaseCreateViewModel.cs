using System.ComponentModel.DataAnnotations;

namespace MiniERP.ViewModels
{
    public class PurchaseCreateViewModel
    {
        public int Id { get; set; }

        [Required] public int SupplierId { get; set; }
        public int? EmployeeId { get; set; }

        [Required] public DateTime PurchaseDate { get; set; } = DateTime.Now;

        [MaxLength(500)] public string? Notes { get; set; }

        [MinLength(1, ErrorMessage = "Add at least one item")]
        public List<PurchaseItemViewModel> Items { get; set; } = new();
    }

    public class PurchaseItemViewModel
    {
        [Required] public int ProductId { get; set; }
        [Range(1, int.MaxValue)] public int Quantity { get; set; } = 1;
        [Range(0, double.MaxValue)] public decimal UnitPrice { get; set; }
        [Range(0, double.MaxValue)] public decimal Discount { get; set; } = 0m;

        public decimal LineTotal => (UnitPrice * Quantity) - Discount;
    }
}
