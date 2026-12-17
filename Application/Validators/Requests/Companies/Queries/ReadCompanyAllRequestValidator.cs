using FluentValidation;
using GameStore.Application.Features.Companies.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.Companies.Queries
{
    public class ReadCompanyAllRequestValidator : AbstractValidator<ReadCompanyAllRequest>
    {
        public ReadCompanyAllRequestValidator()
        {
            Include(new PaginationRequestValidator<CompanyDto>());
        }
    }
}
