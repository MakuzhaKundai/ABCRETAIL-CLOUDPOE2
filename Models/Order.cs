using Azure.Data.Tables;
using Azure;
using System.ComponentModel.DataAnnotations;

namespace POE2.Models
{
    public class Order : ITableEntity
    {
        public string PartitionKey { get; set; } = "Order";

        [Required]
        public string RowKey { get; set; } = Guid.NewGuid().ToString(); // Initialize with default value

        [Required]
        public string Username { get; set; } = string.Empty; // Initialize with empty string

        [Required]
        public string ProductId { get; set; } = string.Empty; // Initialize with empty string

        public DateTime OrderDate { get; set; } = DateTime.Now; // Initialize with current time

        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "Total price cannot be negative")]
        public decimal TotalPrice { get; set; }

        [Required]
        public string Status { get; set; } = "Pending"; // Initialize with default status

        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }

        // Constructor to ensure proper initialization
        public Order()
        {
            // Additional initialization if needed
        }
    }
}