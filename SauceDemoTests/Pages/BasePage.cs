using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemoTests.Drivers;

namespace SauceDemoTests.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver Driver => DriverManager.Driver;
        
        protected WebDriverWait Wait => new WebDriverWait(Driver, TimeSpan.FromSeconds(10));
        
        protected void Click(By locator)
        {
            Wait.Until(d => d.FindElement(locator).Displayed);
            Driver.FindElement(locator).Click();
        }
        
        protected void EnterText(By locator, string text)
        {
            var element = Wait.Until(d => d.FindElement(locator));
            element.Clear();
            element.SendKeys(text);
        }
        
        protected string GetText(By locator)
        {
            return Wait.Until(d => d.FindElement(locator)).Text;
        }
    }
}