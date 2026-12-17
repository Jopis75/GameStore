using GameStore.Application.Features.Common.Requests.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Features.Companies.Requests.Queries
{
    public class ReadCompanyAllRequest : PaginationRequest<CompanyDto>
    {
    }
}
