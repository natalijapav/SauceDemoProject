using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestProject1
{
    internal class Report2

    {
        private IWebDriver driver;
        private ExtentReports extent;
        private ExtentTest test;

        [OneTimeSetUp]
        public void SetupReport()
        {
            //initialize ExtentReports 
            var htmlReporter = new ExtentSparkReporter("TestReport2.html");
            extent = new ExtendReports();
            extent.AttachReporter(htmlReporter);
        }
        [SetUp]
        public void SetUp()
        {
            // start a new test in the repotrt
            test = extent.CreateTest(TestContext.CurrentContext.Test.Name);
            driver = new ChromeDriver();

        }

        [Test]
        public void Test()
        {
            try
            {
                //tests steps
                driver.Navigate().GoToUrl("https://www.wikipedia.com");
                Assert.That(driver.Title.Contains("Wikipedia"), "Title does not contain 'Wikipedia'");
                //report log success assertation
                test.Pass("Wikipedia home page loaded with correct name");

            }
            catch (Exception ex)
            {
                //report log failure of assertation
                test.Fail($"Test failed:{ex.Message}");
                throw;

            }
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Dispose();
            }

            //Log the test outcome
            var status = TestContext.CurrentContext.Result.Outcome.Status;
            if (status == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                test.Fail("Test failed!");
            }
            else if (status == NUnit.Framework.Interfaces.TestStatus.Passed)
            {

                test.Pass("Test passed!!!");
            }

        }

        [OneTimeTearDown]
        public void TeardownReport()
        {
            //Finalize the report
            extent.Flush();

        }


    }
}
