using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Reviews.Requests.Queries
{
    public class ReadReviewsByVideoGameIdRequest : IRequest<HttpResponseDto<PaginationResponseDto<ReviewDto>>>
    {
        public int VideoGameId { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }
}
