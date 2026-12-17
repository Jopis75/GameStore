using FluentValidation;
using GameStore.Application.Features.VideoGames.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.VideoGames.Queries
{
    public class ReadVideoGameAllRequestValidator : AbstractValidator<ReadVideoGameAllRequest>
    {
        public ReadVideoGameAllRequestValidator()
        {
            Include(new PaginationRequestValidator<VideoGameDto>());
        }
    }
}
