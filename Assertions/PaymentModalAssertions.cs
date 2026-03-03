using Shouldly;
using TestAutomationFrameworkWithPlayWright.Pages;

namespace TestAutomationFrameworkWithPlayWright.Assertions
{
    public class PaymentModalAssertions
    {
        public async Task ShouldShowPaymentModalAsync(PaymentModal paymentModal, string message)
        {
            var result = await paymentModal.PaymentModalWindowAppearedAsync();
            result.ShouldBeTrue(message);
        }
    }
}
