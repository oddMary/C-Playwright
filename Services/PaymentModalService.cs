using TestAutomationFrameworkWithPlayWright.Pages;

namespace TestAutomationFrameworkWithPlayWright.Services
{
    public class PaymentModalService
    {
        public PaymentModalService() {}

        public async Task<bool> IsPaymentModalPresentedAsync(PaymentModal paymentModal)
        {
            return await paymentModal.PaymentModalWindowAppearedAsync();
        }

        public async Task<FlightBookingPage> CompleteBookingWithValidDataAsync(PaymentModal payment, string cardNumber, string expiryMmYy, string cvv)
        {
            await payment.EnterCardAsync(cardNumber, expiryMmYy, cvv);
            return await payment.SubmitPaymentAsync();
        }
    }
};
