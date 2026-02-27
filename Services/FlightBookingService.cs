using Microsoft.Playwright;
using Serilog;
using System.Text.RegularExpressions;
using TestAutomationFrameworkWithPlayWright.Core.Controls;
using TestAutomationFrameworkWithPlayWright.Pages;

namespace TestAutomationFrameworkWithPlayWright.Services
{
    public class FlightBookingService
    {
        FlightBookingPage _flightBookingPage;
        IPage _page;

        public FlightBookingService(IPage page)
        {
            _page = page;
            _flightBookingPage = new FlightBookingPage(_page);
        }

        public async Task InitAsync()
        {
            Log.Debug("FlightBookingService.Init: navigating to FlightBookingPage");
            await _flightBookingPage.GoToFlightBookingPageAsync();
            Log.Debug("FlightBookingService.Init: initialized");
        }

        public async Task<FlightBookingPage> SearchOneWayAsync(string from, string to, DateTime date)
        {
            Log.Debug("SearchOneWay: from={from}, to={to}, date={date}", from, to, date);
            await _flightBookingPage.SetTripTypeOneWay();
            await _flightBookingPage.SetFromCityAsync(from);
            await _flightBookingPage.SetToCityAsync(to);
            await _flightBookingPage.SetDepartureDateAsync(date);

            var page = await _flightBookingPage.SearchFlights();
            Log.Debug("SearchOneWay: search submitted");
            return page;
        }

        public async Task<bool> HasFlightsAsync(FlightBookingPage flightPage)
        {
            var list = await flightPage.GetListOfAwailableFlights();
            var count = list.Count;
            var result = list.Any() == true;
            Log.Debug("HasFlights: count={count}, result={result}", count, result);
            return result;
        }

        public async Task<bool> NoFlightsMessageNotShownAsync(FlightBookingPage flightPage)
        {
            var list = await flightPage.GetListOfAwailableFlights();
            var count = list.Count;
            var result = list.Any() == true;
            Log.Debug("NoFlightsMessageNotShown: count={count}, result={result}", count, result);
            return result;
        }

