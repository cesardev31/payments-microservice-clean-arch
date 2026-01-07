using Microsoft.AspNetCore.Mvc;
using payments_microservice_clean_arch.Core.Application.DTOs;
using payments_microservice_clean_arch.Core.Application.Services;

namespace payments_microservice_clean_arch.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        [EndpointSummary("Obtener Historial de Pagos")]
        [EndpointDescription("Retorna una lista de todos los pagos procesados y sus estados (Aprobado/Rechazado).")]
        [ProducesResponseType(typeof(IEnumerable<PaymentReadDto>), 200)]
        public async Task<ActionResult<IEnumerable<PaymentReadDto>>> GetPayments()
        {
            Console.WriteLine("--> Getting Payments...");
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(payments);
        }

        [HttpGet("health")]
        [EndpointSummary("Health Check")]
        [EndpointDescription("Verifica si el microservicio está en ejecución.")]
        public ActionResult GetHealth()
        {
            return Ok("Payments Service is Up and Running");
        }

        [HttpGet("status")]
        [EndpointSummary("Estado del Servicio")]
        [EndpointDescription("Devuelve información detallada del estado del servicio y fecha actual.")]
        public ActionResult GetStatus()
        {
            return Ok(new { Service = "Payments", Status = "Active", Time = DateTime.UtcNow });
        }
    }
}
