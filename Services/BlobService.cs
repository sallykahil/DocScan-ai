using Microsoft.AspNetCore.Mvc;

using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;

namespace DocumentProcessor.Services
{
    public class BlobService
    {
        private readonly BlobContainerClient _container;

        public BlobService(IConfiguration config)
        {
            _container = new BlobContainerClient(
                config["AzureBlob:ConnectionString"],
                config["AzureBlob:Container"]
            );
        }

        public async Task<string> UploadAsync(IFormFile file)
        {
            var blobClient = _container.GetBlobClient(
                Guid.NewGuid() + Path.GetExtension(file.FileName)
            );

            await blobClient.UploadAsync(file.OpenReadStream());

            return blobClient.Uri.ToString();
        }
    }
}