using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Trophies.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Trophies.RequestHandlers.Queries
{
    public class ReadTrophyAllRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadTrophyAllRequest> validator, ILoggerService<ReadTrophyAllRequestHandler> loggerService) : IRequestHandler<ReadTrophyAllRequest, HttpResponseDto<PaginationResponseDto<TrophyDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<TrophyDto>>> Handle(ReadTrophyAllRequest readTrophyAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadTrophyAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readTrophyAllRequest);

                if (readTrophyAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<TrophyDto>>(new ArgumentNullException(nameof(readTrophyAllRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readTrophyAllRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<TrophyDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.TrophyRepository.ReadAllAsync(readTrophyAllRequest.PageIndex, readTrophyAllRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<TrophyDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<TrophyDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<TrophyDto>>(ex, methodName);
            }
        }
    }
}
