using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationDemoFramework.Utilities
{
    public class ScreenshotHelper
    {
        public static string CaptureScreenshot(IWebDriver driver, string testName)
        {
            try
            {
                ITakesScreenshot screenshotDriver = (ITakesScreenshot)driver;
                var screenshot = screenshotDriver.GetScreenshot();

                string directory = Path.Combine(Directory.GetCurrentDirectory(), "Screenshots");

                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                string filePath = Path.Combine(directory,
                    $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png");

                screenshot.SaveAsFile(filePath);

                return filePath;
            }
            catch
            {
                return null;
                // avoid breaking test on screenshot failure
            }
        }
    }
}
