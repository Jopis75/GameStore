using GameStore.Application.Dtos.General;
using GameStore.Application.Features.Addresses.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Addresses.RequestHandlers.Queries
{
    public class ReadAddressAllRequestHandler(IUnitOfWork unitOfWork, ILoggerService<ReadAddressAllRequestHandler> loggerService) : IRequestHandler<ReadAddressAllRequest, HttpResponseDto<AddressDto>>
    {
        public async Task<HttpResponseDto<AddressDto>> Handle(ReadAddressAllRequest readAddressAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadAddressAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readAddressAllRequest);

                if (readAddressAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<AddressDto>(new ArgumentNullException(nameof(readAddressAllRequest)), methodName);
                }

                var addressDtos = await unitOfWork.AddressRepository.ReadAllAsync(cancellationToken);

                return loggerService.LogDoneInformation<AddressDto>(methodName, addressDtos, addressDtos.Any() ? StatusCodes.Status200OK : StatusCodes.Status204NoContent);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<AddressDto>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<AddressDto>(ex, methodName);
            }
        }
    }
}
