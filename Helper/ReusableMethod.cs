using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;


namespace SolutionEngineerAssesment.Helper
{
    public static class ReusableMethod
    {

        public static IWebElement WaitForElementVisible(IWebDriver driver, By by, int timeoutInSeconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(drv =>
            {
                var element = drv.FindElement(by);
                return (element.Displayed) ? element : null;
            });
        }


        public static IWebElement WaitForElementClickable(IWebDriver driver, By by, int timeoutInSeconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
            return wait.Until(drv =>
            {
                var element = drv.FindElement(by);
                return (element != null && element.Displayed && element.Enabled) ? element : null;
            });
        }
        public static void WaitForPageLoad(IWebDriver driver, int timeoutInSeconds = 10)
        {
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.Until(drv =>
            {
                return ((IJavaScriptExecutor)drv).ExecuteScript("return document.readyState").ToString().Equals("complete");
            });
        }
    }

}

