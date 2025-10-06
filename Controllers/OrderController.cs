using Microsoft.AspNetCore.Mvc;
using POE2.Models;
using POE2.Service;
using POE2.ViewModels;
using Microsoft.Extensions.Logging;

namespace POE2.Controllers
{
    public class OrderController : Controller
    {
        private readonly IAzureStorageService _storageService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IAzureStorageService storageService, ILogger<OrderController> logger)
        {
            _storageService = storageService;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var orders = await _storageService.GetAllEntitiesAsync<Order>();
                return View(orders);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading orders");
                return View(new List<Order>());
            }
        }

        public async Task<IActionResult> Create()
        {
            try
            {
                var customers = await _storageService.GetAllEntitiesAsync<Customer>();
                var products = await _storageService.GetAllEntitiesAsync<Product>();

                var model = new OrderCreateViewModel
                {
                    Customers = customers,
                    Products = products
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create order page");
                return View(new OrderCreateViewModel());
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrderCreateViewModel model)
        {
            try
            {
                // Always repopulate dropdowns
                model.Customers = await _storageService.GetAllEntitiesAsync<Customer>();
                model.Products = await _storageService.GetAllEntitiesAsync<Product>();

                if (ModelState.IsValid)
                {
                    // Get product
                    var product = await _storageService.GetEntityAsync<Product>("Product", model.ProductId);
                    if (product == null)
                    {
                        ModelState.AddModelError("ProductId", "Selected product not found");
                        return View(model);
                    }

                    // Get customer
                    var customer = await _storageService.GetEntityAsync<Customer>("Customer", model.CustomerId);
                    if (customer == null)
                    {
                        ModelState.AddModelError("CustomerId", "Selected customer not found");
                        return View(model);
                    }

                    // Stock validation
                    if (model.Quantity > product.StockAvailable)
                    {
                        ModelState.AddModelError("Quantity", $"Only {product.StockAvailable} items available in stock");
                        return View(model);
                    }

                    // Create order
                    var order = new Order
                    {
                        PartitionKey = "Order",
                        RowKey = Guid.NewGuid().ToString(),
                        Username = customer.Username,
                        ProductId = model.ProductId,
                        OrderDate = DateTime.Now,
                        Quantity = model.Quantity,
                        TotalPrice = product.Price * model.Quantity,
                        Status = "Pending"
                    };

                    // Save order
                    var success = await _storageService.UpsertEntityAsync(order);
                    if (success)
                    {
                        await _storageService.SendMessageAsync("order-notifications", $"New order created: {order.RowKey}");
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to save order. Please check Azure Storage connection.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating order");
                ModelState.AddModelError("", $"Error creating order: {ex.Message}");
            }

            // Repopulate dropdowns on error
            model.Customers = await _storageService.GetAllEntitiesAsync<Customer>();
            model.Products = await _storageService.GetAllEntitiesAsync<Product>();
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> GetProductPrice(string id)
        {
            try
            {
                if (string.IsNullOrEmpty(id))
                {
                    return Json(new { success = false, message = "Product ID is required" });
                }

                var product = await _storageService.GetEntityAsync<Product>("Product", id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Product not found" });
                }

                return Json(new
                {
                    success = true,
                    price = product.Price,
                    productName = product.ProductName,
                    description = product.Description,
                    stock = product.StockAvailable
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting product price");
                return Json(new { success = false, message = "Error retrieving product information" });
            }
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var order = await _storageService.GetEntityAsync<Order>("Order", id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var order = await _storageService.GetEntityAsync<Order>("Order", id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Order order)
        {
            if (id != order.RowKey)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var success = await _storageService.UpsertEntityAsync(order);
                    if (success)
                    {
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", "Failed to update order.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating order");
                    ModelState.AddModelError("", "Error updating order.");
                }
            }
            return View(order);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            var order = await _storageService.GetEntityAsync<Order>("Order", id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _storageService.DeleteEntityAsync<Order>("Order", id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting order");
                return RedirectToAction(nameof(Delete), new { id });
            }
        }
    }
}