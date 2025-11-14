using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;

namespace TestProject1
{
    internal class Wait
    {
        IWebDriver driver;
        [SetUp] public void SetUp() 
        {
            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();

            //Thread.Sleep(5000);

            //define implicit wait:
            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);


            driver.Url = "https://www.saucedemo.com/";
            
        }

        [Test] public void Test() 
        {
            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
            driver.FindElement(By.Name("password")).SendKeys("secret_sauce");

            driver.FindElement(By.CssSelector("input[id='login-button']")).Click();

            // explicit wait title + download DotNetSeleniumExtras.WaitHelpers
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.ClassName("title")));

            //print all products

            IList<IWebElement> products = driver.FindElements(By.CssSelector(".inventory_item_name"));
            Assert.That(products.Count(), Is.GreaterThan(0), "0 products found");

            foreach (var item in products)

            {
                TestContext.Progress.WriteLine(item.Text);
            }


        }

        [TearDown] public void TearDown() 
        {
            if (driver != null)
            {
                driver.Dispose();
            }
        }   
    }
}
