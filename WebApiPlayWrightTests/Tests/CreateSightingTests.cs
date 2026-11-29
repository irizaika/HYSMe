using Microsoft.Playwright;
using WebApiPlayWrightTests.Fixture;

namespace WebApiPlayWrightTests.Tests;

[NonParallelizable]
[TestFixture]
public class CreateSightingTests : AuthenticatedPageTest
{
    private const string CreateSightingUrl = "/Sightings/CreateSighting";

    [Test]
    public async Task UserCanReportSightingFromHomePage()
    {
        await Page.GotoAsync("/");
        await Expect(Page.Locator("#mainMap")).ToHaveClassAsync(new Regex("leaflet-container"));
        await Page.Locator("#mainMap .leaflet-marker-icon").First.ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = new Regex("Seen").ToString() }).ClickAsync();

        var response = await SubmitValidSightingAsync();

        Assert.That(response.Status, Is.EqualTo(200));
        await Expect(Page.GetByText("Sighting reported!")).ToBeVisibleAsync();
    }

    [Test]
    public async Task UserCanReportSightingFromPetDetailsPage()
    {
        await OpenFirstPetDetailsAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = new Regex("I have seen this pet").ToString() }).ClickAsync();

        var response = await SubmitValidSightingAsync();

        Assert.That(response.Status, Is.EqualTo(200));
        await Expect(Page).ToHaveURLAsync(new Regex("/PetDetails/Index/\\d+"));
    }

    [Test]
    public async Task InvalidSightingCoordinatesShowValidationErrors()
    {
        await OpenFirstPetDetailsAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = new Regex("I have seen this pet").ToString() }).ClickAsync();
        await Expect(Page.Locator("#createPetSightingModal")).ToBeVisibleAsync();

        await Page.FillAsync("#sightingLatitude", "91");
        await Page.FillAsync("#sightingLongitude", "24.10");

        await Page.GetByRole(AriaRole.Button, new() { Name = new Regex("Report Sighting").ToString() }).ClickAsync();

        await Expect(Page.Locator("#sightingLatitude")).ToHaveClassAsync(new Regex("is-invalid"));
        await Expect(Page.Locator("#createSightingForm [data-valmsg-for='Latitude']")).ToHaveTextAsync(
            "Latitude must be between -90 and 90.");
        await Expect(Page.Locator("#createPetSightingModal")).ToBeVisibleAsync();
    }

    private async Task OpenFirstPetDetailsAsync()
    {
        await Page.GotoAsync("/Pets");
        await Page.Locator(".pet-row").First.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/PetDetails/Index/\\d+"));
    }

    private async Task<IResponse> SubmitValidSightingAsync()
    {
        await Expect(Page.Locator("#createPetSightingModal")).ToBeVisibleAsync();
        await Page.FillAsync("#sightingLatitude", "56.95");
        await Page.FillAsync("#sightingLongitude", "24.10");
        await Page.FillAsync("#sightingComment", "Playwright sighting test");

        var responseTask = WaitForSightingResponseAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = new Regex("Report Sighting").ToString() }).ClickAsync();
        return await responseTask;
    }

    private Task<IResponse> WaitForSightingResponseAsync()
    {
        return Page.WaitForResponseAsync(response =>
            response.Url.EndsWith(CreateSightingUrl, StringComparison.OrdinalIgnoreCase) &&
            response.Request.Method == "POST");
    }
}
