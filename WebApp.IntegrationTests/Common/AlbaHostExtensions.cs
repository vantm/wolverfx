using System.Diagnostics.CodeAnalysis;
using System.Net;
using Alba;

namespace WebApp.IntegrationTests.Common;

public static class AlbaHostExtensions
{
    public static Alba.AlbaHostExtensions.ResponseExpression RESTPostJson<T>(
        this IAlbaHost system, T request, [StringSyntax(StringSyntaxAttribute.Uri)] string url,
        JsonStyle? jsonStyle = null) where T : class
    {
        return new(system, s =>
        {
            s.WriteJson(request, jsonStyle);
            s.Post.Json(request, jsonStyle).ToUrl(url);
            s.StatusCodeShouldBe(HttpStatusCode.Created);
        });
    }
}
