using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AgriEnergyConnect.Models;

namespace AgriEnergyConnect.ViewModels
{
    public class HomeViewModel
    {
         public List<Product> FeaturedProducts { get; set; }
        public List<EducationalResource> LatestResources { get; set; }
        public List<FundingOpportunity> ActiveFunding { get; set; }
    }
}