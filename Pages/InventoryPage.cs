using System.Threading;
using OpenQA.Selenium;

namespace TMA.TestAnalyst.Stage2.Pages
{
    public class InventoryPage : BasePage
    {
        private static readonly By InventoryContainer = By.Id("inventory_container");
        private static readonly By CartBadge = By.CssSelector(".shopping_cart_badge");
        private static readonly By CartLink = By.CssSelector(".shopping_cart_link");
       //removed the misleading line with typo in backpack, it was not needed and could cause confusion
        public InventoryPage(IWebDriver driver) : base(driver) { }

        
            public void WaitUntilLoaded() => WaitUntilVisible(InventoryContainer);
        //changed the fixed sleep to a proper wait for the inventory container to be visible, ensuring the page is loaded before proceeding.
        
        public bool IsLoaded() => Driver.FindElements(InventoryContainer).Count > 0;

        public void AddProductToCart(string productName)
{
    // SauceDemo buttons expose a stable data-test id derived from the name,
    // e.g. "Sauce Labs Backpack" -> "add-to-cart-sauce-labs-backpack".
    var slug = productName.ToLower().Replace(" ", "-");
    Click(By.CssSelector($"[data-test='add-to-cart-{slug}']"));
}


        public string GetCartBadgeText() => WaitUntilVisible(CartBadge).Text;

        public void OpenCart() => Click(CartLink);
    }
}
