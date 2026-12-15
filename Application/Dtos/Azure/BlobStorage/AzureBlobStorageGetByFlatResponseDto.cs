using Azure.Storage.Blobs.Models;

namespace GameStore.Application.Dtos.Azure.BlobStorage
{
    public record class AzureBlobStorageGetByFlatResponseDto
    {
        public List<BlobItem> BlobItems { get; set; } = [];
    }
}
