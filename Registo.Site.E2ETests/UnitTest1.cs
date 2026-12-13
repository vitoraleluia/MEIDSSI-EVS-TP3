using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;

namespace Registo.Site.E2ETests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class ExampleTest : PageTest
{
    [Test]
    public async Task HasTitle()
    {
        await Page.GotoAsync("https://playwright.dev");

        // Expect a title "to contain" a substring.
        await Expect(Page).ToHaveTitleAsync(new Regex("Playwright"));
    }

    [Test]
    public async Task GetStartedLink()
    {
        await Page.GotoAsync("https://playwright.dev");

        // Click the get started link.
        await Page.GetByRole(AriaRole.Link, new() { Name = "Get started" }).ClickAsync();

        // Expects page to have a heading with the name of Installation.
        await Expect(Page.GetByRole(AriaRole.Heading, new() { Name = "Installation" })).ToBeVisibleAsync();
    }

    [Test]
    public async Task Forum()
    {
        await Page.GotoAsync("https://forumcastelobranco.com.pt/forum.aspx");
        await Page.Locator("#btnpesquisa").ClickAsync();
        await Page.GetByRole(AriaRole.Textbox, new() { Name = "Pesquisar..." }).FillAsync("worten");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Pesquisar" }).ClickAsync();
        await Expect(Page.Locator("#initialM")).ToContainTextAsync("Para a pesquisa \"worten\" foi encontrado 1 resultado");
    }
}