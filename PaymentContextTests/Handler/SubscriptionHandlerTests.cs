using Flunt.Notifications;
using PaymentContext.Domain.Commands;
using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.Handlers;
using PaymentContext.Domain.ValueObjects;
using PaymentContextTests.Mocks;


namespace PaymentContextTests.Handler
{
    [TestClass]
    public class SubscriptionHandlerTests 
    {
        [TestMethod]
        public void ShouldReturnErrorWhenDocumentExist()
        {
            var handler = new SubscriptionHandler(new FakeStudentRepository(), new FakeEmailService());
            var command = new CreateBoletoSubscriptionCommand();

            command.FirstName="Ragnar";  
            command.LastName ="Lotheblock";
            command.Document="15744277846";  
            command.Email ="Ragnar23@gmail.com";
        
            command.BarCode ="12345678"; 
            command.BoletoNumber ="12345678";
        
            command.PaymentNumber="123456";
            command.PaidDate = DateTime.Now;
            command.ExpireDate= DateTime.Now.AddMonths(1); 
            command.Total= 60; 
            command.TotalPaid = 60; 
            command.Payer = "Ragnar CORP";
            command.PayerDocument="1234567811";
            command.PayerDocumentType = EDocumentType.CPF;
            command.PayerEmail ="Ragnar23@gmail.com";
            
            command.Street ="adc";
            command.Number ="qec";
            command.Neighborhood ="aasc";
            command.City ="as";
            command.State ="as";
            command.Country ="as";
            command.ZipCode ="as";
            
            handler.Handle(command);
            Assert.AreEqual(false, handler.Valid);

        }
    }
}