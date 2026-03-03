using Microsoft.Playwright;
using Serilog;

namespace TestAutomationFrameworkWithPlayWright.Core.Controls
{
    public class BaseControl 
    {
        protected readonly ILocator _locator;
        protected ILocator Locator => _locator;

        public BaseControl(ILocator locator) => _locator = locator;

        public async Task Click()
        {
            Log.Debug($"Click => {_locator}");
            await _locator.ClickAsync();
        }

        public async Task FillText(string text)
        {
            Log.Debug($"FillText => {_locator}");
            await _locator.FillAsync(text);
        }

        public async Task<string?> GetText()
        {
            Log.Debug($"GetText => {_locator}");
            var text = await _locator.InnerTextAsync();
            return text?.Trim() ?? string.Empty;
        }

        public async Task ScrollToCenterAndClickAsync()
        {
            try
            {
                await _locator.ScrollIntoViewIfNeededAsync();
                await Click();
                Log.Information("ScrollToCenterAndClick: clicked => {Locator}", _locator);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "ScrollToCenterAndClickAsync: failed for => {Locator}", _locator);
                throw;
            }
        }
    }
}
