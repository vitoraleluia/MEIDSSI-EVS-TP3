using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Registo.Site.E2ETests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class RegistrationTests : PageTest
{
    private ILocator Form => Page.Locator("form#registration");
    private ILocator Feedback => Form.Locator("[data-registration-feedback]");

    [SetUp]
    public async Task OpenRegistrationForm()
    {
        var baseUrl = "http://localhost:5145";

        await Page.GotoAsync(baseUrl);
    }

    [Test]
    public async Task CT1()
    {
        await SubmitForm("Vitor", "Aleluia", "vitor@gmail.com", "252621611", "Particular");

        await Expect(Feedback).ToHaveTextAsync("OK");
    }

    private async Task SubmitForm(string? firstName, string? lastName, string? email, string? nif, string? entityType)
    {
        await Form.Locator("input[name='FirstName']").FillAsync(firstName ?? string.Empty);
        await Form.Locator("input[name='LastName']").FillAsync(lastName ?? string.Empty);
        await Form.Locator("input[name='Email']").FillAsync(email ?? string.Empty);
        await Form.Locator("input[name='Nif']").FillAsync(nif ?? string.Empty);
        await Form.Locator("select[name='EntityType']").SelectOptionAsync(entityType ?? string.Empty);

        await Form.Locator("button[type='submit']").ClickAsync();
    }

    [Test]
    public async Task CT2()
    {
        await SubmitForm("Rui", "Mel", "r@m.pt", "100000000", "Outros");

        await Expect(Feedback).ToHaveTextAsync("Dados Inválidos");
    }

    [Test]
    public async Task CT3()
    {
        await SubmitForm("Ambrósiosiosios", "Bartolomeusssss", "ambro@bartolomeu.com", "999999999", "Empresa");

        await Expect(Feedback).ToHaveTextAsync("Dados Inválidos");
    }

    [Test]
    public async Task CT4()
    {
        // Simular opção fora do dropdown/select
        await Form.Locator("select[name='EntityType']").EvaluateAsync("select => select.add(new Option('ASD', 'ASD'))");

        await SubmitForm("E!", "S4", "e!sa", "1", "ASD");

        await Expect(Feedback).ToHaveTextAsync("Dados Inválidos");
    }

    [Test]
    public async Task CT5()
    {
        await SubmitForm("123456789123456", "123456789123456", "asdasdasdasdasdasdasdasdasdasd@@@asd", "1000.000.000", null);

        await Expect(Feedback).ToHaveTextAsync("Dados Inválidos");
    }

    [Test]
    public async Task CT6()
    {
        await SubmitForm(null, null, null, null, null);

        await Expect(Feedback).ToHaveTextAsync("Dados Inválidos");
    }

    [Test]
    public async Task CT7()
    {
        await SubmitForm("E!", "S4", "e!sa", "99.9999.999", "Outros");

        await Expect(Feedback).ToHaveTextAsync("Dados Inválidos");
    }

    [Test]
    public async Task CT8()
    {
        await SubmitForm("Rui", "Mel", "rui@mel.pt", "504152980", "Empresa");

        await Expect(Feedback).ToHaveTextAsync("OK");
    }

    [Test]
    public async Task CT9()
    {
        await SubmitForm("Luis", "Vieira", "luis.vieira@slb.pt", "720005302", "Outros");

        await Expect(Feedback).ToHaveTextAsync("OK");
    }

    [Test]
    public async Task CT10()
    {
        await SubmitForm("Luis", "Vieira", "luis.vieira@slb.pt", "252621611", "Empresa");

        await Expect(Feedback).ToHaveTextAsync("NIF não compatível com o tipo de entidade");
    }
}
