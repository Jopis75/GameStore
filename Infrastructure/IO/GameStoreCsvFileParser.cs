using GameStore.Application.Dtos.General;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;

namespace GameStore.Infrastructure.IO
{
    public class GameStoreCsvFileParser(IUnitOfWork unitOfWork) : IGameStoreFileParser
    {
        public async Task<IEnumerable<GameStoreFileDto>> ParseAsync(string characterString, CancellationToken cancellationToken)
        {
            var gameStoreFileDtos = new List<GameStoreFileDto>();

            var rows = characterString.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            foreach (var row in rows)
            {
                var gameStoreFileDto = await ParseCsvFileRowAsync(row, cancellationToken);
                gameStoreFileDtos.Add(gameStoreFileDto);
            }

            return gameStoreFileDtos;
        }

        private async Task<GameStoreFileDto> ParseCsvFileRowAsync(string row, CancellationToken cancellationToken)
        {
            var gameStoreFileDto = new GameStoreFileDto();

            var columns = row.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (columns.Length != 8)
            {
                throw new ArgumentException();
            }

            // Parse the videogame titel.
            var videoGameTitle = columns[0];

            if (String.IsNullOrWhiteSpace(videoGameTitle))
            {
                throw new ArgumentException();
            }

            gameStoreFileDto.VideoGameDto.Title = videoGameTitle;

            // Parse the developer name. The developer company name must exist in db.
            var developerName = columns[1];

            if (String.IsNullOrWhiteSpace(developerName))
            {
                throw new ArgumentException();
            }

            var developerCompanyDto = await unitOfWork.CompanyRepository.ReadByNameExactAsync(developerName, cancellationToken);

            if (developerCompanyDto.IsNullObject)
            {
                throw new ArgumentException();
            }

            gameStoreFileDto.DeveloperCompanyDto.Id = developerCompanyDto.Id;
            gameStoreFileDto.DeveloperCompanyDto.Name = developerCompanyDto.Name;

            // Parse the publisher name. The publisher company name must exist in db.
            var publisherName = columns[2];

            if (String.IsNullOrWhiteSpace(publisherName))
            {
                throw new ArgumentException();
            }

            var publisherCompanyDto = await unitOfWork.CompanyRepository.ReadByNameExactAsync(publisherName, cancellationToken);

            if (publisherCompanyDto.IsNullObject)
            {
                throw new ArgumentException();
            }

            gameStoreFileDto.PublisherCompanyDto.Id = publisherCompanyDto.Id;
            gameStoreFileDto.PublisherCompanyDto.Name = publisherCompanyDto.Name;

            // Parse the console name. The console name must exist in db.
            var consoleName = columns[3];

            if (String.IsNullOrWhiteSpace(consoleName))
            {
                throw new ArgumentException();
            }

            var consoleDto = await unitOfWork.ConsoleRepository.ReadByNameExactAsync(consoleName, cancellationToken);

            if (consoleDto.IsNullObject)
            {
                throw new ArgumentException();
            }

            gameStoreFileDto.ConsoleDto.Id = consoleDto.Id;
            gameStoreFileDto.ConsoleDto.Name = consoleDto.Name;

            // Parse the gere names. The genre names must exist in db.
            var genreNames = columns[4].Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

            if (genreNames.Length == 0)
            {
                throw new ArgumentException();
            }

            foreach (var genreName in genreNames)
            {
                var genreDto = await unitOfWork.GenreRepository.ReadByNameExactAsync(genreName, cancellationToken);

                if (genreDto.IsNullObject)
                {
                    throw new ArgumentException();
                }

                gameStoreFileDto.GenreDtos.Add(genreDto);
            }

            // Parse the videogame release date.
            if (!DateTime.TryParse(columns[5], out var videoGameReleaseDate))
            {
                throw new ArgumentException();
            }

            gameStoreFileDto.VideoGameDto.ReleaseDate = videoGameReleaseDate;

            // Parse the videogame purchase date.
            if (!DateTime.TryParse(columns[6], out var videoGamePurchaseDate))
            {
                throw new ArgumentException();
            }

            gameStoreFileDto.VideoGameDto.PurchaseDate = videoGamePurchaseDate;

            // Parse the videogame price.
            if (!Decimal.TryParse(columns[7], out var videoGamePrice))
            {
                throw new ArgumentException();
            }

            gameStoreFileDto.VideoGameDto.Price = videoGamePrice;

            return gameStoreFileDto;
        }
    }
}
