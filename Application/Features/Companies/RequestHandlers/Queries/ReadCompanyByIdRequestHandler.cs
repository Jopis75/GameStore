using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Exceptions;
using GameStore.Application.Features.Companies.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Companies.RequestHandlers.Queries
{
    public class ReadCompanyByIdRequestHandler(IUnitOfWork unitOfWork, IValidator<ReadCompanyByIdRequest> validator, ILoggerService<ReadCompanyByIdRequestHandler> loggerService) : IRequestHandler<ReadCompanyByIdRequest, HttpResponseDto<CompanyDto>>
    {
        public async Task<HttpResponseDto<CompanyDto>> Handle(ReadCompanyByIdRequest readCompanyByIdRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadCompanyByIdRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readCompanyByIdRequest);

                if (readCompanyByIdRequest == null)
                {
                    return loggerService.LogArgumentNullException<CompanyDto>(new ArgumentNullException(nameof(readCompanyByIdRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(readCompanyByIdRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<CompanyDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var companyDto = await unitOfWork.CompanyRepository.ReadByIdAsync(readCompanyByIdRequest.Id, cancellationToken);

                if (companyDto.IsNullObject)
                {
                    return loggerService.LogNotFoundException<CompanyDto>(new NotFoundException($"Could not find Company object with Id {readCompanyByIdRequest.Id}."), methodName);
                }

                return loggerService.LogDoneInformation<CompanyDto>(methodName, [companyDto], StatusCodes.Status200OK);
            }
            catch (OperationCanceledException ex)
            {
                return loggerService.LogOperationCanceledException<CompanyDto>(ex, methodName);
            }
            catch (Exception ex)
            {
                return loggerService.LogException<CompanyDto>(ex, methodName);
            }
        }
    }
}
