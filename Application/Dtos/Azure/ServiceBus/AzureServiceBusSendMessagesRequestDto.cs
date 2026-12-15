using Azure.Messaging.ServiceBus;

namespace GameStore.Application.Dtos.Azure.ServiceBus
{
    public record class AzureServiceBusSendMessagesRequestDto
    {
        public string QueueOrTopicName { get; set; } = default!;

        public List<ServiceBusMessage> Messages { get; set; } = [];
    }
}
