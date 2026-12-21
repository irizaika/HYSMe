
using Microsoft.Playwright;

namespace WebApiPlayWrightTests.Helpers;

public static class PetTestHelper
{
    public static async Task<int> CreatePetReportAsync(IPage page, string petName)
    {
        petName = $"{petName}-{Guid.NewGuid():N}";

        await page.GotoAsync("/");
        await page.GetByRole(
            AriaRole.Button,
            new() { Name = "+ Report Lost" }).ClickAsync();

        await page.FillAsync("#petName", petName);
        await page.FillAsync("#petType", "Dog");
        await page.FillAsync("#petDescription", $"Report created for {petName}");
        await page.FillAsync("#petLatitude", "56.95");
        await page.FillAsync("#petLongitude", "24.10");

        await page.GetByRole(
            AriaRole.Button,
            new() { Name = "Add" }).ClickAsync();

        await Assertions.Expect(page.GetByText("Pet created!"))
            .ToBeVisibleAsync();

        await page.GotoAsync(
            $"/Pets?search={Uri.EscapeDataString(petName)}");

        var petRow = page.Locator(".pet-row")
            .Filter(new() { HasText = petName });

        await Assertions.Expect(petRow).ToBeVisibleAsync();

        await petRow.ClickAsync();
        await page.WaitForURLAsync(
            new Regex(".*/PetDetails/Index/\\d+"));

        var match = Regex.Match(
            new Uri(page.Url).AbsolutePath,
            @"/PetDetails/Index/(?<id>\d+)$");

        Assert.That(match.Success, Is.True);

        return int.Parse(match.Groups["id"].Value);
    }
}
