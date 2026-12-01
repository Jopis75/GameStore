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
    public class UpdateAddressRequestHandler(IAddressEventSourcingHandler addressEventSourcingHandler, IValidator<UpdateAddressRequest> validator, ILoggerService<UpdateAddressRequestHandler> loggerService) : IRequestHandler<UpdateAddressRequest, HttpResponseDto<AddressDto>>
    {
        public async Task<HttpResponseDto<AddressDto>> Handle(UpdateAddressRequest updateAddressRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleUpdateAddressRequest";
            var addressEventsTopicEnvironmentVariable = "ADDRESS_EVENTS_TOPIC";

            try
            {
                loggerService.LogBeginInformation(methodName, updateAddressRequest);

                if (updateAddressRequest == null)
                {
                    return loggerService.LogArgumentNullException<AddressDto>(new ArgumentNullException(nameof(updateAddressRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(updateAddressRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<AddressDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var topic = Environment.GetEnvironmentVariable(addressEventsTopicEnvironmentVariable);

                if (topic == null)
                {
                    return loggerService.LogArgumentNullException<AddressDto>(new ArgumentNullException($"Could not find environment variable {addressEventsTopicEnvironmentVariable}."), methodName);
                }

                var addressAggregate = await addressEventSourcingHandler.ReadByAggregateIdAsync(updateAddressRequest.Id);
                addressAggregate.UpdateAddress(updateAddressRequest.StreetAddress, updateAddressRequest.PostalCode, updateAddressRequest.City, updateAddressRequest.State, updateAddressRequest.Country);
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
