using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class FarmerProfile
    {
         public Guid Id { get; set; }
        public Guid UserId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string? FarmName { get; set; }
        
        [Required]
        [StringLength(200)]
        public string? FarmLocation { get; set; }
        
        public decimal? FarmSize { get; set; }
        
        [StringLength(100)]
        public string? PrimaryCrop { get; set; }
        
        public int? YearsFarming { get; set; }
        
        public string? Bio { get; set; }
        
        [StringLength(255)]
        public string? ProfilePictureUrl { get; set; }

        // Navigation properties
        public User? User { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}