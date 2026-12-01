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
    public class UpdateCompanyRequestHandler(ICompanyEventSourcingHandler companyEventSourcingHandler, IValidator<UpdateCompanyRequest> validator, ILoggerService<UpdateCompanyRequestHandler> loggerService) : IRequestHandler<UpdateCompanyRequest, HttpResponseDto<CompanyDto>>
    {
        public async Task<HttpResponseDto<CompanyDto>> Handle(UpdateCompanyRequest updateCompanyRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleUpdateCompanyRequest";
            var companyEventsTopicEnvironmentVariable = "COMPANY_EVENTS_TOPIC";

            try
            {
                loggerService.LogBeginInformation(methodName, updateCompanyRequest);

                if (updateCompanyRequest == null)
                {
                    return loggerService.LogArgumentNullException<CompanyDto>(new ArgumentNullException(nameof(updateCompanyRequest)), methodName);
                }

                var validationResult = await validator.ValidateAsync(updateCompanyRequest, cancellationToken);

                if (!validationResult.IsValid)
                {
                    return loggerService.LogValidationException<CompanyDto>(new ValidationException(validationResult.Errors), methodName);
                }

                var topic = Environment.GetEnvironmentVariable(companyEventsTopicEnvironmentVariable);

                if (topic == null)
                {
                    return loggerService.LogArgumentNullException<CompanyDto>(new ArgumentNullException($"Could not find environment variable {companyEventsTopicEnvironmentVariable}."), methodName);
                }

                var companyAggregate = await companyEventSourcingHandler.ReadByAggregateIdAsync(updateCompanyRequest.Id);
                companyAggregate.UpdateCompany(
                    updateCompanyRequest.Name,
                    updateCompanyRequest.TradeName,
                    updateCompanyRequest.CompanyType,
                    updateCompanyRequest.Industry,
                    updateCompanyRequest.ParentCompanyId,
                    updateCompanyRequest.HeadquarterId,
                    updateCompanyRequest.LogoImageUri,
                    updateCompanyRequest.EmailAddress,
                    updateCompanyRequest.PhoneNumber,
                    updateCompanyRequest.WebsiteUrl);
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