        public async Task<FlightBookingPage> SearchRoundWayAsync(string from, string to, DateTime date, DateTime returnDate)
        {
            Log.Debug("SearchRoundWay: from={from}, to={to}, depart={depart}, return={return}", from, to, date, returnDate);
            await SearchOneWayAsync(from, to, date);
            await _flightBookingPage.SetTripTypeRoundWay();
            _flightBookingPage.SetReturnDate(returnDate);

            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public async Task<FlightBookingPage> SearchOneWayFlightsWithEmptyFieldsAsync()
        {
            Log.Debug("SearchOneWayFlightsWithEmptyFields: submitting empty search (one-way)");
            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public async Task<FlightBookingPage> SearchRoundWayFlightsWithEmptyFieldsAsync()
        {
            Log.Debug("SearchRoundWayFlightsWithEmptyFields: submitting empty search (round-way)");
            await _flightBookingPage.SetTripTypeRoundWay();
            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public async Task<bool> AllFlightsMatchRouteAsync(string city)
        {
            Log.Debug("AllFlightsMatchRoute: city={city}", city);

            var flightsInfo = await _flightBookingPage.GetListOfAwailableFlights();
            if (flightsInfo is null || flightsInfo.Count == 0)
            {
                Log.Debug("AllFlightsMatchRoute: no items -> false");
                return false;
            }

            var target = (city ?? string.Empty).Trim();

            var texts = await Task.WhenAll(
                flightsInfo.Select(async f =>
                {
                    if (f is null) return string.Empty;
                    var t = await f.GetText();
                    return t?.Trim() ?? string.Empty;
                })
            );

            var result = texts.All(t => t.Contains(target, StringComparison.OrdinalIgnoreCase));
            Log.Debug("AllFlightsMatchRoute: result={result}", result);
            return result;
        }

        public async Task<bool> DepartureFlightDateMatchAsync(DateTime date)
        {
            Log.Debug("DepartureFlightDateMatch: date={date}", date);
            var flightsDateInfo = await _flightBookingPage.GetDepartureFlightsDateTextInfo();
            var result = await AllFlightsMatchDateAsync(flightsDateInfo, date);
            var count = flightsDateInfo.Count;
            Log.Debug("DepartureFlightDateMatch: items={count}, result={result}", count, result);
            return result;
        }

        public async Task<bool> ReturnFlightDateMatchAsync(DateTime date)
        {
            Log.Debug("ReturnFlightDateMatch: date={date}", date);
            var flightsDateInfo = await _flightBookingPage.GetReturnFlightsDateTextInfo();
            var result = await AllFlightsMatchDateAsync(flightsDateInfo, date);
            Log.Debug("ReturnFlightDateMatch: items={count}, result={result}", flightsDateInfo.Count, result);
            return result;
        }

        public async Task<bool> AllFlightsMatchDateAsync(List<LabelControl> flightsDateInfo, DateTime date)
        {
            Log.Debug("AllFlightsMatchDate: target date={date}, items={count}", date, flightsDateInfo?.Count ?? 0);

            if (flightsDateInfo is null || flightsDateInfo.Count == 0)
            {
                Log.Debug("AllFlightsMatchDate: no items -> false");
                return false;
            }

            var d = date.Day;
            var m = date.Month;
            var y = date.Year;

            var pattern = $@"\b0?{m}/0?{d}/{y}\b";
            var regex = new Regex(pattern, RegexOptions.CultureInvariant | RegexOptions.Compiled);
            Log.Debug("AllFlightsMatchDate: regex pattern={pattern}", pattern);

            var texts = await Task.WhenAll(
                flightsDateInfo.Select(async f =>
                {
                    if (f == null) return string.Empty;
                    var t = await f.GetText();
                    return t?.Trim() ?? string.Empty;
                })
            );

            var result = texts.All(t => regex.IsMatch(t));

            if (!result)
            {
                foreach (var t in texts.Where(t => !regex.IsMatch(t)))
                {
                    Log.Debug("AllFlightsMatchDate: non-matching text='{text}'", t);
                }
            }

            Log.Debug("AllFlightsMatchDate: result={result}", result);
            return result;
        }

        public async Task<FlightBookingPage> SearchWithPassengersAsync(string from, string to, DateTime date, int adults)
        {
            Log.Debug("SearchWithPassengers: from={from}, to={to}, date={date}, adults={adults}", from, to, date, adults);
            await SearchOneWayAsync(from, to, date);
            _flightBookingPage.SetPassengers(adults.ToString());

            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public async Task<PaymentModal> SelectFirstFlightAsync(FlightBookingPage flights)
        {
            Log.Debug("SelectFirstFlight: clicking first available flight");
            var list = await flights.GetListOfAwailableFlights();
            await list.First().Click();
            Log.Debug("SelectFirstFlight: opening PaymentModal");
            return new PaymentModal(_page);
        }

        public async Task<bool> IsBookingSuccessfulMessagePresentedAsync(FlightBookingPage flightPage)
        {
            Log.Debug("IsBookingSuccessfulMessagePresented: checking success message (text non-empty)");
            var text = (await flightPage.GetBookingSuccessfulMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug("IsBookingSuccessfulMessagePresented: result={result}, text='{text}'", result, text);
            return result;
        }

        public async Task<bool> ShowsOriginRequiredAsync(FlightBookingPage flight)
        {
            Log.Debug("ShowsOriginRequired: checking origin required message (note: .Any() on string per original logic)");
            var text = (await flight.GetOriginRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug("ShowsOriginRequired: result={result}", result);
            return result;
        }

        public async Task<bool> ShowsDestinationRequiredAsync(FlightBookingPage flight)
        {
            Log.Debug("ShowsDestinationRequired: checking destination required message (note: .Any() on string per original logic)");
            var text = (await flight.GetDestinationRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug("ShowsDestinationRequired: result={result}", result);
            return result;
        }

        public async Task<bool> ShowsDepartureDateRequiredAsync(FlightBookingPage flight)
        {
            Log.Debug("ShowsDepartureDateRequired: checking departure date required message (note: .Any() on string per original logic)");
            var text = (await flight.GetDepartureDateRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug("ShowsDepartureDateRequired: result={result}", result);
            return result;
        }

        public async Task<bool> ShowsReturnDateRequiredAsync(FlightBookingPage flight)
        {
            Log.Debug("ShowsReturnDateRequired: checking return date required message (note: .Any() on string per original logic)");
            var text = (await flight.GetReturnDateRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug("ShowsReturnDateRequired: result={result}", result);
            return result;
        }

        public async Task<string?> GetOriginRequiredErrorMessageAsync(FlightBookingPage flightPage)
        {
            Log.Debug("GetOriginRequiredErrorMessage: fetching text");
            var text = await flightPage.GetOriginRequiredErrorMessage();
            Log.Debug("GetOriginRequiredErrorMessage: value=\"{text}\"", text);
            return text;
        }

        public async Task<string?> GetDestinationRequiredErrorMessageAsync(FlightBookingPage flightPage)
        {
            Log.Debug("GetDestinationRequiredErrorMessage: fetching text");
            var text = await flightPage.GetDestinationRequiredErrorMessage();
            Log.Debug("GetDestinationRequiredErrorMessage: value=\"{text}\"", text);
            return text;
        }

        public async Task<string?> GetDepartureRequiredErrorMessageAsync(FlightBookingPage flightPage)
        {
            Log.Debug("GetDepartureRequiredErrorMessage: fetching text");
            var text = await flightPage.GetDepartureDateRequiredErrorMessage();
            Log.Debug("GetDepartureRequiredErrorMessage: value=\"{text}\"", text);
            return text;
        }

        public async Task<string?> GetReturnRequiredErrorMessageAsync(FlightBookingPage flightPage)
        {
            Log.Debug("GetReturnRequiredErrorMessage: fetching text");
            var text = await flightPage.GetReturnDateRequiredErrorMessage();
            Log.Debug("GetReturnRequiredErrorMessage: value=\"{text}\"", text);
            return text;
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutOriginCityAsync(string to, DateTime date)
        {
            Log.Debug("SearchOneWayWithoutOriginCity: to={to}, date={date}", to, date);
            await _flightBookingPage.GoToFlightBookingPageAsync();
            await _flightBookingPage.SetTripTypeOneWay();
            await _flightBookingPage.SetToCityAsync(to);
            await _flightBookingPage.SetDepartureDateAsync(date);

            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutDestinationCityAsync(string from, DateTime date)
        {
            Log.Debug("SearchOneWayWithoutDestinationCity: from={from}, date={date}", from, date);
            await _flightBookingPage.GoToFlightBookingPageAsync();
            await _flightBookingPage.SetTripTypeOneWay();
            await _flightBookingPage.SetFromCityAsync(from);
            await _flightBookingPage.SetDepartureDateAsync(date);

            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutDepartureDateAsync(string from, string to)
        {
            Log.Debug("SearchOneWayWithoutDepartureDate: from={from}, to={to}", from, to);
            await _flightBookingPage.GoToFlightBookingPageAsync();
            await _flightBookingPage.SetTripTypeOneWay();
            await _flightBookingPage.SetFromCityAsync(from);
            await _flightBookingPage.SetToCityAsync(to);

            var page = await _flightBookingPage.SearchFlights();
            return page;
        }

        public async Task<FlightBookingPage> SearchOneWayWithoutReturnDateAsync(string from, string to, DateTime date)
        {
            Log.Debug("SearchOneWayWithoutReturnDate: from={from}, to={to}, depart={date}", from, to, date);
            await _flightBookingPage.GoToFlightBookingPageAsync();
            await _flightBookingPage.SetFromCityAsync(from);
            await _flightBookingPage.SetToCityAsync(to);
            await _flightBookingPage.SetDepartureDateAsync(date);

            var page = await _flightBookingPage.SearchFlights();
            return page;
        }
    }
};