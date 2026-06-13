using OpenQA.Selenium;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Chrome;
using System;

namespace SolutionEngineerAssesment.Drivers
{
    public static class WebDriverFactory
    {
        public static IWebDriver CreateDriver()
        {
            string username = "husains97";
            string accessKey = "lq4A5FDxPKykJkerGuJpCTPD9Nz3d7pqTTwQxjg7lI4KaM5HOR";

            var ltOptions = new ChromeOptions();
            ltOptions.PlatformName = "Windows 10";
            ltOptions.BrowserVersion = "latest";

            // Add LambdaTest-specific options
            ltOptions.AddAdditionalOption("LT:Options", new
            {
                user = username,
                accessKey = accessKey,
                build = "C# NUnit Build",
                name = "Sample Test",
                selenium_version = "4.0.0",
                w3c = true
            });

            return new RemoteWebDriver(
                new Uri($"https://{username}:{accessKey}@hub.lambdatest.com/wd/hub"),
                ltOptions
            );
        }
    }
}
