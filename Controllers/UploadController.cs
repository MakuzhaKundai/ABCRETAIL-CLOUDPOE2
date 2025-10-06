using Microsoft.AspNetCore.Mvc;
using POE2.Service;

namespace POE2.Controllers
{
    public class UploadController : Controller
    {
        private readonly IAzureStorageService _storageService;
        private readonly ILogger<UploadController> _logger;

        public UploadController(IAzureStorageService storageService, ILogger<UploadController> logger)
        {
            _storageService = storageService;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(IFormFile file, string description)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Please select a file to upload");
                return View();
            }

            try
            {
                var fileUrl = await _storageService.UploadToFileShareAsync(file, "contracts");
                await _storageService.SendMessageAsync("order-notifications", $"Contract uploaded: {file.FileName}");

                ViewBag.Message = "File uploaded successfully!";
                ViewBag.FileUrl = fileUrl;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading contract");
                ModelState.AddModelError("", "Error uploading contract");
            }

            return View();
        }
    }
}