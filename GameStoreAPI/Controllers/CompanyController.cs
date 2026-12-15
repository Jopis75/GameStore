using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Companies.Requests.Commands;
using GameStore.Application.Features.Companies.Requests.Queries;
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
    public class CompanyController(IMediator mediator) : ControllerBase
    {
        private readonly CancellationTokenSource _cancellationTokenSource = new();

        [HttpPost]
        [Route("CreateAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<CompanyDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateAsync([FromBody] CreateCompanyRequest createCompanyRequest)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(createCompanyRequest, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpPost]
        [Route("CreateWithHeadquarterAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<CompanyDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> CreateWithHeadquarterAsync([FromBody] CreateCompanyWithHeadquarterRequest createCompanyWithHeadquarterRequest)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(createCompanyWithHeadquarterRequest, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpDelete]
        [Route("DeleteAsync/{id}")]
        [ProducesResponseType(typeof(HttpResponseDto<CompanyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(new DeleteCompanyRequest { Id = id }, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpGet]
        [Route("ReadAllAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<PaginationResponseDto<CompanyDto>>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReadAllAsync(int pageIndex, int pageSize)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(new ReadCompanyAllRequest { PageIndex = pageIndex, PageSize = pageSize }, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpGet]
        [Route("ReadByIdAsync/{id}")]
        [ProducesResponseType(typeof(HttpResponseDto<CompanyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ReadByIdAsync(int id)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(new ReadCompanyByIdRequest { Id = id }, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }

        [HttpPut]
        [Route("UpdateAsync")]
        [ProducesResponseType(typeof(HttpResponseDto<CompanyDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateAsync([FromBody] UpdateCompanyRequest updateCompanyRequest)
        {
            _cancellationTokenSource.CancelAfter(5000);

            var httpResponseDto = await mediator.Send(updateCompanyRequest, _cancellationTokenSource.Token);
            return StatusCode(httpResponseDto.StatusCode, httpResponseDto);
        }
    }
}
