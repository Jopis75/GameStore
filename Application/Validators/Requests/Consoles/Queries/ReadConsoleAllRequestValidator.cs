using FluentValidation;
using GameStore.Application.Features.Consoles.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.Consoles.Queries
{
    public class ReadConsoleAllRequestValidator : AbstractValidator<ReadConsoleAllRequest>
    {
        public ReadConsoleAllRequestValidator()
        {
            Include(new PaginationRequestValidator<ConsoleDto>());
        }
    }
}
