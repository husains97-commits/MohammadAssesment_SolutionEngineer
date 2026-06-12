using NUnit.Framework;
using OpenQA.Selenium;
using SolutionEngineerAssesment.Drivers;
using SolutionEngineerAssesment.Helper;
using System;


namespace SolutionEngineerAssesment.Test
{


    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class IphoneTest
    {
        IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = WebDriverFactory.CreateDriver();
        }
        [Test]
        public void AddIphoneToCart()
        {
            driver.Navigate().GoToUrl(PageObject.URL);
            ReusableMethod.WaitForPageLoad(driver);

            var _Searchbox = ReusableMethod.WaitForElementVisible(driver, By.XPath(PageObject.ItemSearchBox));
            _Searchbox.SendKeys(PageObject.IphoneModel);

            var _ClickOnSearchIcon = ReusableMethod.WaitForElementClickable(driver, By.XPath(PageObject.NavigateToSearchButton));
            _ClickOnSearchIcon.Click();


            var _Iphonemodel = ReusableMethod.WaitForElementClickable(driver, By.XPath(PageObject.Iphone16));
            _Iphonemodel.Click();

            ReusableMethod.WaitForPageLoad(driver);
            driver.SwitchTo().Window(driver.WindowHandles[1]);

            string price = ReusableMethod.WaitForElementVisible(driver, By.XPath(PageObject.IPrice)).Text;

            TestContext.WriteLine("iPhone Price: " + price);

            var _AddToCartButton = ReusableMethod.WaitForElementClickable(driver, By.XPath(PageObject.AddToCartButton));
            _AddToCartButton.Click();
        }
        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }

    }
}
