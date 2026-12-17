using FluentValidation;
using GameStore.Application.Features.Reviews.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.Reviews.Queries
{
    public class ReadReviewAllRequestValidator : AbstractValidator<ReadReviewAllRequest>
    {
        public ReadReviewAllRequestValidator()
        {
            Include(new PaginationRequestValidator<ReviewDto>());
        }
    }
}
