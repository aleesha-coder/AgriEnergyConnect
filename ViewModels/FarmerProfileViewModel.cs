using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.ViewModels
{
    public class FarmerProfileViewModel
    {
        [Required]
        [Display(Name = "Farm Name")]
        [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 3)]
        public string? FarmName { get; set; }

        [Required]
        [Display(Name = "Farm Location")]
        [StringLength(200, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 5)]
        public string? FarmLocation { get; set; }

        [Display(Name = "Farm Size (hectares)")]
        [Range(0.01, 10000, ErrorMessage = "Farm size must be between 0.01 and 10,000 hectares.")]
        public decimal? FarmSize { get; set; }

        [Display(Name = "Primary Crop")]
        [StringLength(100, ErrorMessage = "The {0} must be at max {1} characters long.")]
        public string? PrimaryCrop { get; set; }

        [Display(Name = "Years Farming")]
        [Range(0, 100, ErrorMessage = "Years farming must be between 0 and 100.")]
        public int? YearsFarming { get; set; }

        [Display(Name = "Bio")]
        [StringLength(2000, ErrorMessage = "The {0} must be at max {1} characters long.")]
        public string? Bio { get; set; }
    }
}