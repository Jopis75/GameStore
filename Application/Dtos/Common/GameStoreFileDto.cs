using GameStore.Domain.Dtos;

namespace GameStore.Application.Dtos.Common
{
    public record class GameStoreFileDto
    {
        // Must exist in db.
        public ConsoleDto ConsoleDto { get; set; } = default!;

        // Must exist in db.
        public CompanyDto DeveloperCompanyDto { get; set; } = default!;

        // Must exist in db.
        public List<GenreDto> GenreDtos { get; set; } = [];

        // Must exist in db.
        public CompanyDto PublisherCompanyDto { get; set; } = default!;

        public VideoGameDto VideoGameDto { get; set; } = default!;
    }
}
