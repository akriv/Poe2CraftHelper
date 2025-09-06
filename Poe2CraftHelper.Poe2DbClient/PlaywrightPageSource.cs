using Poe2CraftHelper.Poe2DbClient.Abstraction;
using Microsoft.Playwright;

namespace Poe2CraftHelper.Poe2DbClient;
public sealed class PlaywrightPageSource(IPlaywright playwright, IBrowser browser) : IPageSource, IAsyncDisposable
{
    public static async Task<PlaywrightPageSource> CreateAsync(bool headless = true)
    {
        var pw = await Playwright.CreateAsync();
        var browser = await pw.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = headless });
        return new PlaywrightPageSource(pw, browser);
    }

    public async Task<string> EvaluatePageVariableAsyc(string url, string variableName)
    {
        var page = await browser.NewPageAsync();
        await page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        var obj = await page.EvaluateAsync<object>($"() => {variableName}");
        var json = System.Text.Json.JsonSerializer.Serialize(obj);
        await page.CloseAsync();
        return json;
    }

    public async Task<string?> GetPageTextAsync(string url)
    {
        var page = await browser.NewPageAsync();
        await page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        var text = await page.EvaluateAsync<string>("() => document.body?.innerText ?? ''");
        await page.CloseAsync();
        return text;
    }

    public async ValueTask DisposeAsync()
    {
        await browser.CloseAsync();
        playwright.Dispose();
    }
}
