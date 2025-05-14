using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class ProjectParticipant
    {
         public Guid Id { get; set; }
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
        
        public DateTime JoinDate { get; set; } = DateTime.UtcNow;
        
        [Required]
        [StringLength(100)]
        public string? Role { get; set; }

        // Navigation properties
        public ProjectCollaboration? Project { get; set; }
        public User? User { get; set; }
    }
}