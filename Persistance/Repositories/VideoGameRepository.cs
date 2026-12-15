using Abp.Linq.Expressions;
using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using GameStore.Domain.Entities;
using GameStore.Domain.Filters;
using GameStore.Persistance.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GameStore.Persistance.Repositories
{
    public class VideoGameRepository(GameStoreDbContextFactory gameStoreDbContextFactory, IMapper mapper) : RepositoryBase<VideoGame, VideoGameDto, VideoGameFilter>(gameStoreDbContextFactory, mapper), IVideoGameRepository
    {
        public async Task<PaginationResponseDto<VideoGameDto>> ReadByConsoleIdAsync(int consoleId, int pageIndex, int pageSize, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Include(videoGame => videoGame.Developer)
                    .ThenInclude(developer => developer.Headquarter)
                .Include(videoGame => videoGame.ConsoleVideoGames)
                    .ThenInclude(consoleVideoGame => consoleVideoGame.Console)
                .Include(videoGame => videoGame.VideoGameGenres)
                    .ThenInclude(videoGameGenre => videoGameGenre.Genre)
                .Include(videoGame => videoGame.Trophies)
                .Include(videoGame => videoGame.Reviews)
                .Where(videoGame => videoGame.ConsoleVideoGames.Any(consoleVideoGame => consoleVideoGame.ConsoleId == consoleId));

            var totalCount = await videoGames.CountAsync(cancellationToken);
            var paginatedVideoGames = await videoGames.Skip(pageIndex * pageSize).Take(pageSize).ToArrayAsync(cancellationToken);

            return new PaginationResponseDto<VideoGameDto>(paginatedVideoGames.Select(mapper.Map<VideoGameDto>), pageIndex, pageSize, totalCount);
        }

        public async Task<IEnumerable<VideoGameDto>> ReadByDeveloperIdAsync(int developerId, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(videoGame => videoGame.DeveloperId == developerId)
                .ToArrayAsync(cancellationToken);

            return videoGames.Select(mapper.Map<VideoGameDto>);
        }

        protected override async Task<IEnumerable<VideoGameDto>> ReadByFilterAsync(VideoGameFilter filter, Expression<Func<VideoGame, bool>> predicate, CancellationToken cancellationToken)
        {
            if (filter.DeveloperId != null)
            {
                predicate = predicate.And(console => console.DeveloperId == filter.DeveloperId);
            }

            if (filter.ImageUri != null)
            {
                predicate = predicate.And(console => console.ImageUri != null && EF.Functions.Like(console.ImageUri, $"{filter.ImageUri}%"));
            }

            if (filter.Name != null)
            {
                predicate = predicate.And(console => EF.Functions.Like(console.Name, $"{filter.Name}%"));
            }

            if (filter.Price != null)
            {
                predicate = predicate.And(console => console.Price == filter.Price);
            }

            if (filter.PurchaseDate != null)
            {
                predicate = predicate.And(console => console.PurchaseDate.Date == filter.PurchaseDate.Value.Date);
            }

            if (filter.ReleaseDate != null)
            {
                predicate = predicate.And(console => console.ReleaseDate.Date == filter.ReleaseDate.Value.Date);
            }

            if (filter.Url != null)
            {
                predicate = predicate.And(console => console.Url != null && EF.Functions.Like(console.Url, $"{filter.Url}%"));
            }

            if (filter.Title != null)
            {
                predicate = predicate.And(videoGame => EF.Functions.Like(videoGame.Title, $"{filter.Title}%"));
            }

            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(predicate)
                .ToArrayAsync(cancellationToken);

            return videoGames.Select(mapper.Map<VideoGameDto>);
        }

        public async Task<IEnumerable<VideoGameDto>> ReadByPublisherIdAsync(int publisherId, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(videoGame => videoGame.PublisherId == publisherId)
                .ToArrayAsync(cancellationToken);

            return videoGames.Select(mapper.Map<VideoGameDto>);
        }

        public async Task<IEnumerable<VideoGameDto>> ReadByPriceAsync(decimal fromPrice, decimal toPrice, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(videoGame => videoGame.Price >= fromPrice && videoGame.Price <= toPrice)
                .ToArrayAsync(cancellationToken);

            return videoGames.Select(mapper.Map<VideoGameDto>);
        }

        public async Task<IEnumerable<VideoGameDto>> ReadByPurchaseDateAsync(DateTime fromPurchaseDate, DateTime toPurchaseDate, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(videoGame => videoGame.PurchaseDate.Date >= fromPurchaseDate.Date && videoGame.PurchaseDate.Date <= toPurchaseDate.Date)
                .ToArrayAsync(cancellationToken);

            return videoGames.Select(mapper.Map<VideoGameDto>);
        }

        public async Task<IEnumerable<VideoGameDto>> ReadByReleaseDateAsync(DateTime fromReleaseDate, DateTime toReleaseDate, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(videoGame => videoGame.ReleaseDate.Date >= fromReleaseDate.Date && videoGame.ReleaseDate.Date <= toReleaseDate.Date)
                .ToArrayAsync(cancellationToken);

            return videoGames.Select(mapper.Map<VideoGameDto>);
        }

        public async Task<IEnumerable<VideoGameDto>> ReadByTitleAsync(string title, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGames = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(videoGame => EF.Functions.Like(videoGame.Title, $"{title}%"))
                .ToArrayAsync(cancellationToken);

            return videoGames.Select(mapper.Map<VideoGameDto>);
        }

        public async Task<VideoGameDto> ReadByTitleExactAsync(string title, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGame = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Where(videoGame => videoGame.Title == title)
                .SingleOrDefaultAsync(cancellationToken);

            if (videoGame == null)
            {
                return NullObject;
            }

            return mapper.Map<VideoGameDto>(videoGame);
        }

        public async Task<VideoGameDto> ReadMostPlayedByConsoleIdAsync(int consoleId, CancellationToken cancellationToken)
        {
            using var gameStoreDbContext = gameStoreDbContextFactory.CreateGameStoreDbContext();

            var videoGame = await gameStoreDbContext
                .Set<VideoGame>()
                .AsNoTracking()
                .Include(videoGame => videoGame.Developer)
                    .ThenInclude(company => company.Headquarter)
                .Include(videoGame => videoGame.Reviews)
                .Include(videoGame => videoGame.ConsoleVideoGames)
                    .ThenInclude(consoleVidoeGame => consoleVidoeGame.Console)
                //.Include(videoGame => videoGame.ConsoleVideoGames)
                //    .ThenInclude(consoleVidoeGame => consoleVidoeGame.VideoGame)
                .Include(videoGame => videoGame.VideoGameGenres)
                    .ThenInclude(videoGameGenre => videoGameGenre.Genre)
                .Include(videoGame => videoGame.Trophies)
                .Where(videoGame => videoGame.ConsoleVideoGames.Any(consoleVideoGame => consoleVideoGame.ConsoleId == consoleId))
                .OrderByDescending(videoGame => videoGame.TotalTimePlayed)
                .FirstOrDefaultAsync(cancellationToken);

            if (videoGame == null)
            {
                return NullObject;
            }

            return mapper.Map<VideoGameDto>(videoGame);
        }
    }
}
