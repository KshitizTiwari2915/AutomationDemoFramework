using AutomationDemoFramework.Utilities;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationDemoFramework.Base
{
    public class BasePage
    {
        protected IWebDriver driver;

        public BasePage(IWebDriver driver)
        {
            this.driver = driver;
        }

        protected void Click(By locator)
        {
            //driver.FindElement(locator).Click();
            var element = new WaitHelper(driver).WaitForElementToBeClickable(locator);
            element.Click();
        }

        protected void EnterText(By locator, string text)
        {
            //driver.FindElement(locator).Clear();
            //driver.FindElement(locator).SendKeys(text);

            var element = new WaitHelper(driver).WaitForElementToBeVisible(locator);
            element.Clear();
            element.SendKeys(text);
        }

        protected string GetText(By locator)
        {
            return driver.FindElement(locator).Text;
        }
    }
}
