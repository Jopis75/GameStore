using GameStore.Application.Features.Common.Requests.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Features.Trophies.Requests.Queries
{
    public class ReadTrophyAllRequest : PaginationRequest<TrophyDto>
    {
    }
}
