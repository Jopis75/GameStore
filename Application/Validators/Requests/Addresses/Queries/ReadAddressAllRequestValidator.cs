using FluentValidation;
using GameStore.Application.Features.Addresses.Requests.Queries;
using GameStore.Application.Validators.Requests.Common.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Validators.Requests.Addresses.Queries
{
    public class ReadAddressAllRequestValidator : AbstractValidator<ReadAddressAllRequest>
    {
        public ReadAddressAllRequestValidator()
        {
            Include(new PaginationRequestValidator<AddressDto>());
        }
    }
}
