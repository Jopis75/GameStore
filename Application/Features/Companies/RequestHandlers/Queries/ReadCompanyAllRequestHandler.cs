using GameStore.Application.Dtos.General;
using GameStore.Application.Features.Companies.Requests.Queries;
using GameStore.Application.Interfaces.Infrastructure;
using GameStore.Application.Interfaces.Persistance;
using GameStore.Domain.Dtos;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace GameStore.Application.Features.Companies.RequestHandlers.Queries
{
    public class ReadCompanyAllRequestHandler(IUnitOfWork unitOfWork, ILoggerService<ReadCompanyAllRequestHandler> loggerService) : IRequestHandler<ReadCompanyAllRequest, HttpResponseDto<CompanyDto>>
    {
        public async Task<HttpResponseDto<CompanyDto>> Handle(ReadCompanyAllRequest readCompanyAllRequest, CancellationToken cancellationToken)
        {
            var methodName = "HandleReadCompanyAllRequest";

            try
            {
                loggerService.LogBeginInformation(methodName, readCompanyAllRequest);

                if (readCompanyAllRequest == null)
                {
                    return loggerService.LogArgumentNullException<CompanyDto>(new ArgumentNullException(nameof(readCompanyAllRequest)), methodName);
                }

                var companyDtos = await unitOfWork.CompanyRepository.ReadAllAsync(cancellationToken);

                return loggerService.LogDoneInformation<CompanyDto>(methodName, companyDtos, companyDtos.Any() ? StatusCodes.Status200OK : StatusCodes.Status204NoContent);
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
