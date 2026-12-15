using GameStore.Domain.Dtos.Interfaces;

namespace GameStore.Domain.Dtos
{
    public abstract record class DtoBase : IDtoBase
    {
        public DateTime? CreatedAt { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? DeletedAt { get; set; }

        public string? DeletedBy { get; set; }

        public int Id { get; set; }

        public bool IsNullObject => Id == 0;

        public DateTime? UpdatedAt { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
