using MongoDB.Driver;
using payments_microservice_clean_arch.Core.Domain.Entities;

namespace payments_microservice_clean_arch.Infrastructure.Persistence
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetConnectionString("MongoConnection"));
            _database = client.GetDatabase("PaymentsDb");
        }

        public IMongoCollection<Payment> Payments => _database.GetCollection<Payment>("Payments");
    }
}
