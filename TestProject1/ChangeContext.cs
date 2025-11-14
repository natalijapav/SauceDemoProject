using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    internal class ChangeContext
    {

        [SetUp] public void SetUp() {
        IWebDriver driver1 = new ChromeDriver();
        IWebDriver driver2 = new FirefoxDriver();

            driver1.Navigate().GoToUrl("https://www.google.com/");
            driver2.Navigate().GoToUrl("https://www.google.rs/");

            Thread.Sleep(1000);

            driver1.Quit();
            driver2.Quit();
        
        }


       

        
    }
}
