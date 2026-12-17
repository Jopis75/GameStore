using GameStore.Application.Features.Common.Requests.Queries;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Features.Addresses.Requests.Queries
{
    public class ReadAddressAllRequest : PaginationRequest<AddressDto>
    {
    }
}
