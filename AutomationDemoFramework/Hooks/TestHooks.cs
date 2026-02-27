using Allure.Net.Commons;
using AutomationDemoFramework.Infrastructure;
using AutomationDemoFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using Reqnroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationDemoFramework.Hooks
{
    [Binding]
    public class TestHooks
    {
        private readonly DriverContext _driverContext;

        public TestHooks(DriverContext driverContext)
        {
            _driverContext = driverContext;
        }

        [BeforeScenario]
        public void Setup(ScenarioContext scenarioContext)
        {
            LoggerHelper.Info("Starting scenario: " + scenarioContext.ScenarioInfo.Title); ;

            if (ConfigReader.GetBrowser() == "Chrome")
            {
                _driverContext.Driver = new ChromeDriver();
                _driverContext.Driver.Manage().Window.Maximize();
                _driverContext.Driver.Navigate().GoToUrl(ConfigReader.GetBaseUrl());
            }
            else if(ConfigReader.GetBrowser() == "Edge")
            {
                _driverContext.Driver = new EdgeDriver();
                _driverContext.Driver.Manage().Window.Maximize();
                _driverContext.Driver.Navigate().GoToUrl(ConfigReader.GetBaseUrl());
            }
            
        }

       /* [AfterStep]
        public void AfterEachStep(ScenarioContext scenarioContext)
        {
            if (scenarioContext.TestError != null)
            {
                var screenshotPath = ScreenshotHelper.CaptureScreenshot(
                   _driverContext.Driver,
                   scenarioContext.ScenarioInfo.Title);

                if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                {
                    AllureLifecycle.Instance.AddAttachment(
                        "Failure Screenshot",
                        "image/png",
                        File.ReadAllBytes(screenshotPath));
                }
            }
        } */

        [AfterStep]
        public void AfterEachStep(ScenarioContext scenarioContext)
        {
            if (scenarioContext.TestError != null)
            {
                var screenshot = ((ITakesScreenshot)_driverContext.Driver).GetScreenshot();

                AllureApi.AddAttachment(
                    "Failure Screenshot",
                    "image/png",
                    screenshot.AsByteArray);
            }
        }

        [AfterScenario]
        public void TearDown(ScenarioContext scenarioContext)
        {
            if (scenarioContext.TestError != null)
            {
                LoggerHelper.Error("Scenario failed: " + scenarioContext.TestError?.Message);

            }

            LoggerHelper.Info("Ending scenario: " + scenarioContext.ScenarioInfo.Title);

            _driverContext.Driver.Quit();
        }
    }
}
