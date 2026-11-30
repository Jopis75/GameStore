using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Exceptions;
using MediatR;

namespace GameStore.Application.Interfaces.Infrastructure
{
    public interface ILoggerService<TCategoryName>
    {
        HttpResponseDto<TRequest> LogArgumentNullException<TRequest>(ArgumentNullException ex, string methodName)
            where TRequest : IRequest<HttpResponseDto<TRequest>>, new();

        void LogBeginInformation<TData>(string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TRequest> LogDoneInformation<TRequest>(string methodName, TRequest request, int statusCode)
            where TRequest : IRequest<HttpResponseDto<TRequest>>, new();

        void LogDoneInformation<TData>(string methodName, TData data)
            where TData : class, new();

        HttpResponseDto<TRequest> LogException<TRequest>(Exception ex, string methodName)
            where TRequest : IRequest<HttpResponseDto<TRequest>>, new();

        void LogException<TData>(Exception ex, string methodName, TData data)
            where TData : class, new();

        void LogException(Exception ex, string methodName);

        HttpResponseDto<TRequest> LogNotFoundException<TRequest>(NotFoundException ex, string methodName)
            where TRequest : IRequest<HttpResponseDto<TRequest>>, new();

        HttpResponseDto<TRequest> LogOperationCanceledException<TRequest>(OperationCanceledException ex, string methodName)
            where TRequest : IRequest<HttpResponseDto<TRequest>>, new();

        void LogOperationCanceledException<TData>(OperationCanceledException ex, string methodName, TData data)
            where TData : class, new();

        void LogOperationCanceledException(OperationCanceledException ex, string methodName);

        HttpResponseDto<TRequest> LogValidationException<TRequest>(ValidationException ex, string methodName)
            where TRequest : IRequest<HttpResponseDto<TRequest>>, new();
    }
}
