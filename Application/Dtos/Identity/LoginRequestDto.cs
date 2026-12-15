namespace GameStore.Application.Dtos.Identity
{
    public record class LoginRequestDto
    {
        public bool LockoutOnFailure { get; set; }

        public string UserName { get; set; } = default!;

        public string Password { get; set; } = default!;
    }
}
