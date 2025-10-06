// ViewModels/HomeViewModel.cs
using POE2.Models;
using System.Collections.Generic;

namespace POE2.ViewModels
{
    public class HomeViewModel
    {
        public List<Product> FeaturedProducts { get; set; } = new List<Product>();
        public int CustomerCount { get; set; }
        public int ProductCount { get; set; }
        public int OrderCount { get; set; }
    }
}