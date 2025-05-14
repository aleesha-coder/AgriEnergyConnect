using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class FundingOpportunity
    {
         public Guid Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string? Title { get; set; }
        
        [Required]
        public string? Description { get; set; }
        
        [Required]
        [StringLength(100)]
        public string? Organization { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? Deadline { get; set; }
        
        [DataType(DataType.Currency)]
        public decimal? Amount { get; set; }
        
        public string? EligibilityCriteria { get; set; }
        
        [StringLength(255)]
        public string? ApplicationUrl { get; set; }
        
        public DateTime DatePosted { get; set; } = DateTime.UtcNow;
    }
}