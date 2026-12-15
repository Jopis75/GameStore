namespace GameStore.Domain.Dtos
{
    public record class ConsoleDto : ProductDto
    {
        public List<ConsoleVideoGameDto> ConsoleVideoGames { get; set; } = [];
    }
}
