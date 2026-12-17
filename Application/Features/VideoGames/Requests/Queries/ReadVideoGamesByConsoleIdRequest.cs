using GameStore.Application.Features.Common.Requests.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Features.VideoGames.Requests.Queries
{
    public class ReadVideoGamesByConsoleIdRequest : PaginationRequest<VideoGameDto>
    {
        public int ConsoleId { get; set; }
    }
}
