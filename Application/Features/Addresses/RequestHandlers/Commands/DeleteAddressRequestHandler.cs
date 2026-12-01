using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Features.Addresses.Requests.Commands;
using GameStore.Application.Interfaces.EventSourcing.EventSourcingHandlers;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Addresses.RequestHandlers.Commands
{
    public class DeleteAddressRequestHandler(IAddressEventSourcingHandler addressEventSourcingHandler, IValidator<DeleteAddressRequest> validator, ILoggerService<DeleteAddressRequestHandler> loggerService) : IRequestHandler<DeleteAddressRequest, HttpResponseDto<AddressDto>>
    {
        public async Task<HttpResponseDto<AddressDto>> Handle(DeleteAddressRequest deleteAddressRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleDeleteAddressRequest";
            var addressEventsTopicEnvironmentVariable = "ADDRESS_EVENTS_TOPIC";

            try
            {
                loggerService.LogBeginInformation(methodName, deleteAddressRequest);

                if (deleteAddressRequest == null)
                {
                    return loggerService.LogArgumentNullException<AddressDto>(new ArgumentNullException(nameof(deleteAddressRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(deleteAddressRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<AddressDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var topic = Environment.GetEnvironmentVariable(addressEventsTopicEnvironmentVariable);

                if (topic == null)
                {
                    return loggerService.LogArgumentNullException<AddressDto>(new ArgumentNullException($"Could not find environment variable {addressEventsTopicEnvironmentVariable}."), methodName);
                }

                var addressAggregate = await addressEventSourcingHandler.ReadByAggregateIdAsync(deleteAddressRequest.Id);
                addressAggregate.DeleteAddress();
                await addressEventSourcingHandler.SaveAsync(topic, addressAggregate);

                return loggerService.LogDoneInformation<AddressDto>(methodName, [], StatusCodes.Status200OK);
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
