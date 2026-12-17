using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Dtos.Identity;
using GameStore.Application.Exceptions;
using GameStore.Application.Interfaces.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Amqp.Framing;
using Microsoft.Extensions.Logging;

namespace GameStore.Infrastructure.Logging
{
    public class LoggerService<TCategoryName>(ILogger<TCategoryName> logger) : ILoggerService<TCategoryName>
    {
        public HttpResponseDto<TData> LogArgumentNullException<TData>(ArgumentNullException ex, string methodName)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(ex.Message, StatusCodes.Status400BadRequest);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }

        public HttpResponseDto<TData> LogBadRequestException<TData>(BadRequestException ex, string methodName)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(ex.Message, StatusCodes.Status400BadRequest);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }



        public void LogBeginInformation<TData>(string methodName, TData data)
            where TData : class, new()
        {
            logger.LogInformation($"Begin {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public void LogBeginInformation(string methodName)
        {
            logger.LogInformation($"Begin {methodName}");
        }

        public void LogBeginInformation(string methodName, string data)
        {
            logger.LogInformation($"Begin {methodName} {data}.");
        }



        public void LogDoneInformation<TData>(string methodName, TData data)
            where TData : class, new()
        {
            logger.LogInformation($"Done {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public HttpResponseDto<TData> LogDoneInformation<TData>(string methodName, TData data, int statusCode)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(data, statusCode);
            logger.LogInformation($"Done {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }

        public HttpResponseDto<TData> LogDoneInformation<TData>(string methodName, IEnumerable<TData> data, int statusCode)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(data.ToArray(), statusCode);
            logger.LogInformation($"Done {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }



        public void LogException<TData>(Exception ex, string methodName, TData data)
            where TData : class, new()
        {
            logger.LogError(ex, $"Error {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public HttpResponseDto<TData> LogException<TData>(Exception ex, string methodName)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(ex.Message, StatusCodes.Status500InternalServerError);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }



        public HttpResponseDto<TData> LogNotFoundException<TData>(NotFoundException ex, string methodName)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(ex.Message, StatusCodes.Status404NotFound);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }



        public void LogOperationCanceledException<TData>(OperationCanceledException ex, string methodName, TData data)
            where TData : class, new()
        {
            logger.LogError(ex, $"Canceled {methodName}" + " {@" + $"{typeof(TData).Name}" + "}.", data);
        }

        public HttpResponseDto<TData> LogOperationCanceledException<TData>(OperationCanceledException ex, string methodName)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(ex.Message, StatusCodes.Status500InternalServerError);
            logger.LogError(ex, $"Canceled {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }



        public HttpResponseDto<TData> LogValidationException<TData>(ValidationException ex, string methodName)
            where TData : class, new()
        {
            var httpResponseDto = new HttpResponseDto<TData>(ex.Message, StatusCodes.Status400BadRequest);
            logger.LogError(ex, $"Error {methodName}" + " {@HttpResponseDto}.", httpResponseDto);
            return httpResponseDto;
        }
    }
}
