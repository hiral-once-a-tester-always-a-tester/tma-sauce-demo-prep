
using OpenQA.Selenium;

namespace TMA.TestAnalyst.Stage2.Pages
{
    // =====================================================================
    // EXTENSION TASK
    // ---------------------------------------------------------------------
    // This page object is an intentional stub. Implement the three methods
    // so the "Complete a purchase" scenario in Checkout.feature passes.
    //
    // Useful SauceDemo locators (data-test attributes are stable):
    //   First name    [data-test='firstName']
    //   Last name     [data-test='lastName']
    //   Postal code   [data-test='postalCode']
    //   Continue      [data-test='continue']    (this control is an <input>)
    //   Finish        [data-test='finish']
    //   Confirmation  [data-test='complete-header']   -> "Thank you for your order!"
    // =====================================================================
    public class CheckoutPage : BasePage
    {
        public CheckoutPage(IWebDriver driver) : base(driver) { }
            private static readonly By FirstName      = By.CssSelector("[data-test='firstName']");
            private static readonly By LastName       = By.CssSelector("[data-test='lastName']");
            private static readonly By PostalCode     = By.CssSelector("[data-test='postalCode']");
            private static readonly By ContinueButton = By.CssSelector("[data-test='continue']");
            private static readonly By FinishButton   = By.CssSelector("[data-test='finish']");
            private static readonly By Confirmation   = By.CssSelector("[data-test='complete-header']");

            public void EnterCustomerInformation(string firstName, string lastName, string postalCode)
            {
                EnterText(FirstName, firstName);
                EnterText(LastName, lastName);
                EnterText(PostalCode, postalCode);
                Click(ContinueButton);
            }

            public void Finish() => Click(FinishButton);

            public string GetConfirmationMessage() => WaitUntilVisible(Confirmation).Text;

        
    }
}
