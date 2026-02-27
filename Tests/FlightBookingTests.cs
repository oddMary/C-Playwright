using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
using Shouldly;
using TestAutomationFrameworkWithPlayWright.Core.Constants;

namespace TestAutomationFrameworkWithPlayWright.Tests
{
    [AllureNUnit]
    [AllureSuite("Flights")]
    [AllureFeature("Booking")]
    [TestFixture]
    [Category("UI")]
    public class FlightBookingTests : BaseTest
    {
        [Test]
        [AllureStory("Search One-Way")]
        [AllureSeverity(Allure.Net.Commons.SeverityLevel.critical)]
        public async Task N01_Search_OneWay_MinimalRequiredData_DisplaysAvailableFlights()
        {
            var results = await _flightService.SearchOneWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate);

            (await _flightService.AllFlightsMatchRouteAsync(TestConstants.DEFAULT_FROM)).ShouldBeTrue();
            (await _flightService.NoFlightsMessageNotShownAsync(results)).ShouldBeTrue(TestConstants.UNEXPECTED_NO_FLIGHTS_FOUND);
            (await _flightService.AllFlightsMatchRouteAsync(TestConstants.DEFAULT_FROM)).ShouldBeTrue();
            (await _flightService.AllFlightsMatchRouteAsync(TestConstants.DEFAULT_TO)).ShouldBeTrue(TestConstants.FROM_CITY_NOT_MATCH);
            (await _flightService.DepartureFlightDateMatchAsync(_departureDate)).ShouldBeTrue(TestConstants.TO_CITY_NOT_MATCH);
        }

        [Test]
        public async Task N02_Search_RoundTrip_WithValidDates_DisplaysMatchingFlights()
        {
            var results = await _flightService.SearchRoundWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate, _returnDate);

