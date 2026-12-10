using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.VideoGames.Requests.Queries
{
    public class ReadVideoGameByIdRequest : IRequest<HttpResponseDto<VideoGameDto>>
    {
        public int Id { get; set; }
    }
}
