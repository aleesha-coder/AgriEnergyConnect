using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.ViewModels
{
    public class ForumPostViewModel
    {
        [Required]
        [Display(Name = "Title")]
        [StringLength(200, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 10)]
        public string? Title { get; set; }

        [Required]
        [Display(Name = "Content")]
        [StringLength(5000, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 20)]
        public string? Content { get; set; }

        [Required]
        [Display(Name = "Category")]
        [StringLength(50, ErrorMessage = "The {0} must be at max {1} characters long.")]
        public string? Category { get; set; }
    }
}