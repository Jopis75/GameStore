using GameStore.Application.Features.Common.Requests.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Features.Reviews.Requests.Queries
{
    public class ReadReviewAllRequest : PaginationRequest<ReviewDto>
    {
    }
}
