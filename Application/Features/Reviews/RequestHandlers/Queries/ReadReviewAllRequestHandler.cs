using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Reviews.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Reviews.RequestHandlers.Queries
{
    public class ReadReviewAllRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadReviewAllRequest> validator, ILoggerService<ReadReviewAllRequestHandler> loggerService) : IRequestHandler<ReadReviewAllRequest, HttpResponseDto<PaginationResponseDto<ReviewDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<ReviewDto>>> Handle(ReadReviewAllRequest readReviewAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadReviewAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readReviewAllRequest);

                if (readReviewAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<ReviewDto>>(new ArgumentNullException(nameof(readReviewAllRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readReviewAllRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<ReviewDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.ReviewRepository.ReadAllAsync(readReviewAllRequest.PageIndex, readReviewAllRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<ReviewDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<ReviewDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<ReviewDto>>(ex, methodName);
            }
        }
    }
}
