using payments_microservice_clean_arch.Core.Application.DTOs;
using payments_microservice_clean_arch.Core.Domain.Entities;
using payments_microservice_clean_arch.Core.Domain.Interfaces;

namespace payments_microservice_clean_arch.Core.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _repository;
        private readonly IMessageBusClient _messageBusClient;

        public PaymentService(IPaymentRepository repository, IMessageBusClient messageBusClient)
        {
            _repository = repository;
            _messageBusClient = messageBusClient;
        }

        public async Task<IEnumerable<PaymentReadDto>> GetAllPaymentsAsync()
        {
            var payments = await _repository.GetAllPaymentsAsync();
            return payments.Select(p => new PaymentReadDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                UserId = p.UserId,
                TotalAmount = p.TotalAmount,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            });
        }

        public async Task ProcessPaymentAsync(OrderEventDto orderEvent)
        {
            Console.WriteLine($"--> Payment Service: Processing payment for Order {orderEvent.OrderId}...");

            var payment = new Payment
            {
                OrderId = orderEvent.OrderId,
                UserId = orderEvent.UserId,
                TotalAmount = orderEvent.TotalAmount,
                Status = "Pending"
            };

            await _repository.CreatePaymentAsync(payment);

            // Simulate logic
            var isApproved = new Random().Next(0, 2) > 0; // 50/50 chance
            payment.Status = isApproved ? "Approved" : "Rejected";

            await _repository.UpdatePaymentAsync(payment);

            var eventType = isApproved ? "PaymentApproved" : "PaymentRejected";
            var resultDto = new OrderEventDto
            {
                Event = eventType,
                OrderId = payment.OrderId,
                UserId = payment.UserId,
                TotalAmount = payment.TotalAmount
            };

            try
            {
                _messageBusClient.PublishNewPayment(resultDto);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"--> Could not send asynchronously: {ex.Message}");
            }
        }
    }
}
