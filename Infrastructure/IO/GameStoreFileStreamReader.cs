using GameStore.Application.Dtos.General;
using GameStore.Application.Interfaces.Infrastructure;
using Microsoft.AspNetCore.Http;

namespace GameStore.Infrastructure.IO
{
    public class GameStoreFileStreamReader(IGameStoreFileParser gameStoreFileParser) : IGameStoreFileStreamReader
    {
        public async Task<IEnumerable<GameStoreFileDto>> ReadAsync(IFormFile formFile, CancellationToken cancellationToken)
        {
            using var memoryStream = new MemoryStream();

            await formFile.CopyToAsync(memoryStream, cancellationToken);
            memoryStream.Position = 0;

            var gameStoreFileDtos = await ReadAsync(memoryStream, cancellationToken);

            return gameStoreFileDtos;
        }

        public async Task<IEnumerable<GameStoreFileDto>> ReadAsync(Stream stream, CancellationToken cancellationToken)
        {
            using var streamReader = new StreamReader(stream);

            var characterString = await streamReader.ReadToEndAsync(cancellationToken);

            var gameStoreFileDtos = await gameStoreFileParser.ParseAsync(characterString, cancellationToken);

            return gameStoreFileDtos;
        }
    }
}
