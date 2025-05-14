using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class EducationalResource
    {
         public Guid Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string? Title { get; set; }
        
        public string? Description { get; set; }
        
        [Required]
        [StringLength(50)]
        public string? ResourceType { get; set; } // 'Course', 'Webinar', 'Workshop'
        
        [Required]
        [StringLength(255)]
        public string? ContentUrl { get; set; }
        
        [StringLength(255)]
        public string? ThumbnailUrl { get; set; }
        
        public int? DurationMinutes { get; set; }
        
        public DateTime DatePublished { get; set; } = DateTime.UtcNow;
        
        public bool IsFree { get; set; } = true;
    }
}