using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace Semos11
{
    internal class Locators
    {
        IWebDriver driver;
        [SetUp]
        public void SetUp()
        {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            driver.Url = "https://www.saucedemo.com/";
            driver.Manage().Window.Maximize();
            
        }
        [Test] 
        public void Test()
        {
            // automate entering username and password
            // find username by ID and enter username

            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");

            // find password by Id and enter password
            driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
            Thread.Sleep(2000);
            
           
        
            driver.FindElement(By.CssSelector("input[id='login-button']")).Click();
            

            Thread.Sleep(5000);

        }
        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }



    }
}