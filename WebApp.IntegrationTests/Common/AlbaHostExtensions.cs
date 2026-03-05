using System.Diagnostics.CodeAnalysis;
using System.Net;
using Alba;

namespace WebApp.IntegrationTests.Common;

public static class AlbaHostExtensions
{
    public static async Task<TRes?> PostCreateAsync<TRes, TReq>(
        this IAlbaHost system,
        TReq? request,
        [StringSyntax(StringSyntaxAttribute.Uri)] string url,
        JsonStyle? jsonStyle = null)
        where TRes : class
        where TReq : class
    {
        var res = await system
            .Scenario(s =>
            {
                s.Post.Json(request, jsonStyle).ToUrl(url);
                s.StatusCodeShouldBe(HttpStatusCode.Created);
            });

        var data = await res.ReadAsJsonAsync<TRes>();

        return data;
    }
}
