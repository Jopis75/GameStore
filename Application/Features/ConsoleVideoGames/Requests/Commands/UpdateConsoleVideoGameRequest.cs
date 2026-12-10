using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.ConsoleVideoGames.Requests.Commands
{
    public class UpdateConsoleVideoGameRequest : IRequest<HttpResponseDto<ConsoleVideoGameDto>>
    {
        public int ConsoleId { get; set; }

        public int Id { get; set; }

        public int VideoGameId { get; set; }
    }
}
