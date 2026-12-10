using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Consoles.Requests.Commands
{
    public class DeleteConsoleRequest : IRequest<HttpResponseDto<ConsoleDto>>
    {
        public int Id { get; set; }
    }
}
