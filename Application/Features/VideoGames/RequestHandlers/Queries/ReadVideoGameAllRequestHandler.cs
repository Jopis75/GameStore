using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Addresses.Requests.Queries;
using GameStore.Application.Features.VideoGames.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.VideoGames.RequestHandlers.Queries
{
    public class ReadVideoGameAllRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadVideoGameAllRequest> validator, ILoggerService<ReadVideoGameAllRequestHandler> loggerService) : IRequestHandler<ReadVideoGameAllRequest, HttpResponseDto<PaginationResponseDto<VideoGameDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<VideoGameDto>>> Handle(ReadVideoGameAllRequest readVideoGameAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadVideoGameAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readVideoGameAllRequest);

                if (readVideoGameAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<VideoGameDto>>(new ArgumentNullException(nameof(readVideoGameAllRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readVideoGameAllRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<VideoGameDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.VideoGameRepository.ReadAllAsync(readVideoGameAllRequest.PageIndex, readVideoGameAllRequest.PageSize, cancellationToken);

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
