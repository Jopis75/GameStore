namespace GameStore.Application.Dtos.Azure.BlobStorage
{
    public record class AzureBlobStorageCreateContainerRequestDto
    {
        public string BlobContainerName { get; set; } = default!;
    }
}
