namespace payments_microservice_clean_arch.Core.Application.DTOs
{
    public class OrderEventDto
    {
        public string Event { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
    }
}
