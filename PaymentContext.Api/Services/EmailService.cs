using PaymentContext.Domain.Services;

namespace PaymentContext.Api.Services
{
    public class EmailService : IEmailService
    {
        public void Send(string to, string email, string subject, string body)
        {
            // Por enquanto só loga no console
            Console.WriteLine($"Enviando e-mail para {email} - Assunto: {subject}");
        }
    }
}