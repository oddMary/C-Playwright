using Microsoft.Playwright;
using Serilog;
using TestAutomationFrameworkWithPlayWright.Core.Controls;

namespace TestAutomationFrameworkWithPlayWright.Pages
{
    public class FlightBookingPage : BasePage
    {
        public FlightBookingPage(IPage page) : base(page) { }

        private Checkbox OneWayCheckbox => new Checkbox(_page.Locator("#oneWay"));
        private Select FromSelect => new Select(_page.Locator("#from"));
        private Select ToSelect => new Select(_page.Locator("#to"));
        private TextInput DepartureDateInput => new TextInput(_page.Locator("#departureDate"));
        private TextInput ReturnDateInput => new TextInput(_page.Locator("#returnDate"));
        private Button SearchFlightsButton => new Button(_page.Locator("//button[contains(text(), 'Search Flights')]"));
        private TextInput PassengersInput => new TextInput(_page.Locator("#passengers"));
        private LabelControl ResultCards => new LabelControl(_page.Locator(".list-group button"));
        private LabelControl FlightDepartureDateInfoText => new LabelControl(_page.Locator("//h6[contains(normalize-space(.), 'Departure')]/following-sibling::small[1]"));
        private LabelControl FlightReturnDateInfoText => new LabelControl(_page.Locator("//h6[contains(normalize-space(.), 'Return')]/following-sibling::small[1]"));
        private LabelControl BookingSuccessfulMessage => new LabelControl(_page.Locator("h4.text-success"));
        private LabelControl FromRequiredErrorMessage => new LabelControl(_page.Locator("//select[@id='from']/following-sibling::small"));
        private LabelControl ToRequiredErrorMessage => new LabelControl(_page.Locator("//select[@id='to']/following-sibling::small"));
        private LabelControl DepartureDateRequiredErrorMessage => new LabelControl(_page.Locator("//input[@id='departureDate']/following-sibling::small"));
        private LabelControl ReturnDateRequiredErrorMessage => new LabelControl(_page.Locator("//input[@id='returnDate']/following-sibling::small"));

        public async Task<FlightBookingPage> SetTripTypeOneWay()
        {
            Log.Debug("Setting trip type: One Way");
            await OneWayCheckbox.ScrollToCenterAndClickAsync();
            return this;
        }

        public async Task SetTripTypeRoundWay()
        {
            Log.Debug("Setting trip type: Round Trip");
            if (await OneWayCheckbox.IsSelected())
            {
                Log.Debug("OneWay radio was selected – switching to Round Trip");
                await OneWayCheckbox.Click();
            }
        }

        public async Task<FlightBookingPage> SetFromCityAsync(string city)
        {
            Log.Debug("Selecting origin city: {city}", city);
            await FromSelect.SelectOption(city);
            return this;
        }

        public async Task<FlightBookingPage> SetToCityAsync(string destination)
        {
            Log.Debug("Selecting destination city: {destination}", destination);
            await ToSelect.SelectOption(destination);
            return this;
        }

        public async Task<FlightBookingPage> SetDepartureDateAsync(DateTime date)
        {
            Log.Debug("Setting departure date: {date}", date);
            await DepartureDateInput.SetFormattedDate(date);
            return this;
        }

        public async Task<FlightBookingPage> SetReturnDate(DateTime date)
        {
            Log.Debug("Setting return date: {date}", date);
            await ReturnDateInput.SetFormattedDate(date);
            return this;
        }

        public async Task <FlightBookingPage> SearchFlights()
        {
            Log.Debug("Clicking Search Flights button");
            await SearchFlightsButton.ScrollToCenterAndClickAsync();

            return this;
        }
        
        public async Task<FlightBookingPage> SetPassengers(string passengers)
        {
            Log.Debug("Setting number of passengers: {passengers}", passengers);
            await PassengersInput.SetText(passengers);
            return this;
        }
      
        public async Task<List<LabelControl>> GetListOfAvailableFlights() => 
            await ResultCards.GetListAsync();

        public async Task<List<LabelControl>> GetDepartureFlightsDateTextInfo() =>
            await FlightDepartureDateInfoText.GetListAsync();

        public async Task<List<LabelControl>> GetReturnFlightsDateTextInfo() =>
            await FlightReturnDateInfoText.GetListAsync();

        public async Task<string?> GetBookingSuccessfulMessage() =>
            await BookingSuccessfulMessage.GetText();

        public async Task<string?> GetOriginRequiredErrorMessage() =>
            await FromRequiredErrorMessage.GetText();

        public async Task<string?> GetDestinationRequiredErrorMessage() =>
            await ToRequiredErrorMessage.GetText();

        public async Task<string?> GetDepartureDateRequiredErrorMessage() =>
            await DepartureDateRequiredErrorMessage.GetText();

        public async Task<string?> GetReturnDateRequiredErrorMessage() =>
            await ReturnDateRequiredErrorMessage.GetText();

        public async Task SelectFirstFlightAsync()
        {
            var list = await GetListOfAvailableFlights();
            if (list is null || list.Count == 0)
            {
                throw new InvalidOperationException("No flights available to select the first flight.");
            }

            await list.First().Click();
        }
    }
};
