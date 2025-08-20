using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Depedency_Injection_Assignments
{
    public interface IPaymentProcessor
    {
        void ProcessPayment(decimal amount);

    }

    public class StripePaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing Stripe payment of {amount:C}");
        }
    }

    public class PayPalPaymentProcessor : IPaymentProcessor
    {
        public void ProcessPayment(decimal amount)
        {
            Console.WriteLine($"Processing PayPal payment of {amount:C}");
        }
    }

    public class CheckoutService
    {
        private readonly IPaymentProcessor _paymentProcessor;
        public CheckoutService(IPaymentProcessor paymentProcessor)
        {
            _paymentProcessor = paymentProcessor;
        }
        public void CompleteCheckout(decimal amount)
        {
            _paymentProcessor.ProcessPayment(amount);
            Console.WriteLine("Checkout completed successfully.");
        }
    }


}
