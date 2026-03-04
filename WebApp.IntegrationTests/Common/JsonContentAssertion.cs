using System.Text.Json;
using Alba;

namespace WebApp.IntegrationTests.Common;

public static class JsonContentAssertion
{
    public static JsonContentAssertion<T> Create<T>(Action<T?> action) => new(action);
}

public sealed class JsonContentAssertion<T>(Action<T?> assertAction) : IScenarioAssertion
{
    public void Assert(Scenario scenario, AssertionContext context)
    {
        var body = context.ReadBodyAsString();

        if (string.IsNullOrWhiteSpace(body))
        {
            context.AddFailure("Response content must not be null or empty");
            return;
        }

        T? obj;

        try
        {
            obj = JsonSerializer.Deserialize<T>(body, _defaultJsonSerializerOptions);
        }
        catch (JsonException ex)
        {
            context.AddFailure($"The JSON is invalid. Error: {ex.Message}");
            return;
        }

        assertAction.Invoke(obj);
    }

    private static readonly JsonSerializerOptions _defaultJsonSerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
    };
}