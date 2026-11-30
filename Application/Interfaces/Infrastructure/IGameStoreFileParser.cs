using GameStore.Application.Dtos.General;

namespace GameStore.Application.Interfaces.Infrastructure
{
    public interface IGameStoreFileParser
    {
        Task<IEnumerable<GameStoreFileDto>> ParseAsync(string characterString, CancellationToken cancellationToken);
    }
}
