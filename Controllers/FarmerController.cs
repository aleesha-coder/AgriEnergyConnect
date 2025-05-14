using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using AgriEnergyConnect.Data;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgriEnergyConnect.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = "Farmer")]
    public class FarmerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<User> _userManager;
        private readonly ILogger<FarmerController> _logger;

         public FarmerController(AppDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Dashboard()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var farmerProfile = await _context.FarmerProfiles
                .Include(fp => fp.Products)
                .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(fp => fp.UserId == Guid.Parse(userId));

            if (farmerProfile == null)
            {
                return RedirectToAction("CreateProfile");
            }

            return View(farmerProfile);
        }

        [HttpGet]
        public IActionResult CreateProfile()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProfile(FarmerProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var farmerProfile = new FarmerProfile
                {
                    UserId = Guid.Parse(userId),
                    FarmName = model.FarmName,
                    FarmLocation = model.FarmLocation,
                    FarmSize = model.FarmSize,
                    PrimaryCrop = model.PrimaryCrop,
                    YearsFarming = model.YearsFarming,
                    Bio = model.Bio
                };

                _context.FarmerProfiles.Add(farmerProfile);
                await _context.SaveChangesAsync();

                return RedirectToAction("Dashboard");
            }

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var farmerProfile = await _context.FarmerProfiles
                .FirstOrDefaultAsync(fp => fp.UserId == Guid.Parse(userId));

            if (farmerProfile == null)
            {
                return NotFound();
            }

            var model = new FarmerProfileViewModel
            {
                FarmName = farmerProfile.FarmName,
                FarmLocation = farmerProfile.FarmLocation,
                FarmSize = farmerProfile.FarmSize,
                PrimaryCrop = farmerProfile.PrimaryCrop,
                YearsFarming = farmerProfile.YearsFarming,
                Bio = farmerProfile.Bio
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(FarmerProfileViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var farmerProfile = await _context.FarmerProfiles
                    .FirstOrDefaultAsync(fp => fp.UserId == Guid.Parse(userId));

                if (farmerProfile == null)
                {
                    return NotFound();
                }

                farmerProfile.FarmName = model.FarmName;
                farmerProfile.FarmLocation = model.FarmLocation;
                farmerProfile.FarmSize = model.FarmSize;
                farmerProfile.PrimaryCrop = model.PrimaryCrop;
                farmerProfile.YearsFarming = model.YearsFarming;
                farmerProfile.Bio = model.Bio;

                _context.FarmerProfiles.Update(farmerProfile);
                await _context.SaveChangesAsync();

                return RedirectToAction("Dashboard");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            ViewBag.Categories = _context.ProductCategories.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddProduct(ProductViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var farmerProfile = await _context.FarmerProfiles
                    .FirstOrDefaultAsync(fp => fp.UserId == Guid.Parse(userId));

                if (farmerProfile == null)
                {
                    return NotFound();
                }

                var product = new Product
                {
                    FarmerId = farmerProfile.Id,
                    CategoryId = model.CategoryId,
                    Name = model.Name,
                    Description = model.Description,
                    ProductionDate = model.ProductionDate,
                    Price = model.Price,
                    IsAvailable = model.IsAvailable
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                return RedirectToAction("Dashboard");
            }

            ViewBag.Categories = _context.ProductCategories.ToList();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Verify the product belongs to the current farmer
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var farmerProfile = await _context.FarmerProfiles
                .FirstOrDefaultAsync(fp => fp.UserId == Guid.Parse(userId));

            if (farmerProfile == null || product.FarmerId != farmerProfile.Id)
            {
                return Forbid();
            }

            var model = new ProductViewModel
            {
                Id = product.Id,
                CategoryId = product.CategoryId,
                Name = product.Name,
                Description = product.Description,
                ProductionDate = product.ProductionDate,
                Price = product.Price,
                IsAvailable = product.IsAvailable
            };

            ViewBag.Categories = _context.ProductCategories.ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(Guid id, ProductViewModel model)
        {
            if (id != model.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                {
                    return NotFound();
                }

                // Verify the product belongs to the current farmer
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                var farmerProfile = await _context.FarmerProfiles
                    .FirstOrDefaultAsync(fp => fp.UserId == Guid.Parse(userId));

                if (farmerProfile == null || product.FarmerId != farmerProfile.Id)
                {
                    return Forbid();
                }

                product.CategoryId = model.CategoryId;
                product.Name = model.Name;
                product.Description = model.Description;
                product.ProductionDate = model.ProductionDate;
                product.Price = model.Price;
                product.IsAvailable = model.IsAvailable;

                _context.Products.Update(product);
                await _context.SaveChangesAsync();

                return RedirectToAction("Dashboard");
            }

            ViewBag.Categories = _context.ProductCategories.ToList();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            // Verify the product belongs to the current farmer
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var farmerProfile = await _context.FarmerProfiles
                .FirstOrDefaultAsync(fp => fp.UserId == Guid.Parse(userId));

            if (farmerProfile == null || product.FarmerId != farmerProfile.Id)
            {
                return Forbid();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return RedirectToAction("Dashboard");
        }
    }
}