using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Genres.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Genres.RequestHandlers.Queries
{
    public class ReadGenreAllRequestHandler(IUnitOfWork unitOfWork, ILoggerService<ReadGenreAllRequestHandler> loggerService) : IRequestHandler<ReadGenreAllRequest, HttpResponseDto<PaginationResponseDto<GenreDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<GenreDto>>> Handle(ReadGenreAllRequest readGenreAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadGenreAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readGenreAllRequest);

                if (readGenreAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<GenreDto>>(new ArgumentNullException(nameof(readGenreAllRequest)), methodName);
                }

                var paginationResponseDto = await unitOfWork.GenreRepository.ReadAllAsync(readGenreAllRequest.PageIndex, readGenreAllRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<GenreDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<GenreDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<GenreDto>>(ex, methodName);
            }
        }
    }
}
