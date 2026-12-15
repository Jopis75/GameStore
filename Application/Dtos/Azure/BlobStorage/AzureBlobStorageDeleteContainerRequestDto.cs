namespace GameStore.Application.Dtos.Azure.BlobStorage
{
    public record class AzureBlobStorageDeleteContainerRequestDto
    {
        public string BlobContainerName { get; set; } = default!;
    }
}
