using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using MediatR;

namespace GameStore.Application.Features.Companies.Requests.Commands
{
    public class DeleteCompanyRequest : IRequest<HttpResponseDto<CompanyDto>>
    {
        public int Id { get; set; }
    }
}
