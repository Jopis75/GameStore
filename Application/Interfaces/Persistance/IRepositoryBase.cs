using GameStore.Application.Dtos.Common;
using GameStore.Domain.Dtos;
using GameStore.Domain.Entities;
using GameStore.Domain.Filters;

namespace GameStore.Application.Interfaces.Persistance
{
    public interface IRepositoryBase<TEntity, TDto, TFilter>
        where TEntity : EntityBase, new()
        where TDto : DtoBase, new()
        where TFilter : FilterBase, new()
    {
        TDto NullObject { get; }

        Task<TDto> CreateAsync(TDto dto, CancellationToken cancellationToken);

        Task<TDto> DeleteAsync(TDto dto, CancellationToken cancellationToken);

        Task<TDto> DeleteByIdAsync(int id, CancellationToken cancellationToken);

        Task<bool> ExistsAsync(int id, CancellationToken cancellationToken);

        Task<PaginationResponseDto<TDto>> ReadAllAsync(int pageIndex, int pageSize, CancellationToken cancellationToken);

        Task<TDto> ReadByIdAsync(int id, CancellationToken cancellationToken);

        Task<IEnumerable<TDto>> ReadByFilterAsync(TFilter filter, CancellationToken cancellationToken);

        Task<TDto> UpdateAsync(TDto dto, CancellationToken cancellationToken);
    }
}
