using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AgriEnergyConnect.Data;
using AgriEnergyConnect.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace AgriEnergyConnect.Controllers
{
    [Route("[controller]")]
    [Authorize(Roles = "Employee")]
    public class EmployeeController : Controller
    {
        private readonly AppDbContext _context;
        
         public EmployeeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Dashboard()
        {
            var farmers = await _context.FarmerProfiles
                .Include(fp => fp.User)
                .Include(fp => fp.Products)
                .ToListAsync();

            return View(farmers);
        }

        [HttpGet]
        public async Task<IActionResult> ViewFarmerProducts(Guid farmerId)
        {
            var farmer = await _context.FarmerProfiles
                .Include(fp => fp.User)
                .Include(fp => fp.Products)
                .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(fp => fp.Id == farmerId);

            if (farmer == null)
            {
                return NotFound();
            }

            return View(farmer);
        }

        [HttpGet]
        public async Task<IActionResult> FilterProducts(string? farmerId = null, int? categoryId = null, 
            DateTime? startDate = null, DateTime? endDate = null)
        {
            ViewBag.Farmers = await _context.FarmerProfiles
                .Include(fp => fp.User)
                .ToListAsync();

            ViewBag.Categories = await _context.ProductCategories.ToListAsync();

            IQueryable<Product> query = _context.Products
                .Include(p => p.Farmer)
                .ThenInclude(f => f.User)
                .Include(p => p.Category);

            if (!string.IsNullOrEmpty(farmerId) && Guid.TryParse(farmerId, out var fId))
            {
                query = query.Where(p => p.FarmerId == fId);
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (startDate.HasValue)
            {
                query = query.Where(p => p.ProductionDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(p => p.ProductionDate <= endDate.Value);
            }

            var products = await query.ToListAsync();
            return View(products);
        }

    
    }
}