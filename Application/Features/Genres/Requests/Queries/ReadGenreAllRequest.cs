using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Genres.Requests.Queries
{
    public class ReadGenreAllRequest : IRequest<HttpResponseDto<PaginationResponseDto<GenreDto>>>
    {
        public int PageIndex { get; set; } = 0;

        public int PageSize { get; set; } = 10;
    }
}