            (await _flightService.HasFlightsAsync(results)).ShouldBeTrue(TestConstants.NO_AWAILABLE_FLIGHTS);
            (await _flightService.NoFlightsMessageNotShownAsync(results)).ShouldBeTrue(TestConstants.UNEXPECTED_NO_FLIGHTS_FOUND);
            (await _flightService.AllFlightsMatchRouteAsync(TestConstants.DEFAULT_FROM)).ShouldBeTrue(TestConstants.FROM_CITY_NOT_MATCH);
            (await _flightService.AllFlightsMatchRouteAsync(TestConstants.DEFAULT_TO)).ShouldBeTrue(TestConstants.TO_CITY_NOT_MATCH);
            (await _flightService.DepartureFlightDateMatchAsync(_departureDate)).ShouldBeTrue(TestConstants.DEPARTURE_DATE_NOT_MATCH);
            (await _flightService.ReturnFlightDateMatchAsync(_returnDate)).ShouldBeTrue(TestConstants.RETURN_DATE_NOT_MATCH);
        }

        [Test]
        public async Task N03_Search_SinglePassenger_DefaultAdult_DisplaysFlights()
        {
            var adults = 1;

            var results = await _flightService.SearchWithPassengersAsync(
                TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate, adults);
            var message = string.Format(TestConstants.EXPECTED_FLIGHTS, adults);

            (await _flightService.HasFlightsAsync(results)).ShouldBeTrue(message);
        }


        [Test]
        public async Task N04_Search_MultiplePassengers_DisplaysFlightsWithSufficientSeats()
        {
            var adults = 3;

            var results = await _flightService.SearchWithPassengersAsync(
                TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate, adults);
            var message = string.Format(TestConstants.EXPECTED_FLIGHTS, adults);

            (await _flightService.HasFlightsAsync(results)).ShouldBeTrue(message);
        }

        [Test]
        public async Task N05_SelectFlight_FromSearchResults_ShowsPaymentModal()
        {
            var results = await _flightService.SearchOneWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate);
            var paymentModal = await _flightService.SelectFirstFlightAsync(results);

            (await _paymentService.IsPaymentModalPresentedAsync(paymentModal)).ShouldBeTrue(TestConstants.PAYMENT_MODAL_NOT_OPENED);

        }

        [Test]
        public async Task N06_Booking_WithValidPassengerAndPaymentData_Succeeds()
        {
            var results = await _flightService.SearchOneWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate);
            var paymentModal = await _flightService.SelectFirstFlightAsync(results);
            var completed = await _paymentService
                .CompleteBookingWithValidDataAsync(paymentModal, "4242424242424242", "12/30", "123");

            var isMessagePresented = await _flightService.IsBookingSuccessfulMessagePresentedAsync(completed);
            isMessagePresented.ShouldBeTrue(TestConstants.BOOKING_CONFIRMATION_ID_NOT_FOUND);
        }

        // ---------- Negative ----------

        [Test]
        public async Task N07_Search_EmptyOrigin_ShowsRequiredFieldError()
        {
            var results = await _flightService.SearchOneWayWithoutOriginCityAsync(TestConstants.DEFAULT_TO, _departureDate);

            (await _flightService.ShowsOriginRequiredAsync(results)).ShouldBeTrue(TestConstants.ORIGIN_REQUIRED_ERROR);
            (await _flightService.GetOriginRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SELECT_DEPARTURE_CITY);
        }

        [Test]
        public async Task N08_Search_EmptyDestination_ShowsRequiredFieldError()
        {
            var results = await _flightService.SearchOneWayWithoutDestinationCityAsync(TestConstants.DEFAULT_FROM, _departureDate);

            (await _flightService.ShowsDestinationRequiredAsync(results)).ShouldBeTrue(TestConstants.DESTINATION_REQUIRED_ERROR);
            (await _flightService.GetDestinationRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SELECT_DESTINATION_CITY);
        }

        [Test]
        public async Task N09_Search_EmptyDepartureDate_ShowsRequiredFieldError()
        {
            var results = await _flightService.SearchOneWayWithoutDepartureDateAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO);

            (await _flightService.ShowsDepartureDateRequiredAsync(results)).ShouldBeTrue(TestConstants.DATE_REQUIRED_ERROR);
            (await _flightService.GetDepartureRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.DEPARTURE_DATE_IN_THE_PAST);
        }

        [Test]
        public async Task N10_Search_DepartureDateInPast_BlockedWithError()
        {
            var results = await _flightService.SearchOneWayWithoutReturnDateAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate);

            (await _flightService.ShowsReturnDateRequiredAsync(results)).ShouldBeTrue(TestConstants.PAST_DATE_OR_ERROR);
            (await _flightService.GetReturnRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.RETURN_DATE_AFTER_DEPARTURE);
        }

        [Test]
        public async Task N11_Search_SameOriginAndDestination_OneWay_ShowsReturnDestinationConflict()
        {
            var results = await _flightService.SearchOneWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_FROM, _departureDate);

            (await _flightService.ShowsDestinationRequiredAsync(results)).ShouldBeTrue(TestConstants.DESTINATION_REQUIRED_ERROR);
            (await _flightService.GetDestinationRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SAME_DERARTURE_AND_DESTINATION);
        }

        [Test]
        public async Task N12_Search_SameOriginAndDestination_RoundWay_ShowsReturnDestinationConflict()
        {
            var results = await _flightService.SearchRoundWayAsync(TestConstants.DEFAULT_TO, TestConstants.DEFAULT_TO, _departureDate, _returnDate);

            (await _flightService.ShowsDestinationRequiredAsync(results)).ShouldBeTrue(TestConstants.DESTINATION_REQUIRED_ERROR);
            (await _flightService.GetDestinationRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SAME_DERARTURE_AND_DESTINATION);
        }

        [Test]
        public async Task N13_Search_OneWay_EmptyFieldsShowsConflicts()
        {
            var results = await _flightService.SearchOneWayFlightsWithEmptyFieldsAsync();

            (await _flightService.ShowsOriginRequiredAsync(results)).ShouldBeTrue(TestConstants.ORIGIN_REQUIRED_ERROR);
            (await _flightService.GetOriginRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SELECT_DEPARTURE_CITY);
            (await _flightService.ShowsDestinationRequiredAsync(results)).ShouldBeTrue(TestConstants.DESTINATION_REQUIRED_ERROR);
            (await _flightService.GetDestinationRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SELECT_DESTINATION_CITY);
            (await _flightService.ShowsDepartureDateRequiredAsync(results)).ShouldBeTrue(TestConstants.DATE_REQUIRED_ERROR);
            (await _flightService.GetDepartureRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.DEPARTURE_DATE_IN_THE_PAST);
        }

        [Test]
        public async Task N14_Search_RoundWay_EmptyFieldsShowsConflicts()
        {
            var results = await _flightService.SearchRoundWayFlightsWithEmptyFieldsAsync();

            (await _flightService.ShowsOriginRequiredAsync(results)).ShouldBeTrue(TestConstants.ORIGIN_REQUIRED_ERROR);
            (await _flightService.GetOriginRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SELECT_DEPARTURE_CITY);
            (await _flightService.ShowsDestinationRequiredAsync(results)).ShouldBeTrue(TestConstants.DESTINATION_REQUIRED_ERROR);
            (await _flightService.GetDestinationRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.SELECT_DESTINATION_CITY);
            (await _flightService.ShowsDepartureDateRequiredAsync(results)).ShouldBeTrue(TestConstants.DATE_REQUIRED_ERROR);
            (await _flightService.GetDepartureRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.DEPARTURE_DATE_IN_THE_PAST);
            (await _flightService.ShowsReturnDateRequiredAsync(results)).ShouldBeTrue(TestConstants.PAST_DATE_OR_ERROR);
            (await _flightService.GetReturnRequiredErrorMessageAsync(results)).ShouldBeEquivalentTo(TestConstants.RETURN_DATE_AFTER_DEPARTURE);
        }
    }
};
