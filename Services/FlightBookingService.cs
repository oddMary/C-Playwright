using Microsoft.Playwright;
using Serilog;
using TestAutomationFrameworkWithPlayWright.Pages;

namespace TestAutomationFrameworkWithPlayWright.Services
{
    public enum TripType { OneWay, RoundTrip }

    public class FlightBookingService
    {
        private readonly FlightBookingPage _flightBookingPage;
        private readonly IPage _page;

        public FlightBookingService(IPage page)
        {
            _page = page;
            _flightBookingPage = new FlightBookingPage(_page);
        }

        public async Task InitAsync()
        {
            Log.Debug("FlightBookingService.Init: navigating to FlightBookingPage");
            await _flightBookingPage.GoToFlightBookingPageAsync();
        }

        public async Task<FlightBookingPage> SearchAsync(
            string? from = null,
            string? to = null,
            DateTime? departureDate = null,
            DateTime? returnDate = null,
            int? adults = null,
            TripType? tripType = null)
        {
            Log.Debug($"Search: from={from}, to={to}, depart={departureDate}, return={returnDate}, adults={adults}, tripType={tripType}");

            var finalTripType = tripType ?? (returnDate.HasValue ? TripType.RoundTrip : TripType.OneWay);

            await (finalTripType == TripType.RoundTrip
                ? _flightBookingPage.SetTripTypeRoundWay()
                : _flightBookingPage.SetTripTypeOneWay());

            await (string.IsNullOrWhiteSpace(from)
                ? Task.CompletedTask
                : _flightBookingPage.SetFromCityAsync(from));

            await (string.IsNullOrWhiteSpace(to)
                ? Task.CompletedTask
                : _flightBookingPage.SetToCityAsync(to));

            await (departureDate.HasValue
                ? _flightBookingPage.SetDepartureDateAsync(departureDate.Value)
                : Task.CompletedTask);

            await (returnDate.HasValue
                ? _flightBookingPage.SetReturnDate(returnDate.Value)
                : Task.CompletedTask);

            _ = adults.HasValue ? _flightBookingPage.SetPassengers(adults.Value.ToString()) : null;

            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public Task<FlightBookingPage> SearchOneWayAsync(string from, string to, DateTime departureDate)
        {
            Log.Debug($"SearchOneWay: from={from}, to={to}, date={departureDate}");
            return SearchAsync(from, to, departureDate, tripType: TripType.OneWay);
        }

        public Task<FlightBookingPage> SearchRoundWayAsync(string from, string to, DateTime departureDate, DateTime returnDate)
        {
            Log.Debug($"SearchRoundWay: from={from}, to={to}, depart={departureDate}, return={returnDate}");
            return SearchAsync(from, to, departureDate, returnDate, tripType: TripType.RoundTrip);
        }

        public Task<FlightBookingPage> SearchOneWayFlightsWithEmptyFieldsAsync()
        {
            Log.Debug("SearchOneWayFlightsWithEmptyFields: submitting empty search");
            return SearchAsync(tripType: TripType.OneWay);
        }

        public async Task<FlightBookingPage> SearchRoundWayFlightsWithEmptyFieldsAsync()
        {
            Log.Debug("SearchRoundWayFlightsWithEmptyFields: submitting empty search");
            return await SearchAsync(tripType: TripType.RoundTrip);
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutOriginAsync(string to, DateTime date)
        {
            Log.Debug("Search OneWay without origin");
            return await SearchAsync(to: to, departureDate: date, tripType: TripType.OneWay);
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutDestinationAsync(string from, DateTime date)
        {
            Log.Debug("Search OneWay without destination");
            return await SearchAsync(from: from, departureDate: date, tripType: TripType.OneWay);
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutDepartureDateAsync(string from, string to)
        {
            Log.Debug("Search OneWay without departure date");
            return await SearchAsync(from: from, to: to, tripType: TripType.OneWay);
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutReturnDateAsync(string from, string to, DateTime date)
        {
            Log.Debug("Search OneWay without return date");
            return await SearchAsync(from: from, departureDate: date, tripType: TripType.RoundTrip);
        }

        public Task<FlightBookingPage> SearchWithPassengersAsync(string from, string to, DateTime date, int adults)
        {
            Log.Debug($"SearchWithPassengers: from={from}, to={to}, depart={date}, adults={adults}");
            return SearchAsync(from: from, to: to, departureDate: date, adults: adults, tripType: TripType.OneWay);
        }

        public async Task<PaymentModal> OpenPaymentForFirstFlightAsync(FlightBookingPage flightPage)
        {
            try
            {
                await flightPage.SelectFirstFlightAsync();
                Log.Debug("SelectFirstFlightAndOpenPayment: PaymentModal will be returned");
                return new PaymentModal(_page);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "SelectFirstFlightAndOpenPayment: failed to select first flight");
                throw;
            }
        }
    }
}