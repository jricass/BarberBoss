using System.Net;
using System.Text.Json;
using CommonTestUtilities.Requests;
using Shouldly;
using WebApi.Test.InlineData;

namespace WebApi.Test.Billings.Register;

public class RegisterBillingTest : BarberBossClassFixure
{
    private const string METHOD = "api/Billing";
    private readonly string _token;

    public RegisterBillingTest(CustomWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
    {
        _token = webApplicationFactory.User_Admin.GetToken();
    }

    [Fact]
    public async Task Success()
    {
        var request = RequestBillingJsonBuilder.Build();

        var result = await DoPost(requestUri: METHOD, request: request, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.Created);

        var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        response.RootElement.GetProperty("title").GetString().ShouldBe(request.Title);
    }

    [Theory]
    [ClassData(typeof(CultureInlineDataTest))]
    public async Task Error_Title_Empty(string culture)
    {
        var request = RequestBillingJsonBuilder.Build();
        request.Title = string.Empty;

        var result = await DoPost(requestUri: METHOD, request: request, culture: culture, token: _token);

        result.StatusCode.ShouldBe(HttpStatusCode.BadRequest);

        var body = await result.Content.ReadAsStreamAsync();

        var response = await JsonDocument.ParseAsync(body);

        var errors = response.RootElement.GetProperty("errorMessages").EnumerateArray();

        // var expectedMessage = ResourceErrorMessages.ResourceMenager.GetString("NAME_EMPTY", new CultureInfo(cultureInfo));

        errors.Count().ShouldBe(1);
        errors.Any(error => error.GetString()!.Equals("The title cannot be empty.")).ShouldBeTrue();
        // errors.Any(error => error.GetString()!.Equals(expectedMessage)).ShouldBeTrue();
    }
}