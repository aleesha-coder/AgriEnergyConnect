using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class Product
    {
        public Guid Id { get; set; }
        public Guid FarmerId { get; set; }
        public int CategoryId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string? Name { get; set; }
        
        public string? Description { get; set; }
        
        [Required]
        [DataType(DataType.Date)]
        public DateTime ProductionDate { get; set; }
        
        [DataType(DataType.Currency)]
        public decimal? Price { get; set; }
        
        public bool IsAvailable { get; set; } = true;
        
        [StringLength(255)]
        public string? ImageUrl { get; set; }
        
        public DateTime DateAdded { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public FarmerProfile? Farmer { get; set; }
        public ProductCategory? Category { get; set; }
    }
}