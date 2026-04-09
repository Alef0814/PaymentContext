using System.Security.Cryptography;
using Flunt.Notifications;
using PaymentContext.Domain;
using PaymentContext.Domain.Commands;
using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Enums;
using PaymentContext.Domain.Handlers;
using PaymentContext.Domain.ValueObjects;
using PaymentContextTests.Mocks;


namespace PaymentContextTests.Handler
{
    [TestClass]
    public class StudentQueriesTests
    {
        private IList<Student>_students;

        public StudentQueriesTests()
        {
            for ( var i = 0; i <= 10; i++ )
            {
                _students.Add(new Student(
                    new Name("Aluno", i.ToString()),
                    new Document("11111111111" + i.ToString(),EDocumentType.CPF),
                    new Email(i.ToString() + "Ragnar23@gmail.com")


            ));
            }
        }

    
        
        
        [TestMethod]
        public void ShouldReturNullWhenDocumentNotExist()
        {
            var exp = StudentQueries.GetStudentaInfo("12345678911");
            var student = _students.AsQueryable() .Where(exp).FirstOrDefault(); 
        }

        [TestMethod]
        public void ShouldReturStudentnWhenDocumentExist()
        {
            var exp = StudentQueries.GetStudentaInfo("12345678911");
            var student = _students.AsQueryable() .Where(exp).FirstOrDefault(); 
        }
    }
}