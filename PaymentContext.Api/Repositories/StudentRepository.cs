using PaymentContext.Api.Data;
using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Repositories;

namespace PaymentContext.Api.Repositories
{
    public class StudentRepository : IStudentRepostory
    {
        private readonly DataContext _context;

        public StudentRepository(DataContext context)
        {
            _context = context;
        }

        public bool DocumentExists(string document)
        {
            return _context.Students
                .Any(s => s.Document.Number == document);
        }

        public bool EmailExists(string email)
        {
            return _context.Students
                .Any(s => s.Email.Address == email);
        }

        public void CreateSubscription(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }
    }
}