using NUnit.Framework.Internal;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V129.FedCm;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;
using static System.Net.Mime.MediaTypeNames;

namespace TestProject1
{
    internal class LocalRun
    {
        private IWebDriver driver;
        [SetUp] public void SetUp() {


            new WebDriverManager.DriverManager().SetUpDriver(new ChromeConfig());
            driver = new ChromeDriver();
            string filePath = @"C:\Users\Natalija\source\repos\TestProject1\TestProject1\locators.html";
            string fileURL = "file:///" + filePath.Replace("\\", "/");
            driver.Navigate().GoToUrl(fileURL);
            Thread.Sleep(1000);

            // task = pronadjite 3 text field pomocu bilo kojeg lokatora, unesite username, password i email 
            // pronadjite submit button i click submit button

            driver.FindElement(By.Id("username")).SendKeys("Test_username");

            driver.FindElement(By.Name("password")).SendKeys("Password");

            // task pronadjemo username pomocu xpath, izlistati sintaxu za xpath

             driver.FindElement(By.XPath("//input[@id='username']")).SendKeys("standard_user");


           // task = pronadjite 3 text field elementa pomoci cssa ili xpath unesite username i password i email
            
            driver.FindElement(By.XPath("//input[@name='password']")).SendKeys("standard_user");
            driver.FindElement(By.XPath("//input[@class='email-field']")).SendKeys("standard_user");


            // pronadjite submit button i click submit button pomoci xpath i cssa
            driver.FindElement(By.XPath("//button[@id='submit-btn']")).Click();


            // locirajte dropdown meni preko cssa i/ili xpath i selektujete bilo koju opciju, preko texta valua i indexa
            IWebElement dropdown1 = driver.FindElement(By.XPath("//select[@id='country']"));
            SelectElement select1 = new SelectElement(dropdown1);
            select1.SelectByValue("uk");

            Thread.Sleep(2000);



            //pronasli smo dropdown pomocu ID
            // IWebElement dropdown = driver.FindElement(By.Id("country"));
            //importovali support package SelectElement koji nam pomaze da odaberemo opcije na dropdownu
            // SelectElement select = new SelectElement(dropdown);


            //select by text
            //select.SelectByText("Serbia");
            //select.SelectByValue("us");
            // select.SelectByIndex(1);

        }



        [Test]
        public void Test()
        {

            IList<IWebElement> buttons = driver.FindElements(By.TagName("button"));
            foreach (var button in buttons)
            {
                Console.WriteLine(button.Text);

            }
            //submit-btn
            IWebElement submitBtn = driver.FindElement(By.Id("submit-btn"));
            //check if button is enabled
            bool isEnabled = submitBtn.Enabled;
            if(isEnabled)
            {
                Console.WriteLine("The button is enabled");
            }
            else
            {
                Console.WriteLine("The button is disabled");
            }

            //string value = submitBtn.GetAttribute("value");  atributi
            //Console.WriteLine(value);

            //sstring property = submitBtn.GetDomProperty("checked");   propertiji
            //Console.WriteLine(property);

        }
        [TearDown] public void TearDown() {
                if (driver != null)
                {
                    driver.Quit();
                    driver.Dispose();
                }
            }
        }
    } 
