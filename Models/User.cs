using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace AgriEnergyConnect.Models
{
    public class User : IdentityUser<Guid>
    {
        [Required]
        [StringLength(50)]
        public string? FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string? LastName { get; set; }

        [StringLength(20)]
        public string? PhoneNumber { get; set; }

        public DateTime DateRegistered { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public FarmerProfile? FarmerProfile { get; set; }
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<ForumPost> ForumPosts { get; set; } = new List<ForumPost>();
        public ICollection<ForumReply> ForumReplies { get; set; } = new List<ForumReply>();
        public ICollection<ProjectCollaboration> InitiatedProjects { get; set; } = new List<ProjectCollaboration>();
        public ICollection<ProjectParticipant> ProjectParticipants { get; set; } = new List<ProjectParticipant>();
    }
}