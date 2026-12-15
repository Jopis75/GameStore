using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Companies.Requests.Queries
{
    public class ReadCompanyAllRequest : IRequest<HttpResponseDto<PaginationResponseDto<CompanyDto>>>
    {
        public int PageIndex { get; set; }

        public int PageSize { get; set; }
    }
}
