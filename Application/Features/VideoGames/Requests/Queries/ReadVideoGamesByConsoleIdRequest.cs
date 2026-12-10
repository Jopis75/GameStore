using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.VideoGames.Requests.Queries
{
    public class ReadVideoGamesByConsoleIdRequest : IRequest<HttpResponseDto<VideoGameDto>>
    {
        public int ConsoleId { get; set; }
    }
}
