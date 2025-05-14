using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AgriEnergyConnect.Models;
using AgriEnergyConnect.Data;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _context;

    public HomeController(ILogger<HomeController> logger,  AppDbContext context)
    {
        _logger = logger;
        _context = context;
    }

      public async Task<IActionResult> Index()
        {
            var featuredProducts = await _context.Products
                .Include(p => p.Farmer)
                .ThenInclude(f => f.User)
                .Include(p => p.Category)
                .Where(p => p.IsAvailable)
                .OrderByDescending(p => p.DateAdded)
                .Take(4)
                .ToListAsync();

            var latestResources = await _context.EducationalResources
                .OrderByDescending(r => r.DatePublished)
                .Take(3)
                .ToListAsync();

            var activeFunding = await _context.FundingOpportunities
                .Where(f => f.Deadline == null || f.Deadline >= DateTime.Today)
                .OrderBy(f => f.Deadline)
                .Take(3)
                .ToListAsync();

            var viewModel = new HomeViewModel
            {
                FeaturedProducts = featuredProducts,
                LatestResources = latestResources,
                ActiveFunding = activeFunding
            };

            return View(viewModel);
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
}
