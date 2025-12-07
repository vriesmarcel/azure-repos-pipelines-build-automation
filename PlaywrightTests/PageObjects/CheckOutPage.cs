using Microsoft.Playwright;
using PlaywrightTests;

namespace Tests.Playwright.PageObjects
{
    public class CheckOutPage
    {
        private IPage testContext;

        public CheckOutPage(IPage testContext)
        {

            this.testContext = testContext;
        }

        public bool IsOrderPlaced()
        {
            return testContext.GetByRole(AriaRole.Heading, new() { Name = "Thank you for your order!" }).IsVisibleAsync().Result;
        }
    }
}