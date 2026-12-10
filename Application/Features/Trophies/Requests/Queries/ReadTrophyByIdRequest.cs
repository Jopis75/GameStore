using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Trophies.Requests.Queries
{
    public class ReadTrophyByIdRequest : IRequest<HttpResponseDto<TrophyDto>>
    {
        public int Id { get; set; }
    }
}
