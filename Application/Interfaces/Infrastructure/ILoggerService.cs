using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Exceptions;
using GameStore.Domain.Dtos;

namespace GameStore.Application.Interfaces.Infrastructure
{
    public interface ILoggerService<TCategoryName>
    {
        HttpResponseDto<TData> LogArgumentNullException<TData>(ArgumentNullException ex, string methodName)
            where TData : class, new();



        HttpResponseDto<TData> LogBadRequestException<TData>(BadRequestException ex, string methodName)
            where TData : class, new();



        void LogBeginInformation<TData>(string methodName, TData data)
            where TData : class, new();

        void LogBeginInformation(string methodName);

        void LogBeginInformation(string methodName, string data);



        void LogDoneInformation<TData>(string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TData> LogDoneInformation<TData>(string methodName, TData data, int statusCode)
            where TData : class, new();

        HttpResponseDto<TData> LogDoneInformation<TData>(string methodName, IEnumerable<TData> data, int statusCode)
            where TData : class, new();



        void LogException<TData>(Exception ex, string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TData> LogException<TData>(Exception ex, string methodName)
            where TData : class, new();



        HttpResponseDto<TData> LogNotFoundException<TData>(NotFoundException ex, string methodName)
            where TData : class, new();



        void LogOperationCanceledException<TData>(OperationCanceledException ex, string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TData> LogOperationCanceledException<TData>(OperationCanceledException ex, string methodName)
            where TData : class, new();



        HttpResponseDto<TDto> LogValidationException<TDto>(ValidationException ex, string methodName)
            where TDto : class, new();
    }
}
