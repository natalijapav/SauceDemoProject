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
    internal class ScreenshotElement
    {
        private IWebDriver driver;
        [SetUp] public void SetUp() {

            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.google.com");
            driver.Manage().Window.Maximize();
            // take screenshoot of the entire page
            //TakesScreenshot("google_homepage");

        }

        [Test]  public void Test() {

            //find element you wish to print name="q"
            IWebElement searchBar = driver.FindElement(By.Name("q"));

            //take a screenshot of that element
            TakeElementScreenshot(searchBar, "google_searchbar");
        }

        [TearDown]
        public void TearDown()
        {

            if (driver != null)
            {
                driver.Dispose();
            }
        }

        private void TakeElementScreenshot(IWebElement element, string fileName)
        {
            try
            {
                // Cast the driver to ItakesScreenshot
                Screenshot Elementscreenshot = ((ITakesScreenshot)element).GetScreenshot();

                // Define the directory and file path
                string diretoryPath = Path.Combine(Directory.GetCurrentDirectory(), "screenshots");
                // Make sure this directory exsist
                Directory.CreateDirectory(diretoryPath);
                string filePath = Path.Combine(diretoryPath, $"{fileName}.png");

                // Save the screenshot directly
                Elementscreenshot.SaveAsFile(filePath);
                Console.WriteLine($"Screenshots saved @ {filePath}");

            }



            catch (Exception ex)
            {
                Console.WriteLine("Failed to take a screenshot");
            }

        }

    }
}

        

        


    

