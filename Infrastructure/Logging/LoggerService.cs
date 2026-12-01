using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Exceptions;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace GameStore.Infrastructure.Logging
{
    public class LoggerService<TCategoryName>(ILogger<TCategoryName> logger) : ILoggerService<TCategoryName>
    {
        public HttpResponseDto<TDto> LogArgumentNullException<TDto>(ArgumentNullException ex, string methodName)
            where TDto : DtoBase, new()
        {
            var httpResponseDto = new HttpResponseDto<TDto>(ex.Message, StatusCodes.Status400BadRequest);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }

        public void LogBeginInformation<TData>(string methodName, TData data)
            where TData : class, new()
        {
            logger.LogInformation($"Begin {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public void LogDoneInformation<TData>(string methodName, TData data)
            where TData : class, new()
        {
            logger.LogInformation($"Done {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public HttpResponseDto<TDto> LogDoneInformation<TDto>(string methodName, IEnumerable<TDto> data, int statusCode)
            where TDto : DtoBase, new()
        {
            var httpResponseDto = new HttpResponseDto<TDto>(data.ToArray(), statusCode);
            logger.LogInformation($"Done {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }

        public void LogException<TData>(Exception ex, string methodName, TData data)
            where TData : class, new()
        {
            logger.LogError(ex, $"Error {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public HttpResponseDto<TDto> LogException<TDto>(Exception ex, string methodName)
            where TDto : DtoBase, new()
        {
            var httpResponseDto = new HttpResponseDto<TDto>(ex.Message, StatusCodes.Status500InternalServerError);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }

        public HttpResponseDto<TDto> LogNotFoundException<TDto>(NotFoundException ex, string methodName)
            where TDto : DtoBase, new()
        {
            var httpResponseDto = new HttpResponseDto<TDto>(ex.Message, StatusCodes.Status404NotFound);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }

        public void LogOperationCanceledException<TData>(OperationCanceledException ex, string methodName, TData data)
            where TData : class, new()
        {
            logger.LogError(ex, $"Canceled {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public HttpResponseDto<TDto> LogOperationCanceledException<TDto>(OperationCanceledException ex, string methodName)
            where TDto : DtoBase, new()
        {
            var httpResponseDto = new HttpResponseDto<TDto>(ex.Message, StatusCodes.Status500InternalServerError);
            logger.LogError(ex, $"Canceled {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }

        public HttpResponseDto<TDto> LogValidationException<TDto>(ValidationException ex, string methodName)
            where TDto : DtoBase, new()
        {
            var httpResponseDto = new HttpResponseDto<TDto>(ex.Message, StatusCodes.Status400BadRequest);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }
    }
}
