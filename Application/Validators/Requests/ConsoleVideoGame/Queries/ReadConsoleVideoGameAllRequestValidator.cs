using FluentValidation;
using GameStore.Application.Features.ConsoleVideoGames.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.ConsoleVideoGame.Queries
{
    public class ReadConsoleVideoGameAllRequestValidator : AbstractValidator<ReadConsoleVideoGameAllRequest>
    {
        public ReadConsoleVideoGameAllRequestValidator()
        {
            Include(new PaginationRequestValidator<ConsoleVideoGameDto>());
        }
    }
}
