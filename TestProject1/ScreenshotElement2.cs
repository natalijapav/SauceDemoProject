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
    internal class ScreenshotElement2
    {
        private IWebDriver driver;
        [SetUp]
        public void SetUp()
        {

            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            driver.Navigate().GoToUrl("https://www.wikipedia.org");
            driver.Manage().Window.Maximize();
            

        }

       

        [Test]  public void Test() {

            //find element you wish to print name="q"
            IWebElement picture = driver.FindElement(By.ClassName("central-featured"));


            //take a screenshot of that element
            TakeElementScreenshot(picture, "wiki-fr");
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
                string diretoryPath = Path.Combine(Directory.GetCurrentDirectory(), "NewScreenshots");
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