using MongoDB.Driver;
using payments_microservice_clean_arch.Core.Domain.Entities;
using payments_microservice_clean_arch.Core.Domain.Interfaces;

namespace payments_microservice_clean_arch.Infrastructure.Persistence
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly MongoDbContext _context;

        public PaymentRepository(MongoDbContext context)
        {
            _context = context;
        }

        public async Task CreatePaymentAsync(Payment payment)
        {
            await _context.Payments.InsertOneAsync(payment);
        }

        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
        {
            return await _context.Payments.Find(p => true).ToListAsync();
        }

        public async Task<Payment?> GetPaymentByOrderIdAsync(string orderId)
        {
            return await _context.Payments.Find(p => p.OrderId == orderId).FirstOrDefaultAsync();
        }

        public async Task UpdatePaymentAsync(Payment payment)
        {
            var filter = Builders<Payment>.Filter.Eq(p => p.Id, payment.Id);
            await _context.Payments.ReplaceOneAsync(filter, payment);
        }
    }
}
