using System.Text.Json;

namespace AtendimentoSemPapel.WebApi.Utils.Extensions;

public  static class StringExtensions
{
    #region Métodos públicos

    public static T? TryDesserialize<T>(this string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return default;

        try
        {
            return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            });
        }
        catch
        {
            return default;
        }
    }

    #endregion
}
