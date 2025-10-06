using POE2.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace POE2.ViewModels
{
    public class OrderCreateViewModel
    {
        [Required(ErrorMessage = "Please select a customer")]
        [Display(Name = "Customer")]
        public string CustomerId { get; set; }

        [Required(ErrorMessage = "Please select a product")]
        [Display(Name = "Product")]
        public string ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; } = 1;

        // Dropdown lists
        public List<Customer> Customers { get; set; } = new List<Customer>();
        public List<Product> Products { get; set; } = new List<Product>();
    }
}