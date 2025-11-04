using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarcelAssessment.Pages;

namespace WarcelAssessment.Tests
{
    [TestFixture]
    [TestFixture]
    public class InventoryPageTest
    {
        private IWebDriver driver;
        private InventoryPage inventoryPage;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();

            // Login
            driver.Navigate().GoToUrl("https://qa-challenge.codesubmit.io/");
            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
            driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
            driver.FindElement(By.Id("login-button")).Click();

            inventoryPage = new InventoryPage(driver);
            Assert.IsTrue(inventoryPage.IsLoaded(), "Inventory page should load after login.");


        }



        [Test]
        public void AddAndRemoveItems_ShouldUpdateCartCountCorrectly()
        {
            // Initially there is no badge
            Assert.IsFalse(inventoryPage.CartBadgeExists(), "Cart badge should not exist initially");
            Assert.AreEqual("0", inventoryPage.GetCartCount(), "Cart count should be 0 initially");

            // Add first item → badge appears with '1'
            inventoryPage.AddBackpackToCart();
            Assert.IsTrue(inventoryPage.CartBadgeExists(), "Cart badge should appear after adding first item");
            Assert.AreEqual("1", inventoryPage.GetCartCount(), "Cart count should be 1 after adding first item");

            // Add another item → count should become '2'
            inventoryPage.AddBikeLightToCart();
            Assert.AreEqual("2", inventoryPage.GetCartCount(), "Cart count should be 2 after adding second item");

            // Remove one item → count should become '1'
            inventoryPage.RemoveBackpackFromCart();
            Assert.AreEqual("1", inventoryPage.GetCartCount(), "Cart count should be 1 after removing one item");
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                try
                {
                    driver.Manage().Cookies.DeleteAllCookies();
                    driver.Quit();
                }
                finally
                {
                    driver.Dispose();
                    driver = null;
                }
            }
        }
    }
}

