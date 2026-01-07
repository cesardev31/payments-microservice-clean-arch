using payments_microservice_clean_arch.Core.Domain.Entities;

namespace payments_microservice_clean_arch.Core.Domain.Interfaces
{
    public interface IPaymentRepository
    {
        Task CreatePaymentAsync(Payment payment);
        Task<Payment?> GetPaymentByOrderIdAsync(string orderId);
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task UpdatePaymentAsync(Payment payment);
    }
}
