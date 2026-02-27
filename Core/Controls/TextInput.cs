using Microsoft.Playwright;
using Serilog;
using TestAutomationFrameworkWithPlayWright.Core.Constants;

namespace TestAutomationFrameworkWithPlayWright.Core.Controls
{
    public class TextInput : BaseControl
    {
        public TextInput(ILocator locator) : base(locator) { }

        public async Task SetText(string text)
        {
            Log.Information("SetText: '{Text}' => {Locator}", text, _locator);
            await FillText(text);
        }

        public async Task SetFormattedDate(DateTime date)
        {
            var formatted = date.ToString(TestConstants.DATE_FORMAT);
            Log.Information("SetFormattedDate: '{Date}' (format \"MM/dd/yyyy\") => {Locator}", formatted, _locator);
            await SetText(formatted);
        }
    }
}
