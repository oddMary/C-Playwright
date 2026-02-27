
namespace TestAutomationFrameworkWithPlayWright.Core.Config
{
    public class Settings
    {
        public string BaseUrl { get; set; } = "https://testerbud.com/practice-page-selection";
        public int TimeoutMSec { get; set; } = 7000;
        public string ScreenshotsPath { get; set; } = "Artifacts\\Screenshots";
    }
};
