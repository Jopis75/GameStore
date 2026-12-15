using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.VideoGames.Requests.Commands;
using GameStore.Application.Features.VideoGames.Requests.Queries;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.API.Controllers
{
    [Route("api/[controller]")]
    //[Authorize]
    [ApiController]
    public class VideoGameController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<VideoGameDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateVideoGameRequest createVideoGameRequest)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(createVideoGameRequest, cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpDelete]
        [Route("DeleteAsync/{id}")]
        [ProducesResponseType(typeof(HttpResponseDto<VideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(new DeleteVideoGameRequest { Id = id }, cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpPost]
        [Route("DownloadExcelFileByConsoleIdAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<FileDownloadResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DownloadExcelFileByConsoleIdAsync([FromBody] DownloadExcelFileByConsoleIdRequest downloadExcelFileByConsoleIdRequest)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(downloadExcelFileByConsoleIdRequest, cancellationTokenSource.Token);
            return httpResponseDto.Successful
                ? File(httpResponseDto.Data[0].FileContents, httpResponseDto.Data[0].ContentType, httpResponseDto.Data[0].FileDownloadName)
                : StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<VideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReadAllAsync()
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(new ReadVideoGameAllRequest(), cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpGet]
        [Route("ReadByIdAsync/{id}")]
        [ProducesResponseType(typeof(HttpResponseDto<VideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReadByIdAsync(int id)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(new ReadVideoGameByIdRequest { Id = id }, cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpGet]
        [Route("ReadMostPlayedByConsoleIdAsync/{consoleId}")]
        [ProducesResponseType(typeof(HttpResponseDto<VideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReadMostPlayedByConsoleIdAsync(int consoleId)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(new ReadMostPlayedVideoGameByConsoleIdRequest { ConsoleId = consoleId }, cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<VideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateVideoGameRequest updateVideoGameRequest)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(updateVideoGameRequest, cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpPost]
        [Route("UploadGameStoreFileAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<GameStoreFileUploadResponseDto<VideoGameDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UploadGameStoreFileAsync(IFormFile formFile)
        {
            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(3000);

            var httpResponseDto = await mediator.Send(new UploadGameStoreFileRequest { FormFile = formFile }, cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }
    }
}
