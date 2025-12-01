using AtendimentoSemPapel.WebApi.Services.Jwt.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;
using Microsoft.IdentityModel.Logging;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Protocols;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;

namespace AtendimentoSemPapel.WebApi.Services.Jwt
{
    public class AzureADJwtLoginService : IAzureADJwtLoginService
    {
        #region Propriedades

        private readonly IDefaultAppLogger _logger;
        private readonly VariaveisAmbiente _variaveisAmbiente;
        private readonly IRequisicaoAtual _requisicaoAtual;

        #endregion


        #region Construtores

        public AzureADJwtLoginService(
            IDefaultAppLogger appLog,
            VariaveisAmbiente variaveisAmbiente,
            IRequisicaoAtual requisicaoAtual)
        {
            _logger = appLog;
            _variaveisAmbiente = variaveisAmbiente;
            _requisicaoAtual = requisicaoAtual;
        }

        #endregion


        #region Métodos públicos

        public async Task<ResultadoValidacaoTokenJwtAd> ValidarAccessToken(string tokenIdEnviadoPelaUIGeradoViaMsalJs)
        {
            var jwtToken = tokenIdEnviadoPelaUIGeradoViaMsalJs;
            if (string.IsNullOrWhiteSpace(jwtToken))
                return new ResultadoValidacaoTokenJwtAd(false, null, null);

            var clientID = _variaveisAmbiente.AZURE_AD_CLIENT_ID;

            var tenantid = _variaveisAmbiente.AZURE_AD_TENANT_ID;

            var scope = $"api://{clientID}/.default";
            var audience = scope.Replace("/.default", "");
            var tenantName = $"{tenantid}.onmicrosoft.com";
            var instance = "https://login.microsoftonline.com/{0}";
            var authority = string.Format(CultureInfo.InvariantCulture, instance, tenantid);
            var validIssuers = GetIssuersValidos(tenantName, tenantid!);

            IdentityModelEventSource.ShowPII = true;

            ConfigurationManager<OpenIdConnectConfiguration> configManager =
                new(
                    $"{authority}/.well-known/openid-configuration",
                    new OpenIdConnectConfigurationRetriever());
            OpenIdConnectConfiguration config = await configManager.GetConfigurationAsync();

            var tokenValidator = new JwtSecurityTokenHandler();

            // Initialize the token validation parameters
            var validationParameters = new TokenValidationParameters()
            {
                ValidateAudience = true,
                ValidAudiences = new[] { audience, clientID },
                // Support Azure AD V1 and V2 endpoints.
                ValidIssuers = validIssuers,
                IssuerSigningKeys = config.SigningKeys
            };

            try
            {
                _ = tokenValidator.ValidateToken(jwtToken, validationParameters, out SecurityToken securityToken);

                // Se chegou até aqui, o token é válido

                return ExtrairRetornoComClaimsDeLoginNaOmint(jwtToken);
            }
            catch (Exception ex)
            {
                _logger.Error("Token invalido {@jwt}", ex, new
                {
                    jwtToken,
                    validationParameters,
                });
            }
            return new ResultadoValidacaoTokenJwtAd(false, null, null);
        }

        #endregion


        #region Métodos privados

        private static List<string> GetIssuersValidos(string tenantName, string tenantId)
        {
            return new List<string>()
                {
                    $"https://login.microsoftonline.com/{tenantName}/",
                    $"https://login.microsoftonline.com/{tenantName}/v2.0",
                    $"https://login.microsoftonline.com/{tenantId}/",
                    $"https://login.microsoftonline.com/{tenantId}/v2.0",
                    $"https://login.windows.net/{tenantName}/",
                    $"https://login.microsoft.com/{tenantName}/",
                    $"https://sts.windows.net/{tenantId}/"
                };
        }

        /// <summary>
        /// Como o token JWT á um token do AD da Omint, tem que ter as claims de login e email para poder logar o usuário
        /// </summary>
        /// <param name="jwtToken"></param>
        /// <returns></returns>
        private ResultadoValidacaoTokenJwtAd ExtrairRetornoComClaimsDeLoginNaOmint(string jwtToken)
        {
            // extrai as claims do token para recuperar email e login da Omint
            var jwtSecHandler = new JwtSecurityToken(jwtToken);
            var claimEmail = jwtSecHandler.Claims.FirstOrDefault(c => c.Type == "email");
            var claimPrefferedUsername = jwtSecHandler.Claims.FirstOrDefault(c => c.Type == "preferred_username");
            var claimUniqueName = jwtSecHandler.Claims.FirstOrDefault(c => c.Type == "unique_name");
            var claimName = jwtSecHandler.Claims.FirstOrDefault(c => c.Type == "name");

            // logar os dados do usuário para diagnóstico
            _logger.Info("[AzureADJwtLoginService] - claims usuario: @{Dados}", new
            {
                claimEmail = claimEmail?.Value,
                claimPrefferedUsername = claimPrefferedUsername?.Value,
                claimUniqueName = claimUniqueName?.Value,
                claimName = claimName?.Value
            });

            // tenta pegar o email do usuário para usar como login, se não tiver, tenta pegar o preferred username
            if (string.IsNullOrEmpty(claimEmail?.Value) && string.IsNullOrEmpty(claimPrefferedUsername?.Value))
            {
                _requisicaoAtual.SetErro(CodigosErros.TOKEN_JWT_SEM_CLAIM_EMAIL);
                _logger.Error(new Exception($"[AzureADJwtLoginService] - token JWT não tem claim email - {jwtToken}"), "Erro");
                return new ResultadoValidacaoTokenJwtAd(false, null, null);
            }

            // recupera o email de uma das claims
            var login = claimEmail?.Value ?? claimPrefferedUsername?.Value;
            var emailNasClaims = claimEmail?.Value ?? claimPrefferedUsername?.Value;

            // o login tem que ser um email válido após isso, senão não tem como identificar o usuário
            if (login?.ToLower()?.Contains("@omint.com") != true)
            {
                // validar se prefered username é um email válido da Omint
                if (claimPrefferedUsername?.Value?.ToLower()?.Contains("@omint.com") == true)
                    login = claimPrefferedUsername.Value;
                else
                {
                    _requisicaoAtual.SetErro(CodigosErros.NAO_FOI_POSSIVEL_EXTRAIR_EMAIL_USUARIO_JWT);
                    _logger.Error(new Exception($"[AzureADJwtLoginService] - login não é um email @omint.com.br - {jwtToken}"), "Erro");
                    return new ResultadoValidacaoTokenJwtAd(false, null, null);
                }
            }

            // já que foi validado que é email da Omint, remove o @omint, pois AdmUser atua com o login sem o @omint
            var index = login.IndexOf("@", StringComparison.InvariantCulture);
            login = login[..index];

            return new ResultadoValidacaoTokenJwtAd(true, emailNasClaims, login);
        }

        private void LogErro(string mensagem)
        {
            _logger.Error(new Exception(mensagem), mensagem);
        }

        #endregion
    }
}
