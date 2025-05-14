using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class ForumReply
    {
        public Guid Id { get; set; }
        public Guid PostId { get; set; }
        public Guid UserId { get; set; }
        
        [Required]
        public string? Content { get; set; }
        
        public DateTime ReplyDate { get; set; } = DateTime.UtcNow;
        
        public bool IsSolution { get; set; } = false;

        // Navigation properties
        public ForumPost? Post { get; set; }
        public User? User { get; set; }
    }
}