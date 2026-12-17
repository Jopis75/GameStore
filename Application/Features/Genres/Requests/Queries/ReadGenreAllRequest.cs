using GameStore.Application.Features.Common.Requests.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Features.Genres.Requests.Queries
{
    public class ReadGenreAllRequest : PaginationRequest<GenreDto>
    {
    }
}
