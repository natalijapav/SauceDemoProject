using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Framework2501.pageObjects
{
    internal class LoginPage
    {
        private readonly IWebDriver driver;
        public LoginPage(IWebDriver driver)
        {
            this.driver = driver;
        }
        // Web elementi sa log in stranice:
        //driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
        //driver.FindElement(By.Name("password")).SendKeys("secret_sauce");
        //driver.FindElement(By.CssSelector("input[id='login-button']")).Click();
        private IWebElement UsernameField => driver.FindElement(By.Id("user-name"));
        private IWebElement PasswordField => driver.FindElement(By.Name("password"));
        private IWebElement LoginButton => driver.FindElement(By.CssSelector("input[id='login-button']"));
        // Metode pomocu kojih poizivamo akcije sa log in page-a
        public void EnterUsername(string username)
        {
            UsernameField.SendKeys(username);
        }
        public void EnterPassword(string password)
        {
            PasswordField.SendKeys(password);
        }
        public void ClickLogin()
        {
            LoginButton.Click();
        }
        // Metoda za kompletan uspesan log in
        public void Login(string username, string password)
        {
            EnterUsername(username);
            EnterPassword(password);
            ClickLogin();
        }
    }
}

