
using System.ComponentModel.DataAnnotations;

namespace PerfintHealthcareApp.Models
{
    public class Component
    {
        public int ComponentId { get; set; }

        public int ProductId { get; set; }

        [Required]
        [StringLength(100)]
        public string ComponentName { get; set; } = "";

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than zero.")]
        public int Quantity { get; set; }

        [Range(typeof(decimal), "0", "9999999999999999",
            ErrorMessage = "Unit cost cannot be negative.")]
        public decimal UnitCost { get; set; }

        public Product? Product { get; set; }

        // Calculate component cost
        public decimal TotalCost => Quantity * UnitCost;
    }
}
