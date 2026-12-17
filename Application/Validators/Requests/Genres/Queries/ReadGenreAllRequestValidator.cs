using FluentValidation;
using GameStore.Application.Features.Genres.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.Genres.Queries
{
    public class ReadGenreAllRequestValidator : AbstractValidator<ReadGenreAllRequest>
    {
        public ReadGenreAllRequestValidator()
        {
            Include(new PaginationRequestValidator<GenreDto>());
        }
    }
}
