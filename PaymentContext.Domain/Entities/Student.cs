using System.Linq;
using Flunt.Validations;
using PaymentContext.Domain.ValueObjects;
using PaymentContext.Shared.Entities;

namespace PaymentContext.Domain.Entities
{
    public class Student : Entity
    {
         protected Student() { }
        private IList<Subscription> _subscriptions; 
        public Student(Name name, Document document, Email email )
        {
            Name = name;
            Document = document;
            Email = email;
            _subscriptions = new List<Subscription>();

        }

        public Name Name { get; private set; } 
        public Document  Document { get; private set; } 
        public Email Email  { get; private set; } 
        public Address Address { get; private set; }
        public IReadOnlyCollection<Subscription> Subscriptions { get{return _subscriptions.ToArray();} } 

        public void AddSubscription(Subscription subscription)
        {
            
            var hasSubscriptionAcvtive = false;
            foreach (var sub in _subscriptions)
            {
                if (sub.Active)
                    hasSubscriptionAcvtive = true;
            }

            AddNotifications(new Contract()
            
                .Requires()
                .IsFalse(hasSubscriptionAcvtive, "Student.Subscriptions" ," Você já tem uma assinatura ativa" )
                .AreEquals(0, subscription.payments.Count, "Student.Subscription.Payments", "Está Assinatura não possui pagamentos")
                

            );
                
            

         //   if (hasSubscriptionAcvtive)
           //     AddNotification("Student.Subscription" , "Você já tem uma assinatura");
        }
    }

}
