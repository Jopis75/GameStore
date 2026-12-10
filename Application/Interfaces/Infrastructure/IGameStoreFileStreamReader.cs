using GameStore.Application.Dtos.Common;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Interfaces.Infrastructure
{
    public interface IGameStoreFileStreamReader
    {
        Task<IEnumerable<GameStoreFileDto>> ReadAsync(IFormFile formFile, CancellationToken cancellationToken);

        Task<IEnumerable<GameStoreFileDto>> ReadAsync(Stream stream, CancellationToken cancellationToken);
    }
}
