using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Identity;

namespace AgriEnergyConnect.Data
{
    public class DbInitializer
    {
        public static async Task Initialize(AppDbContext context, UserManager<User> userManager, RoleManager<IdentityRole<Guid>> roleManager)
        {
            // Ensure the database is created
            context.Database.EnsureCreated();

            // Create roles if they don't exist
            string[] roleNames = { "Farmer", "Employee" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
                }
            }

            // Create admin user
            if (await userManager.FindByEmailAsync("admin@agrienergy.com") == null)
            {
                var adminUser = new User
                {
                    UserName = "admin@agrienergy.com",
                    Email = "admin@agrienergy.com",
                    FirstName = "Admin",
                    LastName = "User",
                    PhoneNumber = "1234567890",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "Admin@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Employee");
                }
            }

            // Create sample farmer
            if (await userManager.FindByEmailAsync("farmer@example.com") == null)
            {
                var farmerUser = new User
                {
                    UserName = "farmer@example.com",
                    Email = "farmer@example.com",
                    FirstName = "John",
                    LastName = "Doe",
                    PhoneNumber = "0987654321",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(farmerUser, "Farmer@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(farmerUser, "Farmer");

                    // Create farmer profile
                    var farmerProfile = new FarmerProfile
                    {
                        UserId = farmerUser.Id,
                        FarmName = "Green Valley Farm",
                        FarmLocation = "123 Farm Road, Pretoria, South Africa",
                        FarmSize = 50.5m,
                        PrimaryCrop = "Maize",
                        YearsFarming = 10,
                        Bio = "Sustainable farming enthusiast with 10 years of experience in organic farming."
                    };

                    context.FarmerProfiles.Add(farmerProfile);
                    await context.SaveChangesAsync();

                    // Add sample products
                    var products = new List<Product>
                    {
                        new Product
                        {
                            FarmerId = farmerProfile.Id,
                            CategoryId = 1, // Solar-Powered Irrigation
                            Name = "Solar Irrigation System 5000",
                            Description = "High-efficiency solar-powered irrigation system suitable for medium-sized farms.",
                            ProductionDate = DateTime.Now.AddMonths(-3),
                            Price = 4999.99m,
                            IsAvailable = true
                        },
                        new Product
                        {
                            FarmerId = farmerProfile.Id,
                            CategoryId = 3, // Biogas Solutions
                            Name = "Home Biogas Unit",
                            Description = "Compact biogas unit for small to medium farms, converts organic waste to energy.",
                            ProductionDate = DateTime.Now.AddMonths(-1),
                            Price = 2999.99m,
                            IsAvailable = true
                        }
                    };

                    context.Products.AddRange(products);
                    await context.SaveChangesAsync();
                }
            }

            // Add sample educational resources if none exist
            if (!context.EducationalResources.Any())
            {
                var resources = new List<EducationalResource>
                {
                    new EducationalResource
                    {
                        Title = "Introduction to Solar Farming",
                        Description = "Learn the basics of integrating solar technology into your farming operations.",
                        ResourceType = "Course",
                        ContentUrl = "/resources/solar-farming-intro",
                        ThumbnailUrl = "/images/solar-thumbnail.jpg",
                        DurationMinutes = 90,
                        IsFree = true
                    },
                    new EducationalResource
                    {
                        Title = "Water Conservation Techniques",
                        Description = "Webinar on advanced water conservation methods for sustainable agriculture.",
                        ResourceType = "Webinar",
                        ContentUrl = "/resources/water-conservation-webinar",
                        ThumbnailUrl = "/images/water-thumbnail.jpg",
                        DurationMinutes = 60,
                        IsFree = true
                    }
                };

                context.EducationalResources.AddRange(resources);
                await context.SaveChangesAsync();
            }

            // Add sample funding opportunities if none exist
            if (!context.FundingOpportunities.Any())
            {
                var opportunities = new List<FundingOpportunity>
                {
                    new FundingOpportunity
                    {
                        Title = "Green Energy for Farmers Grant",
                        Description = "Government grant to support farmers transitioning to green energy solutions.",
                        Organization = "Department of Agriculture",
                        Deadline = DateTime.Now.AddMonths(3),
                        Amount = 50000.00m,
                        EligibilityCriteria = "Open to all registered farmers with less than 100 hectares of land.",
                        ApplicationUrl = "https://agriculture.gov.za/grants/green-energy"
                    },
                    new FundingOpportunity
                    {
                        Title = "Sustainable Farming Innovation Fund",
                        Description = "Funding for innovative projects that combine agriculture with renewable energy.",
                        Organization = "Agri-Innovation Foundation",
                        Deadline = DateTime.Now.AddMonths(6),
                        Amount = 25000.00m,
                        EligibilityCriteria = "Open to all farmers and agricultural cooperatives.",
                        ApplicationUrl = "https://agri-innovation.org/funding"
                    }
                };

                context.FundingOpportunities.AddRange(opportunities);
                await context.SaveChangesAsync();
            }
        }
    }
}