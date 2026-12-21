using Microsoft.Playwright;
using WebApiPlayWrightTests.Fixture;

namespace WebApiPlayWrightTests.Tests;

[TestFixture]
public class MapRenderingTests : AuthenticatedPageTest
{
    [Test]
    public async Task HomePageRendersMap()
    {
        await Page.GotoAsync("/");

        await ExpectRenderedMapAsync("#mainMap");
    }

    [Test]
    public async Task PetDetailsPageRendersMap()
    {
        await Page.GotoAsync("/Pets");
        await Page.Locator(".pet-row").First.ClickAsync();
        await Expect(Page).ToHaveURLAsync(new Regex("/PetDetails/Index/\\d+"));

        await ExpectRenderedMapAsync("#detailsMap");
    }

    private async Task ExpectRenderedMapAsync(string selector)
    {
        var map = Page.Locator(selector);

        // Verify Leaflet initialized
        await Expect(map).ToHaveClassAsync(
            new Regex("leaflet-container"));


        // Verify Leaflet has rendered tiles
        var tileCount = await map.Locator(".leaflet-tile").CountAsync();

        Assert.That(tileCount, Is.GreaterThan(1),
            $"Map {selector} should contain more than one tile.");
    }
}
