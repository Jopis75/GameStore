using GameStore.Domain.Dtos;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Interfaces.Infrastructure
{
    public interface IGameStoreFileService
    {
        Task<IEnumerable<VideoGameDto>> UploadAsync(IFormFile formFile, CancellationToken cancellationToken);
    }
}
