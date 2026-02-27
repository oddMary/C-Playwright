using Allure.Net.Commons;
using Microsoft.Playwright;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using Serilog;
using TestAutomationFrameworkWithPlayWright.Core.Config;
using TestAutomationFrameworkWithPlayWright.Core.Constants;
using TestAutomationFrameworkWithPlayWright.Core.Logger;
using TestAutomationFrameworkWithPlayWright.Services;

namespace TestAutomationFrameworkWithPlayWright.Tests
{
    public class BaseTest
    {
        protected FlightBookingService _flightService;
        protected PaymentModalService _paymentService;

        protected DateTime _departureDate;
        protected DateTime _returnDate;


        protected IPlaywright _playwright = default!;
        protected IBrowser _browser = default!;
        protected IBrowserContext _context = default!;
        protected IPage Page = default!;

        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            LogConfig.Configure();
            Log.Information("=== Test run started ===");
            CleanArtifacts();
        }

        [SetUp]
        public async Task SetUp()
        {
            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true
            });

            _context = await _browser.NewContextAsync();
            Page = await _context.NewPageAsync();
            _flightService = new FlightBookingService(Page);
            _paymentService = new PaymentModalService();
            _departureDate = DateTime.Today.AddDays(7);
            _returnDate = DateTime.Today.AddDays(8);

            await _flightService.InitAsync();
        }

        [TearDown]
        public async Task AfterEach()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status != TestStatus.Passed)
            {
                try
                {
                    var testName = TestContext.CurrentContext.Test.Name;
                    var path = await SaveAsync(Page, testName);
                    if (path != null)
                    {
                        AllureApi.AddAttachment(testName, TestConstants.SCREENSHOTS_ATTACHMENT_TYPE, path);
                    }
                }

                catch (Exception ex)
                {
                    Log.Debug("");
                }
            }

            try { await _browser.CloseAsync(); } catch { }
            _playwright?.Dispose();
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            Log.Information("=== Test run finished ===");
            Log.CloseAndFlush();

        }
        public void CleanArtifacts()
        {
            var baseDir = AppContext.BaseDirectory;

            var paths = new[]
            {
            Path.Combine(baseDir, TestConstants.LOGS_FOLDER),
            Path.Combine(baseDir, TestConstants.ALLURE_RESULTS_FOLDER),
            Path.Combine(baseDir, TestConstants.ALLURE_REPORT_FOLDER)
        };

            foreach (var dir in paths)
            {
                try
                {
                    if (Directory.Exists(dir))
                        Directory.Delete(dir, recursive: true);
                }
                catch { }
            }
            Directory.CreateDirectory(Path.Combine(baseDir, TestConstants.LOGS_FOLDER, TestConstants.SCREENSHOTS_FOLDER));
            Directory.CreateDirectory(Path.Combine(baseDir, TestConstants.ALLURE_REPORT_FOLDER));
            Directory.CreateDirectory(Path.Combine(baseDir, TestConstants.ALLURE_RESULTS_FOLDER));
        }

        public static async Task<string?> SaveAsync(IPage page, string testName)
        {
            var baseDir = AppContext.BaseDirectory;
            Directory.CreateDirectory(baseDir);

            try
            {
                if (page is null)
                {
                    Log.Warning("ScreenshotHelper.SaveAsync: page is null. Skipping.");
                    return null;
                }

                var date = DateTime.Now.ToString(TestConstants.SCREENSHOT_DATE_FORMAT);
                var time = DateTime.Now.ToString(TestConstants.SCREENSHOT_TIME_FORMAT);

                var folder = Path.Combine(baseDir, date, testName);
                Directory.CreateDirectory(folder);

                var fileName = $"{time}.{TestConstants.IMG_FORMAT}";
                var path = Path.Combine(folder, fileName);

                await page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Path = path,
                    FullPage = true
                });

                Log.Information("Screenshot saved: {Path}", path);
                return path;
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ScreenshotHelper.SaveAsync: failed to save screenshot for test {TestName}", testName);
                return null;
            }
        }

    }
}
