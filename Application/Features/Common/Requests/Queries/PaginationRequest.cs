using GameStore.Application.Dtos.Common;
using MediatR;

namespace GameStore.Application.Features.Common.Requests.Queries
{
    public abstract class PaginationRequest<TDto> : IRequest<HttpResponseDto<PaginationResponseDto<TDto>>>
    {
        public int PageIndex { get; set; } = 0;

        public int PageSize { get; set; } = 10;
    }
}
