using AutomationDemoFramework.Hooks;
using AutomationDemoFramework.Infrastructure;
using AutomationDemoFramework.Pages;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationDemoFramework.Step_Definitions
{
    [Binding]
    public class LoginSteps
    {
        private readonly LoginPage loginPage;

        public LoginSteps(DriverContext driverContext)
        {
            loginPage = new LoginPage(driverContext.Driver);
        }

        [Given("I enter valid username")]
        public void GivenIEnterValidUsername()
        {
            loginPage.EnterUsername("tomsmith");
        }

        [Given("I enter valid password")]
        public void GivenIEnterValidPassword()
        {
            loginPage.EnterPassword("SuperSecretPassword!");
        }

        [When("I click login button")]
        public void WhenIClickLoginButton()
        {
            loginPage.ClickLogin();
        }

        [Then("I should see success message")]
        public void ThenIShouldSeeSuccessMessage()
        {
            string message = loginPage.GetSuccessMessage();
            Assert.IsTrue(message.Contains("You logd into a secure area!"));
        }
    }
}
