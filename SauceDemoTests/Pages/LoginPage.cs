using OpenQA.Selenium;
using SauceDemoTests.Drivers;

namespace SauceDemoTests.Pages
{
    public class LoginPage : BasePage
    {
        private By UsernameField => By.Id("user-name");
        private By PasswordField => By.Id("password");
        private By LoginButton => By.Id("login-button");
        private By ErrorMessage => By.CssSelector("[data-test='error']");
        
        private const string Url = "https://www.saucedemo.com/";
        
        public void GoTo()
        {
            Driver.Navigate().GoToUrl(Url);
        }
        
        public void Login(string username, string password)
        {
            EnterText(UsernameField, username);
            EnterText(PasswordField, password);
            Click(LoginButton);
        }
        
        public string GetErrorMessage()
        {
            return GetText(ErrorMessage);
        }
        
        public bool IsOnProductsPage()
        {
            return Driver.Url.Contains("inventory");
        }
    }
}