using FluentValidation;
using GameStore.Application.Features.Common.Requests.Queries;

namespace GameStore.Application.Validators.Requests.Common.Queries
{
    public class PaginationRequestValidator<TDto> : AbstractValidator<PaginationRequest<TDto>>
    {
        public PaginationRequestValidator()
        {
            RuleFor(paginationRequest => paginationRequest.PageIndex)
                .GreaterThanOrEqualTo(0)
                .WithMessage("{PropertyName} must be greater than or equal to 0.");

            RuleFor(paginationRequest => paginationRequest.PageSize)
                .GreaterThan(0)
                .WithMessage("{PropertyName} must be greater than 0.");

            RuleFor(paginationRequest => paginationRequest.PageIndex)
                .LessThan(paginationRequest => paginationRequest.PageSize)
                .WithMessage("{PropertyName} must be less than {ComparisonProperty}.");
        }
    }
}
