using Framework2501.pageObjects;
using Framework2501.utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebDriverManager.DriverConfigs.Impl;
namespace Semos11
{
    internal class Wait : BaseClass
    {
        private object titleElement;

        [Test]
        public void Test()
        {
            // Initialize LoginPage objekte i metode
            LoginPage loginPage = new LoginPage(driver);

            // Upotrebi log in metodu iz pageObjects/LoginPage.cs da bi se uspesno logovali
            loginPage.Login("standard_user", "secret_sauce");

            // explicit wait + download DotNetSeleniumExtras.WaitHelpers
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            IWebElement titleElement = wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.ClassName("title")));

            //potvrdi da smo se uspesno logovali
            Assert.That(titleElement.Displayed, Is.True, "Title of the landing page is not displayed, log in might have failed!");
            Assert.That(titleElement.Text, Is.EqualTo("Products"), "Unexpected page title, log in might have failed");

            // odaberi expected items: Sauce Labs Backpack, Sauce labs fleece jacket, Sauce labs onesie
            List<string> expectedProduct = new List<string> { "Sauce Labs Backpack", "Sauce Labs Fleece Jacket", "Sauce Labs Onesie" };

            // print all products
            IList<IWebElement> products = driver.FindElements(By.CssSelector(".inventory_item_name"));
            Assert.That(products.Count(), Is.GreaterThan(5), "0 products found");

            // Napravi iteraciju kroz proizvode i click "add to cart " za expected proizvode
            foreach(IWebElement product in products)
            {
                string productName = product.Text;  //get product name 
                TestContext.Progress.WriteLine($"Found product:{productName}");

                if (expectedProduct.Contains(productName)) 
                {
                    TestContext.Progress.WriteLine($"Adding to cart:{productName}");
                    //locate and click the "Add to cart" button - koristi advance locator - ancestor, xpath
                    
                }
            }

            
            
            // ako je product u listi expected, click to add it to chart

        }
    }
}
