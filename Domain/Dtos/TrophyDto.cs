using GameStore.Domain.Enums;

namespace GameStore.Domain.Dtos
{
    public record class TrophyDto : DtoBase
    {
        public string Name { get; set; } = default!;

        public string Description { get; set; } = default!;

        public string IconUrl { get; set; } = default!;

        public TrophyValue TrophyValue { get; set; }

        public VideoGameDto VideoGame { get; set; } = default!;

        public int VideoGameId { get; set; }
    }
}
