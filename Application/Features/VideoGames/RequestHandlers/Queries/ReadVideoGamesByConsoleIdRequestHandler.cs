using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.VideoGames.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.VideoGames.RequestHandlers.Queries
{
    public class ReadVideoGamesByConsoleIdRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadVideoGamesByConsoleIdRequest> validator, ILoggerService<ReadVideoGamesByConsoleIdRequestHandler> loggerService) : IRequestHandler<ReadVideoGamesByConsoleIdRequest, HttpResponseDto<PaginationResponseDto<VideoGameDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<VideoGameDto>>> Handle(ReadVideoGamesByConsoleIdRequest readVideoGamesByConsoleIdRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadVideoGamesByConsoleIdRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readVideoGamesByConsoleIdRequest);

                if (readVideoGamesByConsoleIdRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<VideoGameDto>>(new ArgumentNullException(nameof(readVideoGamesByConsoleIdRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readVideoGamesByConsoleIdRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<VideoGameDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.VideoGameRepository.ReadByConsoleIdAsync(readVideoGamesByConsoleIdRequest.ConsoleId, readVideoGamesByConsoleIdRequest.PageIndex, readVideoGamesByConsoleIdRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<VideoGameDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<VideoGameDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<VideoGameDto>>(ex, methodName);
            }
        }
    }
}
