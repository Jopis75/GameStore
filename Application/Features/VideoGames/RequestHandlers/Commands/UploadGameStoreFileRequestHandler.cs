using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Features.VideoGames.Requests.Commands;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.VideoGames.RequestHandlers.Commands
{
    public class UploadGameStoreFileRequestHandler(IGameStoreFileService gameStoreFileService, IValidator<UploadGameStoreFileRequest> validator, ILoggerService<UploadGameStoreFileRequestHandler> loggerService) : IRequestHandler<UploadGameStoreFileRequest, HttpResponseDto<VideoGameDto>>
    {
        public async Task<HttpResponseDto<VideoGameDto>> Handle(UploadGameStoreFileRequest uploadGameStoreFileRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleUploadGameStoreFileRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, uploadGameStoreFileRequest);

                if (uploadGameStoreFileRequest == null)
                {
                    return loggerService.LogArgumentNullException<VideoGameDto>(new ArgumentNullException(nameof(uploadGameStoreFileRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(uploadGameStoreFileRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<VideoGameDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var videoGamesDtos = await gameStoreFileService.UploadAsync(uploadGameStoreFileRequest.FormFile, cancellationToken);

                return loggerService.LogDoneInformation<VideoGameDto>(methodName, videoGamesDtos, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<VideoGameDto>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<VideoGameDto>(ex, methodName);
            }
        }
    }
}
