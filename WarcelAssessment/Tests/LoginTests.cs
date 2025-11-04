using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OpenQA.Selenium.Support.UI; 
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.Extensions;
using System.Threading.Tasks;
using WarcelAssessment.Pages;
using WarcelAssessment.Utils;


namespace WarcelAssessment.Tests
{

    [TestFixture]
    public class LoginTests : TestBase
    {
        [SetUp]
        public void BeforeEachTest()
        {
            LoggerUtility.Info($"Starting test: {TestContext.CurrentContext.Test.Name}");
        }

        [TearDown]
        public void AfterEachTest()
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var result = TestContext.CurrentContext.Result.Outcome.Status;
            var message = TestContext.CurrentContext.Result.Message;

            if (result == NUnit.Framework.Interfaces.TestStatus.Failed)
            {
                LoggerUtility.Error($"Test '{testName}' failed: {message}");

                try
                {
                    // Take screenshot for debugging
                    var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                    string path = $"Logs/Screenshots/{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
                    System.IO.Directory.CreateDirectory("Logs/Screenshots");
                    //screenshot.SaveAsFile(path, ScreenshotImageFormat.Png);
                    //screenshot.SaveAsFile(path, OpenQA.Selenium.ScreenshotImageFormat.Png);
                    screenshot.SaveAsFile(path);


                    LoggerUtility.Info($" Screenshot saved at: {path}");
                }
                catch (Exception ex)
                {
                    LoggerUtility.Error("Failed to capture screenshot", ex);
                }
            }
            else
            {
                LoggerUtility.Info($"Test '{testName}' passed.");
            }
        }

        [Test]
        public void StandardUser_ShouldLoginSuccessfully()
        {
            try
            {
                var loginPage = new LoginPage(driver);
                loginPage.Login("standard_user", "secret_sauce");

                var inventoryPage = new InventoryPage(driver);
                Assert.IsTrue(inventoryPage.IsLoaded(), "Inventory page should load for standard_user.");
            }
            catch (Exception ex)
            {
                LoggerUtility.Error("Error in StandardUser_ShouldLoginSuccessfully", ex);
                throw;
            }
        }

        [Test]
        public void LockedOutUser_ShouldShowError()
        {
            try
            {
                var loginPage = new LoginPage(driver);
                loginPage.Login("locked_out_user", "secret_sauce");

                Assert.IsTrue(loginPage.GetErrorMessage().Contains("locked out"));
            }
            catch (Exception ex)
            {
                LoggerUtility.Error("Error in LockedOutUser_ShouldShowError", ex);
                throw;
            }
        }

        [Test]
        public void ProblemUser_ShouldHaveBrokenImages()
        {
            try
            {
                var loginPage = new LoginPage(driver);
                loginPage.Login("problem_user", "secret_sauce");

                var images = driver.FindElements(By.TagName("img"));
                bool anyBroken = false;

                foreach (var img in images)
                {
                    var js = (bool)((IJavaScriptExecutor)driver)
                        .ExecuteScript("return arguments[0].naturalWidth == 0", img);
                    if (js) anyBroken = true;
                }

                Assert.IsTrue(anyBroken, "Problem user should have broken images.");
            }
            catch (Exception ex)
            {
                LoggerUtility.Error("Error in ProblemUser_ShouldHaveBrokenImages", ex);
                throw;
            }
        }

        [Test]
        public void PerformanceGlitchUser_ShouldLoadEventually()
        {
            try
            {
                var loginPage = new LoginPage(driver);
                loginPage.Login("performance_glitch_user", "secret_sauce");

                var inventoryPage = new InventoryPage(driver);
                Assert.IsTrue(inventoryPage.IsLoaded(), "Page should load eventually for performance glitch user.");
            }
            catch (Exception ex)
            {
                LoggerUtility.Error("Error in PerformanceGlitchUser_ShouldLoadEventually", ex);
                throw;
            }
        }
    }

}
