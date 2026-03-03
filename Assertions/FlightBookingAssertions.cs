using Serilog;
using Shouldly;
using System.Text.RegularExpressions;
using TestAutomationFrameworkWithPlayWright.Core.Constants;
using TestAutomationFrameworkWithPlayWright.Core.Controls;
using TestAutomationFrameworkWithPlayWright.Pages;

namespace TestAutomationFrameworkWithPlayWright.Assertions
{
    public class FlightBookingAssertions
    {
        public FlightBookingAssertions() { }

        public async Task ShouldHaveFlightsAsync(FlightBookingPage flightPage, string message)
        {
            var list = await flightPage.GetListOfAvailableFlights();
            var count = list.Count;
            var result = list.Any();
            Log.Debug($"HasFlights: count={count}, result={result}");
            result.ShouldBeTrue(message);
        }

        public async Task ShouldMatchRouteAsync(FlightBookingPage flightPage, string route, string message)
        {
            Log.Debug($"FlightRouteMatch: route={route}");
            var items = await flightPage.GetListOfAvailableFlights();
            items.ShouldNotBeNull(TestConstants.NO_FLIGHT_LIST_FOUND);
            items.Count.ShouldBeGreaterThan(0, TestConstants.NO_AWAILABLE_FLIGHTS);

            var texts = await Task.WhenAll(items.Select(async f => (await f.GetText())?.Trim() ?? string.Empty));

            texts.All(t => t.Contains(route, StringComparison.OrdinalIgnoreCase))
                 .ShouldBeTrue(message);
        }
           
        public async Task ShouldMatchDepartureFlightDateAsync(FlightBookingPage flight, DateTime date, string message)
        {
            Log.Debug($"DepartureFlightDateMatch: date={date}");
            var flightsDateInfo = await flight.GetDepartureFlightsDateTextInfo();
            var result = await AllFlightsMatchDateAsync(flightsDateInfo, date);
            Log.Debug($"FlightDateMatch: items={flightsDateInfo.Count}, result={result}");
            result.ShouldBeTrue(message);
        }

        public async Task ShouldMatchReturnFlightDateAsync(FlightBookingPage flight, DateTime date, string message)
        {
            Log.Debug($"ReturnFlightDateMatch: date={date}");
            var flightsDateInfo = await flight.GetReturnFlightsDateTextInfo();
            var result = await AllFlightsMatchDateAsync(flightsDateInfo, date);
            Log.Debug($"ReturnFlightDateMatch: items={flightsDateInfo.Count}, result={result}");
            result.ShouldBeTrue(message);
        }

        public async Task ShouldShownBookingSuccessfulMessageAsync(FlightBookingPage flightPage, string message)
        {
            var text = (await flightPage.GetBookingSuccessfulMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug($"IsBookingSuccessfulMessagePresented: result={result}, text='{text}'");
            result.ShouldBeTrue(message);
        }

        public async Task ShouldShownOriginRequiredAsync(FlightBookingPage flight, string message)
        {
            var text = (await flight.GetOriginRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug($"ShowsOriginRequired: result= {result}");
            result.ShouldBeTrue(message);
        }

        public async Task ShouldShownDestinationRequiredAsync(FlightBookingPage flight, string message)
        {
            var text = (await flight.GetDestinationRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug($"ShowsDestinationRequired: result= {result}");
            result.ShouldBeTrue(message);
        }

        public async Task ShouldShownDepartureDateRequiredAsync(FlightBookingPage flight, string message)
        {
            var text = (await flight.GetDepartureDateRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug($"ShowsDepartureDateRequired: result= {result}");
            result.ShouldBeTrue(message);
        }

        public async Task ShouldShownReturnDateRequiredAsync(FlightBookingPage flight, string message)
        {
            var text = (await flight.GetReturnDateRequiredErrorMessage())?.Trim();
            var result = !string.IsNullOrEmpty(text);

            Log.Debug($"ShowsReturnDateRequired: result= {result}");
            result.ShouldBeTrue(message);
        }

        public async Task OriginRequiredMessageShouldBeAsync(FlightBookingPage flightPage, string message)
        {
            var text = await flightPage.GetOriginRequiredErrorMessage();
            Log.Debug($"GetOriginRequiredErrorMessage: value= {text}");
            text.ShouldBe(message);
        }

        public async Task DestinationRequiredMessageShouldBeAsync(FlightBookingPage flightPage, string message)
        {
            var text = await flightPage.GetDestinationRequiredErrorMessage();
            Log.Debug($"GetDestinatioRequiredErrorMessage: value= {text}");
            text.ShouldBe(message);
        }

        public async Task DepartureDateRequiredMessageShouldBeAsync(FlightBookingPage flightPage, string message)
        {
            var text = await flightPage.GetDepartureDateRequiredErrorMessage();
            Log.Debug($"GetDepartureDateRequiredErrorMessage: value= {text}");
            text.ShouldBe(message);
        }

        public async Task ReturnDateRequiredMessageShouldBeAsync(FlightBookingPage flightPage, string message)
        {
            var text = await flightPage.GetReturnDateRequiredErrorMessage();
            Log.Debug($"GetReturnDateRequiredErrorMessage: value= {text}");
            text.ShouldBe(message);
        }

        public async Task<bool> AllFlightsMatchDateAsync(List<LabelControl> flightsDateInfo, DateTime date)
        {
            Log.Debug($"AllFlightsMatchDate: target date={date}, items={flightsDateInfo?.Count}");

            if (flightsDateInfo is null || flightsDateInfo.Count == 0)
            {
                Log.Debug($"AllFlightsMatchDate: no items -> false");
                return false;
            }

            var d = date.Day;
            var m = date.Month;
            var y = date.Year;

            var pattern = $@"\b0?{m}/0?{d}/{y}\b";
            var regex = new Regex(pattern, RegexOptions.CultureInvariant | RegexOptions.Compiled);
            Log.Debug($"AllFlightsMatchDate: regex pattern={pattern}");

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
                    Log.Debug($"AllFlightsMatchDate: non-matching text='{t}'");
                }
            }

            Log.Debug($"AllFlightsMatchDate: result={result}");
            return result;
        }
    }
}
