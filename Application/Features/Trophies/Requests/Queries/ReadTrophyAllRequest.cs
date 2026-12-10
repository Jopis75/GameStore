using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Trophies.Requests.Queries
{
    public class ReadTrophyAllRequest : IRequest<HttpResponseDto<TrophyDto>>
    {
    }
}
