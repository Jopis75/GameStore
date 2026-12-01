using FluentValidation;
using GameStore.Application.Aggregates;
using GameStore.Application.Dtos.General;
using GameStore.Application.Features.Addresses.Requests.Commands;
using GameStore.Application.Interfaces.EventSourcing.EventSourcingHandlers;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Addresses.RequestHandlers.Commands
{
    public class CreateAddressRequestHandler(IAddressEventSourcingHandler addressEventSourcingHandler, IValidator<CreateAddressRequest> validator, ILoggerService<CreateAddressRequestHandler> loggerService) : IRequestHandler<CreateAddressRequest, HttpResponseDto<AddressDto>>
    {
        public async Task<HttpResponseDto<AddressDto>> Handle(CreateAddressRequest createAddressRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleCreateAddressRequest";
            var addressEventsTopicEnvironmentVariable = "ADDRESS_EVENTS_TOPIC";

            try
            {
                loggerService.LogBeginInformation(methodName, createAddressRequest);

                if (createAddressRequest == null)
                {
                    return loggerService.LogArgumentNullException<AddressDto>(new ArgumentNullException(nameof(createAddressRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(createAddressRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<AddressDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var topic = Environment.GetEnvironmentVariable(addressEventsTopicEnvironmentVariable);

                if (topic == null)
                {
                    return loggerService.LogArgumentNullException<AddressDto>(new ArgumentNullException($"Could not find environment variable {addressEventsTopicEnvironmentVariable}."), methodName);
                }

                var addressAggregate = new AddressAggregate(createAddressRequest.StreetAddress, createAddressRequest.PostalCode, createAddressRequest.City, createAddressRequest.State, createAddressRequest.Country);
                await addressEventSourcingHandler.SaveAsync(topic, addressAggregate);

                return loggerService.LogDoneInformation<AddressDto>(methodName, [], StatusCodes.Status201Created);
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
