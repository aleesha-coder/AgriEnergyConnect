using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class ForumPost
    {
         public Guid Id { get; set; }
        public Guid UserId { get; set; }
        
        [Required]
        [StringLength(200)]
        public string? Title { get; set; }
        
        [Required]
        public string? Content { get; set; }
        
        public DateTime PostDate { get; set; } = DateTime.UtcNow;
        
        [Required]
        [StringLength(50)]
        public string? Category { get; set; }
        
        public bool IsSticky { get; set; } = false;

        // Navigation properties
        public User? User { get; set; }
        public ICollection<ForumReply> Replies { get; set; } = new List<ForumReply>();
    }
}