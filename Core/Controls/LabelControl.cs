using Microsoft.Playwright;
using System.Diagnostics;
using TestAutomationFrameworkWithPlayWright.Core.Config;

namespace TestAutomationFrameworkWithPlayWright.Core.Controls
{
    public class LabelControl : BaseControl
    {
        public LabelControl(ILocator locator) : base(locator) { }

        public async Task<List<LabelControl>> GetListAsync(int? timeoutMs = null, int stableMillis = 200)
        {
            var to = timeoutMs ?? (TestConfig.CurrentSetting.TimeoutMSec);

            await _locator.First.WaitForAsync(new()
            {
                State = WaitForSelectorState.Attached,
                Timeout = to
            });

            int countFinal = await _locator.CountAsync();
            var list = new List<LabelControl>(countFinal);
            for (int i = 0; i < countFinal; i++)
                list.Add(new LabelControl(_locator.Nth(i)));

            return list;
        }
    }
}
