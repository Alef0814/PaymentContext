using PaymentContext.Domain.Entities;
using PaymentContext.Domain.Repositories;

namespace PaymentContextTests.Mocks
{
    public class FakeStudentRepository : IStudentRepostory
    {
        public void CreateSubscription(Student student)
        {
            
        }

        public bool DocumentExists(string document)
        {
            if (document == "99999999999")
                return true;

            return false;    
        }

        public bool EmailExists(string email)
        {
            if (email == "Ragnar23@gmail")
                return true;

                return false;
        }
    }
}



    