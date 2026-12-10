
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace PerfintHealthcareApp.Models
{
    public class Product
    {
        public int ProductId { get; set; }

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; } = "";

        [Required]
        [StringLength(100)]
        public string ProductName { get; set; } = "";

        [StringLength(250)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; }

        public List<Component> Components { get; set; } = new();

        public decimal TotalComponentCost =>
            Components.Sum(c => c.TotalCost);
    }
}
