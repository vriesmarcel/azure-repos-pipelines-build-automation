using Microsoft.Playwright;
using PlaywrightTests;

namespace Tests.Playwright.PageObjects
{
    internal class ShopingBasket
    {
    
        private IPage testContext;

        public ShopingBasket(IPage testContext)
        {

            this.testContext = testContext;
        }

        public CheckOutPage Checkout(CustomerNico customer)
        {
            testContext.Locator("id=Name").FillAsync(customer.name).Wait();
            testContext.Locator("id=Address").FillAsync(customer.street).Wait();
            testContext.Locator("id=Town").FillAsync(customer.town).Wait();
            testContext.Locator("id=PostalCode").FillAsync(customer.postalcode).Wait();
            testContext.Locator("id=CreditCardDate").FillAsync(customer.expdate).Wait();
            testContext.Locator("id=Email").FillAsync(customer.email).Wait();
            testContext.Locator("id=CreditCard").FillAsync(customer.cc).Wait();

            var button = testContext.GetByRole(AriaRole.Button, new() { Name = "SUBMIT ORDER" });
            button.ClickAsync().Wait();
            return new CheckOutPage(testContext);
        }
    }
}