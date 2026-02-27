using AutomationDemoFramework.Base;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationDemoFramework.Pages
{
    public class LoginPage : BasePage
    {
        private By username = By.Id("username");
        private By password = By.Id("password");
        private By loginButton = By.CssSelector("button[type='submit']");
        private By successMessage = By.Id("flash");

        public LoginPage(IWebDriver driver) : base(driver)
        {
        }

        public void EnterUsername(string user)
        {
            EnterText(username, user);
        }

        public void EnterPassword(string pass)
        {
            EnterText(password, pass);
        }

        public void ClickLogin()
        {
            Click(loginButton);
        }

        public string GetSuccessMessage()
        {
            return GetText(successMessage);
        }
    }
}
