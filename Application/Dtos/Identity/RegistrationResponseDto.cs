namespace GameStore.Application.Dtos.Identity
{
    public record class RegistrationResponseDto
    {
        public string UserId { get; set; } = default!;
    }
}
