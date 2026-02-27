using Microsoft.Playwright;

namespace TestAutomationFrameworkWithPlayWright.Core.Controls
{
    public class Select : BaseControl
    {
        public Select(ILocator locator) : base(locator) { }

        public async Task SelectOption(string option)
        {
            await _locator.SelectOptionAsync(option);
        }
    }
}
