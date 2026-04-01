using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemoTests.Drivers
{
    public static class DriverManager
    {
        private static IWebDriver? _driver;

        public static IWebDriver Driver
        {
            get
            {
                if (_driver == null)
                {
                    var options = new ChromeOptions();
                    options.AddArgument("--headless=new");
                    options.AddArgument("--no-sandbox");
                    options.AddArgument("--disable-gpu");
                    options.AddArgument("--log-level=3");
                    _driver = new ChromeDriver(options);
                }
                return _driver;
            }
        }

        public static void Quit()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver.Dispose();
                _driver = null;
            }
        }
    }
}