using FluentValidation;
using GameStore.Application.Dtos.Common;
using GameStore.Application.Features.Companies.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Companies.RequestHandlers.Queries
{
    public class ReadCompanyAllRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadCompanyAllRequest> validator, ILoggerService<ReadCompanyAllRequestHandler> loggerService) : IRequestHandler<ReadCompanyAllRequest, HttpResponseDto<PaginationResponseDto<CompanyDto>>>
    {
        public async Task<HttpResponseDto<PaginationResponseDto<CompanyDto>>> Handle(ReadCompanyAllRequest readCompanyAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadCompanyAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readCompanyAllRequest);

                if (readCompanyAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<PaginationResponseDto<CompanyDto>>(new ArgumentNullException(nameof(readCompanyAllRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readCompanyAllRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<PaginationResponseDto<CompanyDto>>(new ValidationException(validationResult.Errors), methodName);
                }

                var paginationResponseDto = await unitOfWork.CompanyRepository.ReadAllAsync(readCompanyAllRequest.PageIndex, readCompanyAllRequest.PageSize, cancellationToken);

                return loggerService.LogDoneInformation<PaginationResponseDto<CompanyDto>>(methodName, paginationResponseDto, StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<PaginationResponseDto<CompanyDto>>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<PaginationResponseDto<CompanyDto>>(ex, methodName);
            }
        }
    }
}
