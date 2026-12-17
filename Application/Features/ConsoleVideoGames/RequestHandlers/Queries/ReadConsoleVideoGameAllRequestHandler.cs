using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.ConsoleVideoGames.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.ConsoleVideoGames.RequestHandlers.Queries
{
    public class ReadConsoleVideoGameAllRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadConsoleVideoGameAllRequest> validator, ILoggerService<ReadConsoleVideoGameAllRequestHandler> loggerService) : IRequestHandler<ReadConsoleVideoGameAllRequest, HttpResponseDto<PaginationResponseDto<ConsoleVideoGameDto>>>

    {
        public async Task<HttpResponseDto<PaginationResponseDto<ConsoleVideoGameDto>>> Handle(ReadConsoleVideoGameAllRequest readConsoleVideoGameAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadConsoleVideoGameAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readConsoleVideoGameAllRequest);

                if (readConsoleVideoGameAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<ConsoleVideoGameDto>>(new ArgumentNullException(nameof(readConsoleVideoGameAllRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readConsoleVideoGameAllRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<ConsoleVideoGameDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.ConsoleVideoGameRepository.ReadAllAsync(readConsoleVideoGameAllRequest.PageIndex, readConsoleVideoGameAllRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<ConsoleVideoGameDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<ConsoleVideoGameDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<ConsoleVideoGameDto>>(ex, methodName);
            }
        }
    }
}
