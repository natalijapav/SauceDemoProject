using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace TestProject1
{
    internal class ScreenshotPage2
    {
        private IWebDriver driver;
        [SetUp]
        public void SetUp()
        {

            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.wikipedia.com");
            driver.Manage().Window.Maximize();
            // take screenshoot of the entire page
            TakesScreenshot("wikipedia_homepage");

        }

        [Test]
        public void Test()
        {
        }

        [TearDown]
        public void TearDown()
        {

            if (driver != null)
            {
                driver.Dispose();
            }
        }

        private void TakesScreenshot(string fileName)
        {

            try
            {
                // cast the driver to ItakesScreenshot
                Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();

                //define the directory and file path
                string directoryPath = Path.Combine(Directory.GetCurrentDirectory(), "screenshoots");

                //make sure this directory exists
                Directory.CreateDirectory(directoryPath);
                string filePath = Path.Combine(directoryPath, $"{fileName}.png");

                //save the screenshoot directly
                screenshot.SaveAsFile(filePath);
                Console.WriteLine($"Screenshoots saved @ {filePath}");


            }

            catch (Exception ex)
            {
                Console.WriteLine("Failed to take a screenshoot");

            }
        }




    }
}
