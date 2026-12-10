using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Genres.Requests.Commands
{
    public class CreateGenreRequest : IRequest<HttpResponseDto<GenreDto>>
    {
        public string Name { get; set; } = String.Empty;

        public string? Description { get; set; }
    }
}
