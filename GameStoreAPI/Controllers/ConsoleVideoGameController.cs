using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.ConsoleVideoGames.Requests.Commands;
using GameStore.Application.Features.ConsoleVideoGames.Requests.Queries;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GameStore.API.Controllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [Asp.Versioning.ApiVersion("1.0")]
    [Asp.Versioning.ApiVersion("2.0")]
    //[Authorize]
    [ApiController]
    public class ConsoleVideoGameController(IMediator mediator) : ControllerBase
    {
        private readonly CancellationTokenSource _cancellationTokenSource = new();

        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<ConsoleVideoGameDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateConsoleVideoGameRequest createConsoleVideoGameRequest)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(createConsoleVideoGameRequest, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpDelete]
        [Route("DeleteAsync/{id}")]
        [ProducesResponseType(typeof(HttpResponseDto<ConsoleVideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(new DeleteConsoleVideoGameRequest { Id = id }, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<PaginationResponseDto<ConsoleVideoGameDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReadAllAsync(int pageIndex, int pageSize)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(new ReadConsoleVideoGameAllRequest { PageIndex = pageIndex, PageSize = pageSize }, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpGet]
        [Route("ReadByIdAsync/{id}")]
        [ProducesResponseType(typeof(HttpResponseDto<ConsoleVideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReadByIdAsync(int id)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(new ReadConsoleVideoGameByIdRequest { Id = id }, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<ConsoleVideoGameDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateConsoleVideoGameRequest updateConsoleVideoGameRequest)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(updateConsoleVideoGameRequest, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }
    }
}
