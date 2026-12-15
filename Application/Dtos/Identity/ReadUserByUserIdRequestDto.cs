namespace GameStore.Application.Dtos.Identity
{
    public record class ReadUserByUserIdRequestDto
    {
        public string? UserId { get; set; }
    }
}
