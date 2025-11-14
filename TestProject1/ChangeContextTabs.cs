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
    internal class ChangeContextTabs
    { 
        private IWebDriver driver;
        [SetUp] public void SetUp() {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();


            //Opwn URL on a first tab
            driver.Navigate().GoToUrl("https://www.google.rs/");
            Console.WriteLine("First tab title: " + driver.Title);

            //open new tab
            ((IJavaScriptExecutor)driver).ExecuteScript("window.open('https://www.wikipedia.org/', '_blank');");

            //Switch context to the new tab
            var tabs = driver.WindowHandles;
            driver.SwitchTo().Window(tabs[1]);
            Console.WriteLine("Second tab title: " + driver.Title);

            //Close the seccond tab
            driver.Close();

            //Switch back to the first tab
            driver.SwitchTo().Window(tabs[0]);
            Console.WriteLine("Back to the tab title: " + driver.Title);


        }
        [Test]  public void Test() { }


        [TearDown] public void TearDown() {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }


}
