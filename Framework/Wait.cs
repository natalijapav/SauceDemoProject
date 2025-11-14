using Framework.pageObjects;
using Framework2501.pageObjects;
using Framework2501.utilities;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NUnit.Framework;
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
        [Test]
        public void Test()
        {
            // Initialize LoginPage objekte i metode
            LoginPage loginPage = new LoginPage(driver);

            // Upotrebi log in metodu iz pageObjects/LoginPage.cs da bi se uspesno logovali
            loginPage.Login("standard_user", "secret_sauce");

            // explicit wait + download DotNetSeleniumExtras.WaitHelpers
            WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
            wait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(By.ClassName("title")));

            // print all products
            IList<IWebElement> products = driver.FindElements(By.CssSelector(".inventory_item_name"));
            Assert.That(products.Count(), Is.GreaterThan(5), "0 products found");

            // mozete ga koristiti za dinamcke elemente kao i za npr arrayList (daj primer za sledeci cas (array))
            foreach (var item in products)
            {
                TestContext.Progress.WriteLine(item.Text);
            }
        }
    }
}