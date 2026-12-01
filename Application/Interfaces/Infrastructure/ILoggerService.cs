using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Exceptions;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Interfaces.Infrastructure
{
    public interface ILoggerService<TCategoryName>
    {
        HttpResponseDto<TDto> LogArgumentNullException<TDto>(ArgumentNullException ex, string methodName)
            where TDto : DtoBase, new();

        void LogBeginInformation<TData>(string methodName, TData data)
            where TData : class, new();

        void LogDoneInformation<TData>(string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TDto> LogDoneInformation<TDto>(string methodName, IEnumerable<TDto> data, int statusCode)
            where TDto : DtoBase, new();

        void LogException<TData>(Exception ex, string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TDto> LogException<TDto>(Exception ex, string methodName)
            where TDto : DtoBase, new();

        HttpResponseDto<TDto> LogNotFoundException<TDto>(NotFoundException ex, string methodName)
            where TDto : DtoBase, new();

        void LogOperationCanceledException<TData>(OperationCanceledException ex, string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TDto> LogOperationCanceledException<TDto>(OperationCanceledException ex, string methodName)
            where TDto : DtoBase, new();

        HttpResponseDto<TDto> LogValidationException<TDto>(ValidationException ex, string methodName)
            where TDto : DtoBase, new();
    }
}
