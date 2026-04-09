using System;

using PaymentContext.Domain.ValueObjects;

namespace PaymentContext.Domain.Entities
{

    public class CreditCardPayment : Payment
    {

        protected CreditCardPayment(){}

        public CreditCardPayment(
            string cardHolderName,
            string cardNumber,
            string lastTransactionNumber , 
            string transactionCode, 
            DateTime paidDate, 
            DateTime expiretDate, 
            decimal total, 
            decimal totalPaid, 
            string payer, 
            Document document, 
            Address address, 
            Email email) : base(
                paidDate , 
                expiretDate,
                total,
                totalPaid,
                payer, 
                document, 
                address, 
                email)
        {
            CardHolderName = cardHolderName;
            CardNumber = cardNumber;
            LastTransactionNumber = lastTransactionNumber;
        }

        public string CardHolderName { get;private set; } 

        public string CardNumber  { get;private set;}

        public string  LastTransactionNumber { get;private set; }

    }

}