using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Data
{
    public class AppDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSets for entities
        public DbSet<FarmerProfile> FarmerProfiles { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductCategory> ProductCategories { get; set; }
        public DbSet<ForumPost> ForumPosts { get; set; }
        public DbSet<ForumReply> ForumReplies { get; set; }
        public DbSet<EducationalResource> EducationalResources { get; set; }
        public DbSet<FundingOpportunity> FundingOpportunities { get; set; }
        public DbSet<ProjectCollaboration> ProjectCollaborations { get; set; }
        public DbSet<ProjectParticipant> ProjectParticipants { get; set; }

         protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure relationships
            modelBuilder.Entity<FarmerProfile>()
                .HasOne(fp => fp.User)
                .WithOne(u => u.FarmerProfile)
                .HasForeignKey<FarmerProfile>(fp => fp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Farmer)
                .WithMany(f => f.Products)
                .HasForeignKey(p => p.FarmerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
                .HasOne(p => p.Category)
                .WithMany(c => c.Products)
                .HasForeignKey(p => p.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ForumPost>()
                .HasOne(fp => fp.User)
                .WithMany(u => u.ForumPosts)
                .HasForeignKey(fp => fp.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ForumReply>()
                .HasOne(fr => fr.Post)
                .WithMany(p => p.Replies)
                .HasForeignKey(fr => fr.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ForumReply>()
                .HasOne(fr => fr.User)
                .WithMany(u => u.ForumReplies)
                .HasForeignKey(fr => fr.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProjectCollaboration>()
                .HasOne(pc => pc.Initiator)
                .WithMany(u => u.InitiatedProjects)
                .HasForeignKey(pc => pc.InitiatorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ProjectParticipant>()
                .HasOne(pp => pp.Project)
                .WithMany(p => p.Participants)
                .HasForeignKey(pp => pp.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProjectParticipant>()
                .HasOne(pp => pp.User)
                .WithMany(u => u.ProjectParticipants)
                .HasForeignKey(pp => pp.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Seed data
            modelBuilder.Entity<ProductCategory>().HasData(
                new ProductCategory { Id = 1, Name = "Solar-Powered Irrigation", Description = "Solar powered irrigation systems for farms" },
                new ProductCategory { Id = 2, Name = "Wind Turbines", Description = "Small to medium wind turbines for farm energy" },
                new ProductCategory { Id = 3, Name = "Biogas Solutions", Description = "Biogas production and utilization systems" },
                new ProductCategory { Id = 4, Name = "Organic Fertilizers", Description = "Natural and organic fertilizers" },
                new ProductCategory { Id = 5, Name = "Water Conservation", Description = "Water saving and conservation technologies" }
            );
        }
    }
    
        
    }
