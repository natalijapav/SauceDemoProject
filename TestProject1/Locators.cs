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
            //driver.Manage().Window.Minimize();
            //driver.Manage().Window.FullScreen();

            // vezba za back-fwd
            driver.Navigate().GoToUrl("https://www.google.com");

            Console.WriteLine("Navigated to " + driver.Title);

            Thread.Sleep(2000);

            driver.Navigate().Back();

            Console.WriteLine("Driver is back to " + driver.Title);

            Thread.Sleep(2000);

            driver.Navigate().Forward();

            Console.WriteLine("Driver forwarded to" + driver.Title);

            Thread.Sleep(2000);

            driver.Navigate().Back();

            Console.WriteLine("Driver is back to " + driver.Title);



        }
        [Test]
        public void Test()
        {
            // automate entering username and password
            // find username by ID and enter username
            driver.FindElement(By.Id("user-name")).SendKeys("Test_username");
            // find password by Name and enter password
           driver.FindElement(By.Name("password")).SendKeys("Password");
            Thread.Sleep(2000);

            // find element by Name and clear entered text
            //driver.FindElement(By.Name("password")).Clear();

            // CSS selectors
            // sintaksa za css selector: tagname[attribute='value']
            // sintaksa za nas button za log in stranicu je: input[id='login-button']
            // sintaksa kada sami trazimo jedinstevi element u konzoli (this is the way!) $('input[id='login-button']')
            // task: find element for login button via css selector and click to login
            // button[type='submit']
            //driver.FindElement(By.CssSelector("button[type='submit']")).Click();
            //driver.FindElement(By.CssSelector("input[id='login-button']")).Click();


            // task je clickni da ugasis error preko ClassName
            // driver.FindElement(By.ClassName("error-button")).Click();

            //xPath
            // sintaksa za xpath je //tagname[@attribute='value']
            // sintaksa za xpath kada nam treba text buttona //button[text()='Login']
            // sintaksa u consoli $x('')

            // task refresh page
            //driver.Navigate().Refresh();

            // task unesi ispravan id preko xpath + travel unutar HTML
            // //div/form/div/input[@data-test='username'] standard_user secret_sauce
            // driver.FindElement(By.XPath("//div/form/div/input[@data-test='username']")).SendKeys("standard_user");

            //task unsesi uspravan password preko css selektor + travel unutar HTML
            // div form div input[type='password']
            // driver.FindElement(By.CssSelector("div form div input[type='password']")).SendKeys("secret_sauce");

            // task za sledeci cas- nadji log in button (ali ne copy/paste linija 69) i click to log in

            driver.FindElement(By.XPath("//input[@id='login-button']")).Click();

            driver.FindElement(By.CssSelector("#login-button")).Click();





            Thread.Sleep(2000);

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
