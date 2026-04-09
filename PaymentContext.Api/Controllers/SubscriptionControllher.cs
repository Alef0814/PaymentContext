using Microsoft.AspNetCore.Mvc;
using PaymentContext.Domain.Commands;
using PaymentContext.Domain.Handlers;
using PaymentContext.Domain.Repositories;
using PaymentContext.Domain.Services;

namespace PaymentContext.Api.Controllers
{
    [ApiController]
    [Route("v1/subscriptions")]
    public class SubscriptionController : ControllerBase
    {
        [HttpPost("boleto")]
        public IActionResult CreateBoleto(
            [FromBody] CreateBoletoSubscriptionCommand command,
            [FromServices] IStudentRepostory repository,
            [FromServices] IEmailService emailService)
        {
            var handler = new SubscriptionHandler(repository, emailService);
            var result = (CommandResult)handler.Handle(command);

            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }
    }
}