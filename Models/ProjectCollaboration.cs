using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AgriEnergyConnect.Models
{
    public class ProjectCollaboration
    {
          public Guid Id { get; set; }
        
        [Required]
        [StringLength(200)]
        public string? Title { get; set; }
        
        [Required]
        public string? Description { get; set; }
        
        public Guid InitiatorId { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }
        
        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Status { get; set; } = "Planning"; // Planning, Active, Completed, Cancelled
        
        public string? RequiredSkills { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User? Initiator { get; set; }
        public ICollection<ProjectParticipant> Participants { get; set; } = new List<ProjectParticipant>();
    }
}