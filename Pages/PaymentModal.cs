using Microsoft.Playwright;
using Serilog;
using TestAutomationFrameworkWithPlayWright.Core.Controls;

namespace TestAutomationFrameworkWithPlayWright.Pages
{
    public class PaymentModal : BasePage
    {
        public PaymentModal(IPage page) : base(page) { }
        private TextInput CardNumber => new TextInput(_page.Locator("#cardNumber"));
        private TextInput ExpiryDate => new TextInput(_page.Locator("#expiryDate"));
        private TextInput CVV => new TextInput(_page.Locator("#cvv"));
        private Button SubmitPaymentButton => new Button(_page.Locator("div.modal-body button"));

        private ILocator PaymentModalWindow => _page.Locator(".modal-header");

        public async Task<bool> PaymentModalWindowAppearedAsync()
        {
            try
            {
                var visible = await PaymentModalWindow.IsVisibleAsync(new LocatorIsVisibleOptions());
                Log.Debug("Payment Modal visibility = {isVisible}", visible);
                return visible;
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "Payment Modal visibility check failed");
                return false;
            }
        }

        public async Task<PaymentModal> EnterCardAsync(string cardNumber, string expiryMmYy, string cvv)
        {

            Log.Debug("Entering payment data: cardNumber=****{last4}, expiry={expiry}, cvv=***",
                            cardNumber?.Substring(Math.Max(0, cardNumber.Length - 4)),
                            expiryMmYy,
                            "***");

            await CardNumber.SetText(cardNumber);
            await ExpiryDate.SetText(expiryMmYy);
            await CVV.SetText(cvv);
            Log.Debug("Payment data entered");
            return this;
        }

        public async Task<FlightBookingPage> SubmitPaymentAsync()
        {
            await SubmitPaymentButton.ScrollToCenterAndClickAsync();

            Log.Debug("Payment submitted — navigating back to FlightBookingPage");
            return new FlightBookingPage(_page);
        }
    }
};
