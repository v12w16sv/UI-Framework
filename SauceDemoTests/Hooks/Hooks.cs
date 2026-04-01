using SauceDemoTests.Drivers;
using TechTalk.SpecFlow;

namespace SauceDemoTests.Hooks
{
    [Binding]
    public class Hooks
    {
        [AfterScenario]
        public void AfterScenario()
        {
            DriverManager.Quit();
        }
    }
}