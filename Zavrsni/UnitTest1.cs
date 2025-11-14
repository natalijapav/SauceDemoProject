using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using WebDriverManager.DriverConfigs.Impl;

namespace Zavrsni
{
    public class Tests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://saucedemo.com");
            driver.Manage().Window.Maximize();
        }

        [Test]
        public void Test1()
        {
            //Assert.Pass();
            TestContext.Progress.WriteLine("I am a test, I run after the setup!");
            string actualBehavior = driver.Title;
            string expectedBehavior = "Swag";
            Assert.That(actualBehavior, Is.EqualTo(expectedBehavior));
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                TestContext.Progress.WriteLine("I am closing the browser, end of test.");
            }
        }
    }
}