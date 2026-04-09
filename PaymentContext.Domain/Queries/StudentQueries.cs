using System.Linq.Expressions;
using System.Reflection.Metadata;
using PaymentContext.Domain.Entities;

namespace PaymentContext.Domain
{
    public static class StudentQueries
    {
        public static Expression<Func<Student, bool>> GetStudentaInfo(string document)
        {
            return x => x.Document.Number ==document ;
        }
    }
}