using FluentValidation;
using GameStore.Application.Features.Trophies.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.Trophies.Queries
{
    public class ReadTrophyAllRequestValidator : AbstractValidator<ReadTrophyAllRequest>
    {
        public ReadTrophyAllRequestValidator()
        {
            Include(new PaginationRequestValidator<TrophyDto>());
        }
    }
}
