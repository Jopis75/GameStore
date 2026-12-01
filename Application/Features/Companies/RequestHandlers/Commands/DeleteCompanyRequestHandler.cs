using FluentValidation;
using GameStore.Application.Dtos.General;
using GameStore.Application.Features.Companies.Requests.Commands;
using GameStore.Application.Interfaces.EventSourcing.EventSourcingHandlers;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Companies.RequestHandlers.Commands
{
    public class DeleteCompanyRequestHandler(ICompanyEventSourcingHandler companyEventSourcingHandler, IValidator<DeleteCompanyRequest> validator, ILoggerService<DeleteCompanyRequestHandler> loggerService) : IRequestHandler<DeleteCompanyRequest, HttpResponseDto<CompanyDto>>
    {
        public async Task<HttpResponseDto<CompanyDto>> Handle(DeleteCompanyRequest deleteCompanyRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleDeleteCompanyRequest";
            var companyEventsTopicEnvironmentVariable = "COMPANY_EVENTS_TOPIC";

            try
            {
                loggerService.LogBeginInformation(methodName, deleteCompanyRequest);

                if (deleteCompanyRequest == null)
                {
                    return loggerService.LogArgumentNullException<CompanyDto>(new ArgumentNullException(nameof(deleteCompanyRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(deleteCompanyRequest, cancellationToken);

                if (validationResult.IsValid == false)
                {
                    return loggerService.LogValidationException<CompanyDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var topic = Environment.GetEnvironmentVariable(companyEventsTopicEnvironmentVariable);

                if (topic == null)
                {
                    return loggerService.LogArgumentNullException<CompanyDto>(new ArgumentNullException($"Could not find environment variable {companyEventsTopicEnvironmentVariable}."), methodName);
                }

                var companyAggregate = await companyEventSourcingHandler.ReadByAggregateIdAsync(deleteCompanyRequest.Id);
                companyAggregate.DeleteCompany();
                await companyEventSourcingHandler.SaveAsync(topic, companyAggregate);

                return loggerService.LogDoneInformation<CompanyDto>(methodName, [], StatusCodes.Status200OK);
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
