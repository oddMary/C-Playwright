using Microsoft.Playwright;

namespace TestAutomationFrameworkWithPlayWright.Core.Controls
{
    public class Checkbox : BaseControl
    {
        public Checkbox(ILocator locator) : base(locator) { }

        public async Task<bool> IsSelected()
        {
            return await _locator.IsCheckedAsync();
        }
    }
}
