using Microsoft.AspNetCore.Mvc;
using POE2.Models;
using POE2.Service;
using System.Diagnostics;
using POE2.ViewModels;

namespace POE2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAzureStorageService _storageService;

        public HomeController(ILogger<HomeController> logger, IAzureStorageService storageService)
        {
            _logger = logger;
            _storageService = storageService;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var model = new HomeViewModel
                {
                    FeaturedProducts = (await _storageService.GetAllEntitiesAsync<Product>()).Take(5).ToList(),
                    CustomerCount = (await _storageService.GetAllEntitiesAsync<Customer>()).Count,
                    ProductCount = (await _storageService.GetAllEntitiesAsync<Product>()).Count,
                    OrderCount = (await _storageService.GetAllEntitiesAsync<Order>()).Count
                };
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page");
                return View(new HomeViewModel()); // Return empty model if error occurs
            }
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}