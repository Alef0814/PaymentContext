using System.Runtime.CompilerServices;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.ValueObjects;

namespace PaymentContextTests
{
    [ TestClass]
    public class StudentTests
    {     
        private readonly Name _name;
        private readonly Document _document;
        private readonly Email _email;
        private readonly Address _address;
        private readonly Student _student;
        private readonly Subscription _subscription;

            public StudentTests()
            {
                _name = new Name("Ragnar" , "Lotheblock");
                _document = new Document("15744277846" , EDocumentType.CPF);
                _email = new Email("Ragnar23@.com");
                _address = new Address("Rua 1" , "371" , "Bairro Kattegat", "SP", "NG", "Brasil" ,"12456-000");
                _student = new Student (_name, _document, _email);
                _subscription = new Subscription(null);
        
            }
        [TestMethod]
        public void ShouldReturnErrorWhenHadActiveSubscription()
        {
            var payment = new PaypalPayment("12345678", DateTime.Now, DateTime.Now.AddDays(5), 10, 10 , "Ragnar CORP", _document, _address, _email);
            _subscription.AddPayment(payment);
            _student.AddSubscription(_subscription);
            _student.AddSubscription(_subscription);

            Assert.IsTrue(_student.Invalid);
        }

        [TestMethod]

        public void ShouldReturnErrorWhenSubscriptionHasnoPayment()
        {

            _student.AddSubscription(_subscription);
            Assert.IsTrue(_student.Invalid);
    
        }



        public void ShouldReturnSuccessWhenHadNoActiveSubscription()
        {
            var payment = new PaypalPayment("12345678", DateTime.Now, DateTime.Now.AddDays(5), 10, 10 , "Ragnar CORP", _document, _address, _email);
            _subscription.AddPayment(payment);
            _student.AddSubscription(_subscription);
            Assert.IsTrue(_student.Valid);
        }
    }
}