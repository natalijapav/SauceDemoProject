using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using WebDriverManager.DriverConfigs.Impl;

namespace TestProject1
{
    public class Tests
    {
        private IWebDriver driver;
        [SetUp]
        public void Setup()
        {
            //Console.WriteLine("Test message");
            //TestContext.Progress.WriteLine("setup method execution - I go first"); //entity framework
            //IWebDriver driver = new ChromeDriver();
            //new WebDriverManager.DriverManager().SetUpDriver(new EdgeConfig());
            //driver = new EdgeDriver();

            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();

            driver.Navigate().GoToUrl("https://www.google.com");
            driver.Manage().Window.Maximize();
            TestContext.Progress.WriteLine(driver.Title);
            TestContext.Progress.WriteLine(driver.Url);
            //driver.Quit();


        }

        [Test]
        public void Test1()
        {
            //Assert.Pass();
            TestContext.Progress.WriteLine("I am a test, I run after the setup!");
            string actualBehavior = driver.Title;
            string expectedBehavior = "Google";
            Assert.That(actualBehavior, Is.EqualTo(expectedBehavior));
        }

        [TearDown]
        public void TearDown() //CloseBrowser
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
                TestContext.Progress.WriteLine("I am closing the browser, end of test.");
            }

            //TestContext.Progress.WriteLine("I go last - Close everything!");
        } 

    }
}