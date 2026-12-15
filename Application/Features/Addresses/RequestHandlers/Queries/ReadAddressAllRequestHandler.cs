using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Addresses.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Addresses.RequestHandlers.Queries
{
    public class ReadAddressAllRequestHandler(IUnitOfWork unitOfWork, ILoggerService<ReadAddressAllRequestHandler> loggerService) : IRequestHandler<ReadAddressAllRequest, HttpResponseDto<PaginationResponseDto<AddressDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<AddressDto>>> Handle(ReadAddressAllRequest readAddressAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadAddressAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readAddressAllRequest);

                if (readAddressAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<AddressDto>>(new ArgumentNullException(nameof(readAddressAllRequest)), methodName);
                }

                var paginationResponseDto = await unitOfWork.AddressRepository.ReadAllAsync(readAddressAllRequest.PageIndex, readAddressAllRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<AddressDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<AddressDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<AddressDto>>(ex, methodName);
            }
        }
    }
}
