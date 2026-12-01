using AutoMapper;
using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Features.Consoles.Requests.Commands;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Consoles.RequestHandlers.Commands
{
    public class CreateConsoleRequestHandler(IUnitOfWork unitOfWork, IMapper mapper, IValidator<CreateConsoleRequest> validator, ILoggerService<CreateConsoleRequestHandler> loggerService) : IRequestHandler<CreateConsoleRequest, HttpResponseDto<ConsoleDto>>
    {
        public async Task<HttpResponseDto<ConsoleDto>> Handle(CreateConsoleRequest createConsoleRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleCreateConsoleRequest";
            var consoleEventsTopicEnvironmentVariable = "CONSOLE_EVENTS_TOPIC";

            try
            {
                loggerService.LogBeginInformation(methodName, createConsoleRequest);

                if (createConsoleRequest == null)
                {
                    return loggerService.LogArgumentNullException<ConsoleDto>(new ArgumentNullException(nameof(createConsoleRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(createConsoleRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<ConsoleDto>(new ValidationException(validationResult.Errors), methodName);
                }



                return loggerService.LogDoneInformation<ConsoleDto>(methodName, [], StatusCodes.Status201Created);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<ConsoleDto>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<ConsoleDto>(ex, methodName);
            }
        }
    }
}
