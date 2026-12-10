using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.VideoGames.Requests.Commands
{
    public class UploadGameStoreFileRequest : IRequest<HttpResponseDto<VideoGameDto>>
    {
        public IFormFile FormFile { get; set; } = default!;
    }
}
