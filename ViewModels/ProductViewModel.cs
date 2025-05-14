using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.ViewModels
{
    public class ProductViewModel
    {
        public Guid? Id { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 3)]
        public string? Name { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Description")]
        [StringLength(2000, ErrorMessage = "The {0} must be at max {1} characters long.")]
        public string? Description { get; set; }

        [Required]
        [Display(Name = "Production Date")]
        [DataType(DataType.Date)]
        public DateTime ProductionDate { get; set; } = DateTime.Today;

        [Display(Name = "Price (ZAR)")]
        [DataType(DataType.Currency)]
        [Range(0, 1000000, ErrorMessage = "Price must be between 0 and 1,000,000 ZAR.")]
        public decimal? Price { get; set; }

        [Display(Name = "Available for purchase?")]
        public bool IsAvailable { get; set; } = true;
    }
}