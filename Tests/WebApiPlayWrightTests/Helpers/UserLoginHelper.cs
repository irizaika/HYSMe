using Microsoft.Playwright;
using WebApiPlayWrightTests.Fixture;

namespace WebApiPlayWrightTests.Helpers;

public static class UserLoginHelper
{
    public static async Task<UsersLoginSession> LoginAsync(
        IBrowser browser,
        string aliceEmail,
        string bobEmail,
        string baseUrl)
    {
        var aliceContext = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = baseUrl
        });
        IBrowserContext? bobContext = null;

        try
        {
            bobContext = await browser.NewContextAsync(new BrowserNewContextOptions
            {
                BaseURL = baseUrl
            });

            var alicePage = await aliceContext.NewPageAsync();
            var bobPage = await bobContext.NewPageAsync();

            await new PlaywrightTestUser(aliceEmail).LoginAsync(alicePage);
            await new PlaywrightTestUser(bobEmail).LoginAsync(bobPage);

            return new UsersLoginSession(aliceContext, bobContext, alicePage, bobPage);
        }
        catch
        {
            await aliceContext.CloseAsync();
            if (bobContext is not null)
            {
                await bobContext.CloseAsync();
            }

            throw;
        }
    }
}

public sealed class UsersLoginSession : IAsyncDisposable
{
    internal UsersLoginSession(
        IBrowserContext aliceContext,
        IBrowserContext bobContext,
        IPage alicePage,
        IPage bobPage)
    {
        AliceContext = aliceContext;
        BobContext = bobContext;
        AlicePage = alicePage;
        BobPage = bobPage;
    }

    public IBrowserContext AliceContext { get; }
    public IBrowserContext BobContext { get; }
    public IPage AlicePage { get; }
    public IPage BobPage { get; }

    public async ValueTask DisposeAsync()
    {
        await AliceContext.CloseAsync();
        await BobContext.CloseAsync();
    }
}
