using payments_microservice_clean_arch.Core.Application.DTOs;
using payments_microservice_clean_arch.Core.Domain.Entities;

namespace payments_microservice_clean_arch.Core.Application.Services
{
    public interface IPaymentService
    {
        Task ProcessPaymentAsync(OrderEventDto orderEvent);
        Task<IEnumerable<PaymentReadDto>> GetAllPaymentsAsync();
    }
}
