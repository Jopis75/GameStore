using GameStore.Application.Dtos.General;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using Microsoft.AspNetCore.Http;

namespace GameStore.Infrastructure.IO
{
    public class GameStoreFileService(IUnitOfWork unitOfWork, IGameStoreFileStreamReader gameStoreFileStreamReader, ILoggerService<GameStoreFileService> loggerService) : IGameStoreFileService
    {
        public async Task UploadAsync(IFormFile formFile, CancellationToken cancellationToken)
        {
            var methodName = "UploadAsync";

            await unitOfWork.BeginTransactionAsync(cancellationToken);

            try
            {
                var gameStoreFileDtos = await gameStoreFileStreamReader.ReadAsync(formFile, cancellationToken);

                foreach (var gameStoreFileDto in gameStoreFileDtos)
                {
                    var videoGameDto = await CreateOrUpdateVideoGameAsync(gameStoreFileDto, cancellationToken);

                    await CreateOrUpdateVideoGameGenresAsync(videoGameDto.Id, gameStoreFileDto.GenreDtos, cancellationToken);
                }
            }
            catch (OperationCanceledException ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                loggerService.LogOperationCanceledException(ex, methodName);
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                loggerService.LogException(ex, methodName);
            }
        }

        public async Task UploadAsync(Stream stream, CancellationToken cancellationToken)
        {
            var methodName = "UploadAsync";

            try
            {
                var gameStoreFileDtos = await gameStoreFileStreamReader.ReadAsync(stream, cancellationToken);

                foreach (var gameStoreFileDto in gameStoreFileDtos)
                {
                    var videoGameDto = await CreateOrUpdateVideoGameAsync(gameStoreFileDto, cancellationToken);

                    await CreateOrUpdateVideoGameGenresAsync(videoGameDto.Id, gameStoreFileDto.GenreDtos, cancellationToken);
                }
            }
            catch (OperationCanceledException ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                loggerService.LogOperationCanceledException(ex, methodName);
            }
            catch (Exception ex)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);

                loggerService.LogException(ex, methodName);
            }
        }

        private async Task<VideoGameDto> CreateOrUpdateVideoGameAsync(GameStoreFileDto gameStoreFileDto, CancellationToken cancellationToken)
        {
            var videoGameDto = await unitOfWork.VideoGameRepository.ReadByTitleExactAsync(gameStoreFileDto.VideoGameDto.Title, cancellationToken);

            // Create if not exist.
            if (videoGameDto.IsNullObject)
            {
                var newVideoGameDto = new VideoGameDto
                {
                    Title = gameStoreFileDto.VideoGameDto.Title,
                    Name = gameStoreFileDto.VideoGameDto.Title,
                    ReleaseDate = gameStoreFileDto.VideoGameDto.ReleaseDate,
                    PurchaseDate = gameStoreFileDto.VideoGameDto.PurchaseDate,
                    Price = gameStoreFileDto.VideoGameDto.Price,
                    DeveloperId = gameStoreFileDto.DeveloperCompanyDto.Id,
                    PublisherId = gameStoreFileDto.PublisherCompanyDto.Id,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "System",
                    DeletedAt = null,
                    DeletedBy = String.Empty,
                    UpdatedAt = null,
                    UpdatedBy = String.Empty
                };

                var createdVideoGameDto = await unitOfWork.VideoGameRepository.CreateAsync(newVideoGameDto, cancellationToken);

                var consoleVideoGameDto = new ConsoleVideoGameDto
                {
                    ConsoleId = gameStoreFileDto.ConsoleDto.Id,
                    VideoGameId = createdVideoGameDto.Id,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "System",
                    DeletedAt = null,
                    DeletedBy = String.Empty,
                    UpdatedAt = null,
                    UpdatedBy = String.Empty
                };

                await unitOfWork.ConsoleVideoGameRepository.CreateAsync(consoleVideoGameDto, cancellationToken);

                return createdVideoGameDto;
            }
            else // Update if exist.
            {
                videoGameDto.Title = gameStoreFileDto.VideoGameDto.Title;
                videoGameDto.Name = gameStoreFileDto.VideoGameDto.Title;
                videoGameDto.ReleaseDate = gameStoreFileDto.VideoGameDto.ReleaseDate;
                videoGameDto.PurchaseDate = gameStoreFileDto.VideoGameDto.PurchaseDate;
                videoGameDto.Price = gameStoreFileDto.VideoGameDto.Price;
                videoGameDto.DeveloperId = gameStoreFileDto.DeveloperCompanyDto.Id;
                videoGameDto.PublisherId = gameStoreFileDto.PublisherCompanyDto.Id;
                videoGameDto.UpdatedAt = DateTime.Now;
                videoGameDto.UpdatedBy = "System";

                var updatedVideoGameDto = await unitOfWork.VideoGameRepository.UpdateAsync(videoGameDto, cancellationToken);

                var consoleVideoGameDtos = await unitOfWork.ConsoleVideoGameRepository.ReadByVideoGameIdAsync(updatedVideoGameDto.Id, cancellationToken);

                foreach (var consoleVideoGameDto in consoleVideoGameDtos)
                {
                    // Check if the video game is for a new console.
                    if (consoleVideoGameDto.ConsoleId != gameStoreFileDto.ConsoleDto.Id)
                    {
                        var newConsoleVideoGameDto = new ConsoleVideoGameDto
                        {
                            ConsoleId = gameStoreFileDto.ConsoleDto.Id,
                            VideoGameId = updatedVideoGameDto.Id,
                            CreatedAt = DateTime.Now,
                            CreatedBy = "System",
                            DeletedAt = null,
                            DeletedBy = String.Empty,
                            UpdatedAt = null,
                            UpdatedBy = String.Empty
                        };

                        await unitOfWork.ConsoleVideoGameRepository.CreateAsync(newConsoleVideoGameDto, cancellationToken);
                    }
                }

                return updatedVideoGameDto;
            }
        }

        private async Task<IEnumerable<VideoGameGenreDto>> CreateOrUpdateVideoGameGenresAsync(int videoGameId, List<GenreDto> genreDtos, CancellationToken cancellationToken)
        {
            var videoGameGenreDtos = await unitOfWork.VideoGameGenreRepository.ReadByVideoGameIdAsync(videoGameId, cancellationToken);

            foreach (var videoGameGenreDto in videoGameGenreDtos)
            {
                await unitOfWork.VideoGameGenreRepository.DeleteAsync(videoGameGenreDto, cancellationToken);
            }

            var createdVideoGameGenreDtos = new List<VideoGameGenreDto>();

            foreach (var genreDto in genreDtos)
            {
                var videoGameGenreDto = new VideoGameGenreDto
                {
                    VideoGameId = videoGameId,
                    GenreId = genreDto.Id,
                    CreatedAt = DateTime.Now,
                    CreatedBy = "System",
                    DeletedAt = null,
                    DeletedBy = String.Empty,
                    UpdatedAt = null,
                    UpdatedBy = String.Empty
                };

                var createdVideoGameGenreDto = await unitOfWork.VideoGameGenreRepository.CreateAsync(videoGameGenreDto, cancellationToken);

                createdVideoGameGenreDtos.Add(createdVideoGameGenreDto);
            }

            return createdVideoGameGenreDtos;
        }
    }
}
