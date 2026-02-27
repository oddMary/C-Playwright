using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using Serilog;
using TestAutomationFrameworkWithPlayWright.Core.Config;
using TestAutomationFrameworkWithPlayWright.Core.Controls;

namespace TestAutomationFrameworkWithPlayWright.Pages
{
    public class BasePage : PageTest
    {
        protected readonly IPage _page;

        protected BasePage(IPage page)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));
        }

        private Link FlightBookingPageLink => new Link(_page.Locator("li a[href*='flight']"));

        public void OpenAutomationTestingPracticeHubPage()
        {
            Log.Information("Navigate To BaseUrl: {Url}", TestConfig.CurrentSetting.BaseUrl);

            try
            {
                _page.GotoAsync(TestConfig.CurrentSetting.BaseUrl);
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
            OpenAutomationTestingPracticeHubPage();

            try
            {
                await FlightBookingPageLink.ScrollToCenterAndClickAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "GoToFlightBookingPage: FAILED while clicking Flight Booking link");
                throw;
            }

            return new FlightBookingPage(_page);
        }
    }
};
