using Microsoft.Playwright;
using Tests.Playwright.PageObjects;

namespace PlaywrightTests;

[TestClass]
public class SimpleTest : PageTest
{

       public string StartPage = "https://globoticket-frontend-dpfbe7hxa6d2bdab.westeurope-01.azurewebsites.net/";
       
        [TestMethod] 
        public void BrowseHappyPath()
        {
            var homepage = System.Environment.GetEnvironmentVariable("homepage");
            if (!string.IsNullOrWhiteSpace(homepage))
                StartPage = homepage.Trim();

            var BuyticketResult = HomePage.GetHomePage(this.Page, StartPage)
                .SelectTicket("John Egbert")
                .BuyTicket()
                .Checkout(new CustomerNico())
                .IsOrderPlaced();
            Assert.IsTrue(BuyticketResult);
        }

    public override BrowserNewContextOptions ContextOptions()
    {
        return new BrowserNewContextOptions
        {
        ViewportSize = new() { Width = 1280, Height = 720 },
        RecordVideoDir = this.TestContext.ResultsDirectory,
        RecordVideoSize = new() { Width = 1280, Height = 720 },
        IgnoreHTTPSErrors = true,
        };
    }
}
