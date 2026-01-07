using payments_microservice_clean_arch.Core.Application.DTOs;

namespace payments_microservice_clean_arch.Core.Domain.Interfaces
{
    public interface IMessageBusClient
    {
        void PublishNewPayment(OrderEventDto orderEvent);
    }
}
