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
    public class ReadReviewsByVideoGameIdRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadReviewsByVideoGameIdRequest> validator, ILoggerService<ReadReviewsByVideoGameIdRequestHandler> loggerService) : IRequestHandler<ReadReviewsByVideoGameIdRequest, HttpResponseDto<PaginationResponseDto<ReviewDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<ReviewDto>>> Handle(ReadReviewsByVideoGameIdRequest readReviewsByVideoGameIdRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadReviewsByVideoGameIdRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readReviewsByVideoGameIdRequest);

                if (readReviewsByVideoGameIdRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<ReviewDto>>(new ArgumentNullException(nameof(readReviewsByVideoGameIdRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readReviewsByVideoGameIdRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<ReviewDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.ReviewRepository.ReadByVideoGameIdAsync(readReviewsByVideoGameIdRequest.PageIndex, readReviewsByVideoGameIdRequest.PageSize, readReviewsByVideoGameIdRequest.VideoGameId, cancellationToken);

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
