using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Consoles.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Consoles.RequestHandlers.Queries
{
    public class ReadConsoleAllRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadConsoleAllRequest> validator, ILoggerService<ReadConsoleAllRequestHandler> loggerService) : IRequestHandler<ReadConsoleAllRequest, HttpResponseDto<PaginationResponseDto<ConsoleDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<ConsoleDto>>> Handle(ReadConsoleAllRequest readConsoleAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadConsolesAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readConsoleAllRequest);

                if (readConsoleAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<ConsoleDto>>(new ArgumentNullException(nameof(readConsoleAllRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readConsoleAllRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<ConsoleDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.ConsoleRepository.ReadAllAsync(readConsoleAllRequest.PageIndex, readConsoleAllRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<ConsoleDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<ConsoleDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<ConsoleDto>>(ex, methodName);
            }
        }
    }
}
