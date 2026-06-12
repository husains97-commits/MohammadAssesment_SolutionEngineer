using NUnit.Framework;
using OpenQA.Selenium;
using SolutionEngineerAssesment.Drivers;
using SolutionEngineerAssesment.Helper;

namespace SolutionEngineerAssesment.Test
{
    [TestFixture]
    [Parallelizable(ParallelScope.All)]
    public class GalaxyTest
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
            _Searchbox.SendKeys(PageObject.GalaxyModel);

            var _ClickOnSearchIcon = ReusableMethod.WaitForElementClickable(driver, By.XPath(PageObject.NavigateToSearchButton));
            _ClickOnSearchIcon.Click();


            var _Galaxyphonemodel = ReusableMethod.WaitForElementClickable(driver, By.XPath(PageObject.Galaxy26Ultra));
            _Galaxyphonemodel.Click();

            ReusableMethod.WaitForPageLoad(driver);
            driver.SwitchTo().Window(driver.WindowHandles[1]);

            string Gprice = ReusableMethod.WaitForElementVisible(driver, By.XPath(PageObject.Gprice)).Text;

            TestContext.WriteLine("Galaxy Price: " + Gprice);

            var _AddToCartButton = ReusableMethod.WaitForElementClickable(driver, By.XPath(PageObject.GalaxyAddToCartButton));
            _AddToCartButton.Click();
        }
        [TearDown]
        public void Cleanup()
        {
            driver.Quit();
        }
    }
}
