using Flunt.Notifications;
using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.ValueObjects;




namespace PaymentContextTests 
{
    [TestClass]
    public class DocumentTests 
    {
        [TestMethod]
        public void ShouldReturnErrorWhenCNPJIsInvalid()
        {
            var doc = new Document ("123", EDocumentType.CNPJ );
            Assert.IsTrue(doc.Invalid);
        }

        [TestMethod]
        public void ShouldReturnSucessWhenCNPJIsIValid()
        {
            var doc = new Document("86842374000170" ,EDocumentType.CNPJ);
            Assert.IsTrue(doc.Valid);
        }
        
        
        [TestMethod]
        public void ShouldReturnErrorWhenCPFIsInvalid()
        {
            var doc = new Document("123", EDocumentType.CPF);
            Assert.IsTrue(doc.Invalid);
        }
        
        
        [TestMethod]
        [DataTestMethod]
        [DataRow("97187417713")]
        [DataRow("73625363135")]
        [DataRow("85716111300")]
        public void ShouldReturnSucessWhenCPFIsIValid(string cpf)
        {
            var doc = new Document(cpf, EDocumentType.CPF);
            Assert.IsTrue(doc.Valid);
        }
    }
}