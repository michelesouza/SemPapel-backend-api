using Microsoft.Extensions.Primitives;
using Microsoft.Net.Http.Headers;

namespace AtendimentoSemPapel.WebApi.Utils.Extensions;

public static class HttpContextExtensions
{
    #region Métodos públicos

    /// <summary>
    /// Extrai o valor do header para header que deve ser único
    /// </summary>
    /// <param name="request"></param>
    /// <param name="header"></param>
    /// <param name="valorHeader"></param>
    /// <param name="removeFromHeaderValue"></param>
    /// <returns></returns>
    public static bool TryGetSingleHeader(
        this HttpRequest request,
        string header,
        out string valorHeader,
        string? removeFromHeaderValue = null)
    {
        valorHeader = "";

        var isValid = Validar(request, header, out var hValue);
        if (!isValid)
            return false;

        valorHeader = hValue!;

        if (!string.IsNullOrEmpty(removeFromHeaderValue))
        {
            valorHeader = hValue!.Single()!.Replace(removeFromHeaderValue, "", StringComparison.InvariantCultureIgnoreCase).Trim();
        }

        return true;
    }

    public static string GetAuthorizationHeaderJwtValue(this HttpRequest request)
    {
        request.TryGetSingleHeader(HeaderNames.Authorization, out var authorizationHeaderValue, removeFromHeaderValue: "Bearer");
        return authorizationHeaderValue;
    }

    #endregion

    #region Métodos privados

    private static bool Validar(HttpRequest request, string header, out StringValues headerValue)
    {
        headerValue = "";

        if (request == null || string.IsNullOrEmpty(header))
            return false;

        var headerFound = request.Headers.TryGetValue(header, out var hValue);
        if (!headerFound)
            return false;

        headerValue = hValue;

        return true;
    }

    #endregion
}
