using Azure.Data.Tables;
using Azure.Storage.Blobs;
using Azure.Storage.Queues;
using Microsoft.Extensions.Logging;
using POE2.Models;

namespace POE2.Service
{
    public class AzureStorageService : IAzureStorageService
    {
        private readonly TableServiceClient _tableServiceClient;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly QueueServiceClient _queueServiceClient;
        private readonly ILogger<AzureStorageService> _logger;

        public AzureStorageService(IConfiguration configuration, ILogger<AzureStorageService> logger)
        {
            string connectionString = configuration.GetConnectionString("AzureStorage")
                ?? throw new InvalidOperationException("Azure Storage connection string not found");

            _tableServiceClient = new TableServiceClient(connectionString);
            _blobServiceClient = new BlobServiceClient(connectionString);
            _queueServiceClient = new QueueServiceClient(connectionString);
            _logger = logger;

            InitializeStorageAsync().Wait();
        }

        private async Task InitializeStorageAsync()
        {
            try
            {
                // Create tables
                await _tableServiceClient.CreateTableIfNotExistsAsync("Customers");
                await _tableServiceClient.CreateTableIfNotExistsAsync("Products");
                await _tableServiceClient.CreateTableIfNotExistsAsync("Orders");

                // Create blob containers
                await _blobServiceClient.CreateBlobContainerAsync("product-images");

                // Create queues
                await _queueServiceClient.CreateQueueAsync("order-notifications");

                _logger.LogInformation("Azure Storage initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Azure Storage");
            }
        }

        // Table operations
        public async Task<List<T>> GetAllEntitiesAsync<T>() where T : class, ITableEntity, new()
        {
            try
            {
                var tableName = typeof(T).Name + "s";
                var tableClient = _tableServiceClient.GetTableClient(tableName);

                var entities = new List<T>();
                await foreach (var entity in tableClient.QueryAsync<T>())
                {
                    entities.Add(entity);
                }
                return entities;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all entities");
                return new List<T>();
            }
        }

        public async Task<T?> GetEntityAsync<T>(string partitionKey, string rowKey) where T : class, ITableEntity, new()
        {
            try
            {
                var tableName = typeof(T).Name + "s";
                var tableClient = _tableServiceClient.GetTableClient(tableName);

                var response = await tableClient.GetEntityAsync<T>(partitionKey, rowKey);
                return response.Value;
            }
            catch (Azure.RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting entity");
                return null;
            }
        }

        public async Task<bool> UpsertEntityAsync<T>(T entity) where T : class, ITableEntity, new()
        {
            try
            {
                var tableName = typeof(T).Name + "s";
                var tableClient = _tableServiceClient.GetTableClient(tableName);

                await tableClient.UpsertEntityAsync(entity);
                _logger.LogInformation("Successfully upserted entity in table {TableName}", tableName);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error upserting entity");
                return false;
            }
        }

        public async Task<bool> DeleteEntityAsync<T>(string partitionKey, string rowKey) where T : class, ITableEntity, new()
        {
            try
            {
                var tableName = typeof(T).Name + "s";
                var tableClient = _tableServiceClient.GetTableClient(tableName);

                await tableClient.DeleteEntityAsync(partitionKey, rowKey);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting entity");
                return false;
            }
        }

        // Blob operations
        public async Task<string> UploadImageAsync(IFormFile file, string containerName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
                var blobName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var blobClient = containerClient.GetBlobClient(blobName);

                using (var stream = file.OpenReadStream())
                {
                    await blobClient.UploadAsync(stream, true);
                }

                return blobClient.Uri.ToString();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading image");
                return string.Empty;
            }
        }

        public async Task DeleteBlobAsync(string blobName, string containerName)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
                await containerClient.DeleteBlobAsync(blobName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting blob");
            }
        }

        // Queue operations
        public async Task SendMessageAsync(string queueName, string message)
        {
            try
            {
                var queueClient = _queueServiceClient.GetQueueClient(queueName);
                await queueClient.SendMessageAsync(message);
                _logger.LogInformation("Message sent to queue {QueueName}: {Message}", queueName, message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending queue message");
            }
        }

        public async Task<string?> ReceiveMessageAsync(string queueName)
        {
            try
            {
                var queueClient = _queueServiceClient.GetQueueClient(queueName);
                var response = await queueClient.ReceiveMessageAsync();
                return response.Value?.MessageText;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving queue message");
                return null;
            }
        }

        public Task<dynamic> UploadToFileShareAsync(IFormFile file, string v)
        {
            throw new NotImplementedException();
        }
    }
}