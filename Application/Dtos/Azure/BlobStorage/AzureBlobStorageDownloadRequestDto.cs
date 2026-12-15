namespace GameStore.Application.Dtos.Azure.BlobStorage
{
    public record class AzureBlobStorageDownloadRequestDto
    {
        public string Path { get; set; } = default!;

        public string BlobContainerName { get; set; } = default!;
    }
}
