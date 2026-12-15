using Azure.Messaging.ServiceBus;

namespace GameStore.Application.Dtos.Azure.ServiceBus
{
    public record class AzureServiceBusStopProcessingRequestDto
    {
        public ServiceBusProcessor? ServiceBusProcessor { get; set; }
    }
}
