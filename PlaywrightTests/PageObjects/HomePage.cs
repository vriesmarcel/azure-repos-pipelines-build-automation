using Microsoft.Playwright;
using PlaywrightTests;
using System.Xml.Linq;

namespace Tests.Playwright.PageObjects
{
    internal class HomePage
    {
        IPage testContext;
        public static HomePage GetHomePage(IPage testContext, string homepageurl)
        {
            testContext.GotoAsync(homepageurl).Wait();
            return new HomePage(testContext);
        }

        protected HomePage(IPage testContext) {

            this.testContext = testContext;
        }
        public TicketDetailPage SelectTicket(string concertName)
        {
            var element = this.testContext.GetByRole(AriaRole.Row)
                .Filter(new() { HasText = concertName });
            element.GetByRole(AriaRole.Cell, new() { Name = "PURCHASE DETAILS" }).ClickAsync().Wait();

            return new TicketDetailPage(testContext);
        }
    }
}