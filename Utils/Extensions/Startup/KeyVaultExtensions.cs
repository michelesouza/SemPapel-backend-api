using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;

namespace AtendimentoSemPapel.WebApi.Utils.Extensions.Startup;

/// <summary>
/// Classe usada para criar a configuração do KeyVault. <br/>
/// Em localhost, iremos recuperar os valores do app.settings.development.json. <br/>
/// </summary>
public static class KeyVaultExtensions
{
    #region Métodos públicos

    public static void AdicionarKeyVault(
           this IConfigurationBuilder configurationBuilder,
           IConfiguration configuration,
           string environment)
    {
        if (environment == Environments.Production)
        {
            // ou pega da variável de ambiente ou do configuration
            var keyVaultName = Environment.GetEnvironmentVariable("KEY_VAULT_NOME") ??
                configuration["KEY_VAULT_NOME"];

            // ou pega da variável de ambiente ou do appsettings.json
            var minutosParaRefreshkeyVaultStr = Environment.GetEnvironmentVariable("MINUTOS_PARA_REFRESH_KEY_VAULT") ??
                configuration["MINUTOS_PARA_REFRESH_KEY_VAULT"];

            var minutosParaRefreshKeyVault = !string.IsNullOrEmpty(minutosParaRefreshkeyVaultStr) ? int.Parse(minutosParaRefreshkeyVaultStr) : 5;

            if (string.IsNullOrEmpty(keyVaultName))
            {
                throw new NullReferenceException(nameof(keyVaultName));
            }

            var kvUri = $"https://{keyVaultName}.vault.azure.net";

            configurationBuilder.AddAzureKeyVault(new Uri(kvUri), new WorkloadIdentityCredential(), new AzureKeyVaultConfigurationOptions()
            {
                ReloadInterval = TimeSpan.FromMinutes(minutosParaRefreshKeyVault)
            });
        }
    }

    #endregion
}
