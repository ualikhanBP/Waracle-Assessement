using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarcelAssessment.Pages
{
    public class InventoryPage
    {
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public InventoryPage(IWebDriver driver)
        {
            _driver = driver;
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(5));
        }

        // Locators
        private By CartBadge => By.ClassName("shopping_cart_badge");
        private By AddBackpackButton => By.Id("add-to-cart-sauce-labs-backpack");
        private By RemoveBackpackButton => By.Id("remove-sauce-labs-backpack");
        private By AddBikeLightButton => By.Id("add-to-cart-sauce-labs-bike-light");
        private By RemoveBikeLightButton => By.Id("remove-sauce-labs-bike-light");

        // Page Load 
        public bool IsLoaded()
        {
            try
            {
                var title = _driver.FindElement(By.ClassName("title"));
                return _driver.Url.Contains("inventory") && title.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        // Page Actions
        public void AddBackpackToCart()
        {
            _driver.FindElement(AddBackpackButton).Click();
            WaitForCartBadgeToAppearWithCount("1");
        }

        public void AddBikeLightToCart()
        {
            _driver.FindElement(AddBikeLightButton).Click();
            WaitForCartCountToBe("2");
        }

        public void RemoveBackpackFromCart()
        {
            _driver.FindElement(RemoveBackpackButton).Click();
            WaitForCartCountToBe("1");
        }

        // Cart Badge Helpers 
        public bool CartBadgeExists()
        {
            return _driver.FindElements(CartBadge).Count > 0;
        }

        public string GetCartCount()
        {
            if (!CartBadgeExists())
                return "0";

            return _driver.FindElement(CartBadge).Text;
        }

        public void GoToCart()
        {
            _driver.FindElement(By.ClassName("shopping_cart_link")).Click();
        }

        // Wait 
        private void WaitForCartBadgeToAppearWithCount(string expectedCount)
        {
            _wait.Until(driver =>
            {
                var badges = driver.FindElements(CartBadge);
                return badges.Count > 0 && badges[0].Text == expectedCount;
            });
        }

        private void WaitForCartCountToBe(string expectedCount)
        {
            _wait.Until(driver =>
            {
                var badges = driver.FindElements(CartBadge);
                return badges.Count > 0 && badges[0].Text == expectedCount;
            });
        }
    }

}