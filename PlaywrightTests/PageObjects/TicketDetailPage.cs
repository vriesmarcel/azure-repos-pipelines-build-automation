using Microsoft.Playwright;
using PlaywrightTests;

namespace Tests.Playwright.PageObjects
{
    internal class TicketDetailPage
    {

        private IPage testContext;

        internal TicketDetailPage(IPage testContext)
        {

            this.testContext = testContext;
 
        }

        public ShopingBasket BuyTicket()
        {
            var element = testContext.GetByRole(AriaRole.Button, new() { Name = "PLACE ORDER" });
            element.ClickAsync().Wait();

            element = testContext.GetByRole(AriaRole.Link, new() { Name = "CHECKOUT" });
             element.ClickAsync().Wait();
            return new ShopingBasket(testContext);
        }
    }
}