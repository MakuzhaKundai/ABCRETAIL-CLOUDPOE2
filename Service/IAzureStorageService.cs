using Azure.Data.Tables;

namespace POE2.Service
{
    public interface IAzureStorageService
    {
        // Table operations
        Task<List<T>> GetAllEntitiesAsync<T>() where T : class, ITableEntity, new();
        Task<T?> GetEntityAsync<T>(string partitionKey, string rowKey) where T : class, ITableEntity, new();
        Task<bool> UpsertEntityAsync<T>(T entity) where T : class, ITableEntity, new();
        Task<bool> DeleteEntityAsync<T>(string partitionKey, string rowKey) where T : class, ITableEntity, new();

        // Blob operations
        Task<string> UploadImageAsync(IFormFile file, string containerName);
        Task DeleteBlobAsync(string blobName, string containerName);

        // Queue operations
        Task SendMessageAsync(string queueName, string message);
        Task<string?> ReceiveMessageAsync(string queueName);
        Task<dynamic> UploadToFileShareAsync(IFormFile file, string v);
    }
}