using Microsoft.Playwright;
using Serilog;
using TestAutomationFrameworkWithPlayWright.Core.Config;
using TestAutomationFrameworkWithPlayWright.Core.Constants;
using TestAutomationFrameworkWithPlayWright.Core.Controls;

namespace TestAutomationFrameworkWithPlayWright.Pages
{
    public class BasePage
    {
        protected readonly IPage _page;

        protected string ExpectedUrlPart { get; }

        protected BasePage(IPage page)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));
        }

        private Link FlightBookingPageLink => new Link(_page.Locator("li a[href*='flight']"));

        public async Task EnsureOnPageAsync()
        {
            // Ждём URL с маской: ** — это «что угодно до/после»
            await _page.WaitForURLAsync("**/flight*",
                new PageWaitForURLOptions { });
        }

        public async Task OpenAutomationTestingPracticeHubPage()
        {
            Log.Information("Navigate To BaseUrl: {Url}", TestConfig.CurrentSetting.BaseUrl);

            try
            {
                await _page.GotoAsync(TestConfig.CurrentSetting.BaseUrl);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Navigation FAILED for {Url}", TestConfig.CurrentSetting.BaseUrl);
                throw;
            }
        }

        public async Task<FlightBookingPage> GoToFlightBookingPageAsync()
        {
            Log.Information("GoToFlightBookingPage: opening hub page...");
            await OpenAutomationTestingPracticeHubPage();

            try
            {
                await FlightBookingPageLink.ScrollToCenterAndClickAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GoToFlightBookingPage: FAILED while clicking Flight Booking link");
                throw;
            }

            await _page.WaitForURLAsync(TestConstants.FLIGHT_BOOKING_URL_PART, new PageWaitForURLOptions { Timeout = 10000 });
            return new FlightBookingPage(_page);
        }
    }
};
