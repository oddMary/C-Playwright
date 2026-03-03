using Allure.NUnit;
using Allure.NUnit.Attributes;
using NUnit.Framework;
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

            await _flightAssertions.ShouldHaveFlightsAsync(results, TestConstants.NO_AWAILABLE_FLIGHTS);
            //(await _flightAssertions.NoFlightsMessageNotShownAsync(results)).ShouldBeTrue(TestConstants.UNEXPECTED_NO_FLIGHTS_FOUND);
            await _flightAssertions.ShouldMatchRouteAsync(results, TestConstants.DEFAULT_FROM, TestConstants.TO_CITY_NOT_MATCH);
            await _flightAssertions.ShouldMatchRouteAsync(results, TestConstants.DEFAULT_TO, TestConstants.FROM_CITY_NOT_MATCH);
            await _flightAssertions.ShouldMatchDepartureFlightDateAsync(results, _departureDate, TestConstants.TO_CITY_NOT_MATCH);
        }

        [Test]
        public async Task N02_Search_RoundTrip_WithValidDates_DisplaysMatchingFlights()
        {
            var results = await _flightService.SearchRoundWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate, _returnDate);

            await _flightAssertions.ShouldHaveFlightsAsync(results, TestConstants.NO_AWAILABLE_FLIGHTS);
            //(await _flightAssertions.NoFlightsMessageNotShownAsync(results)).ShouldBeTrue(TestConstants.UNEXPECTED_NO_FLIGHTS_FOUND);
            await _flightAssertions.ShouldMatchRouteAsync(results, TestConstants.DEFAULT_FROM, TestConstants.TO_CITY_NOT_MATCH);
            await _flightAssertions.ShouldMatchRouteAsync(results, TestConstants.DEFAULT_TO, TestConstants.FROM_CITY_NOT_MATCH);
            await _flightAssertions.ShouldMatchDepartureFlightDateAsync(results, _departureDate, TestConstants.TO_CITY_NOT_MATCH);
            await _flightAssertions.ShouldMatchReturnFlightDateAsync(results, _returnDate, TestConstants.RETURN_DATE_NOT_MATCH);
        }

        [Test]
        public async Task N03_Search_SinglePassenger_DefaultAdult_DisplaysFlights()
        {
            var adults = 1;

            var results = await _flightService.SearchWithPassengersAsync(
                TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate, adults);
            var message = string.Format(TestConstants.EXPECTED_FLIGHTS, adults);

            await _flightAssertions.ShouldHaveFlightsAsync(results, message);
        }

        [Test]
        public async Task N04_Search_MultiplePassengers_DisplaysFlightsWithSufficientSeats()
        {
            var adults = 3;

            var results = await _flightService.SearchWithPassengersAsync(
                TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate, adults);
            var message = string.Format(TestConstants.EXPECTED_FLIGHTS, adults);

            await _flightAssertions.ShouldHaveFlightsAsync(results, message);
        }

        [Test]
        public async Task N05_SelectFlight_FromSearchResults_ShowsPaymentModal()
        {
            var results = await _flightService.SearchOneWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate);
            var paymentModal = await _flightService.OpenPaymentForFirstFlightAsync(results);

            await _paymentAssertions.ShouldShowPaymentModalAsync(paymentModal, TestConstants.PAYMENT_MODAL_NOT_OPENED);
        }

        [Test]
        public async Task N06_Booking_WithValidPassengerAndPaymentData_Succeeds()
        {
            var results = await _flightService.SearchOneWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, _departureDate);
            var paymentModal = await _flightService.OpenPaymentForFirstFlightAsync(results);
            var completed = await _paymentService
                .CompleteBookingWithValidDataAsync(paymentModal, "4242424242424242", "12/30", "123");

            await _paymentAssertions.ShouldShowPaymentModalAsync(paymentModal, TestConstants.BOOKING_CONFIRMATION_ID_NOT_FOUND);
        }

        // ---------- Negative ----------

        [Test]
        public async Task N07_Search_EmptyOrigin_ShowsRequiredFieldError()
        {
            var results = await _flightService.SearchOneWayWithoutOriginAsync(TestConstants.DEFAULT_TO, _departureDate);

            await _flightAssertions.ShouldShownOriginRequiredAsync(results, TestConstants.ORIGIN_REQUIRED_ERROR);
            await _flightAssertions.OriginRequiredMessageShouldBeAsync(results, TestConstants.SELECT_DEPARTURE_CITY);
        }

        [Test]
        public async Task N08_Search_EmptyDestination_ShowsRequiredFieldError()
        {
            var results = await _flightService.SearchOneWayWithoutDestinationAsync(TestConstants.DEFAULT_FROM, _departureDate);

            await _flightAssertions.ShouldShownDestinationRequiredAsync(results, TestConstants.DESTINATION_REQUIRED_ERROR);
            await _flightAssertions.DestinationRequiredMessageShouldBeAsync(results, TestConstants.SELECT_DESTINATION_CITY);
        }

        [Test]
        public async Task N09_Search_EmptyDepartureDate_ShowsRequiredFieldError()
        {
            var results = await _flightService.SearchOneWayWithoutDepartureDateAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO);

            await _flightAssertions.ShouldShownDepartureDateRequiredAsync(results, TestConstants.DATE_REQUIRED_ERROR);
            await _flightAssertions.DepartureDateRequiredMessageShouldBeAsync(results, TestConstants.DEPARTURE_DATE_IN_THE_PAST);
        }

        [Test]
        public async Task N10_Search_DepartureDateInPast_BlockedWithError()
        {
            var dateInThePast = DateTime.Today.AddDays(-7); ;
            var results = await _flightService.SearchOneWayWithoutReturnDateAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_TO, dateInThePast);

            await _flightAssertions.ShouldShownDepartureDateRequiredAsync(results, TestConstants.PAST_DATE_OR_ERROR);
            await _flightAssertions.DepartureDateRequiredMessageShouldBeAsync(results, TestConstants.DEPARTURE_DATE_IN_THE_PAST);
        }

        [Test]
        public async Task N11_Search_SameOriginAndDestination_OneWay_ShowsReturnDestinationConflict()
        {
            var results = await _flightService.SearchOneWayAsync(TestConstants.DEFAULT_FROM, TestConstants.DEFAULT_FROM, _departureDate);

            await _flightAssertions.ShouldShownDestinationRequiredAsync(results, TestConstants.DESTINATION_REQUIRED_ERROR);
            await _flightAssertions.DestinationRequiredMessageShouldBeAsync(results, TestConstants.SAME_DERARTURE_AND_DESTINATION);
        }

        [Test]
        public async Task N12_Search_SameOriginAndDestination_RoundWay_ShowsReturnDestinationConflict()
        {
            var results = await _flightService.SearchRoundWayAsync(TestConstants.DEFAULT_TO, TestConstants.DEFAULT_TO, _departureDate, _returnDate);

            await _flightAssertions.ShouldShownDestinationRequiredAsync(results, TestConstants.DESTINATION_REQUIRED_ERROR);
            await _flightAssertions.DestinationRequiredMessageShouldBeAsync(results, TestConstants.SAME_DERARTURE_AND_DESTINATION);
        }

        [Test]
        public async Task N13_Search_OneWay_EmptyFieldsShowsConflicts()
        {
            var results = await _flightService.SearchOneWayFlightsWithEmptyFieldsAsync();

            await _flightAssertions.ShouldShownOriginRequiredAsync(results, TestConstants.ORIGIN_REQUIRED_ERROR);
            await _flightAssertions.OriginRequiredMessageShouldBeAsync(results, TestConstants.SELECT_DEPARTURE_CITY);
            await _flightAssertions.ShouldShownDestinationRequiredAsync(results, TestConstants.DESTINATION_REQUIRED_ERROR);
            await _flightAssertions.DestinationRequiredMessageShouldBeAsync(results, TestConstants.SELECT_DESTINATION_CITY);
            await _flightAssertions.ShouldShownDepartureDateRequiredAsync(results, TestConstants.DATE_REQUIRED_ERROR);
            await _flightAssertions.DepartureDateRequiredMessageShouldBeAsync(results, TestConstants.DEPARTURE_DATE_IN_THE_PAST);
        }

        [Test]
        public async Task N14_Search_RoundWay_EmptyFieldsShowsConflicts()
        {
            var results = await _flightService.SearchRoundWayFlightsWithEmptyFieldsAsync();

            await _flightAssertions.ShouldShownOriginRequiredAsync(results, TestConstants.ORIGIN_REQUIRED_ERROR);
            await _flightAssertions.OriginRequiredMessageShouldBeAsync(results, TestConstants.SELECT_DEPARTURE_CITY);
            await _flightAssertions.ShouldShownDestinationRequiredAsync(results, TestConstants.DESTINATION_REQUIRED_ERROR);
            await _flightAssertions.DestinationRequiredMessageShouldBeAsync(results, TestConstants.SELECT_DESTINATION_CITY);
            await _flightAssertions.ShouldShownDepartureDateRequiredAsync(results, TestConstants.DATE_REQUIRED_ERROR);
            await _flightAssertions.DepartureDateRequiredMessageShouldBeAsync(results, TestConstants.DEPARTURE_DATE_IN_THE_PAST);
            await _flightAssertions.ShouldShownReturnDateRequiredAsync(results, TestConstants.PAST_DATE_OR_ERROR);
            await _flightAssertions.ReturnDateRequiredMessageShouldBeAsync(results, TestConstants.RETURN_DATE_AFTER_DEPARTURE);
        }
    }
};
