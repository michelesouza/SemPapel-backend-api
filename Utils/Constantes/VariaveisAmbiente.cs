namespace AtendimentoSemPapel.WebApi.Utils.Constantes;

/// <summary>
/// Todas variáveis de ambiente compartilhadas em services podem ser declaradas aqui. <br/>
/// Elas podem ser recuperadas de várias fontes ou até mesmo desserializadas usando options pattern. <br/>
/// </summary>
public class VariaveisAmbiente
{
    #region Propriedades

    private readonly IConfiguration _configuration;

    #endregion


    #region Construtor

    public VariaveisAmbiente(
        IConfiguration configuration
    )
    {
        _configuration = configuration;
    }

    #endregion


    #region O4D 

    public string O4D_SENHA => ObterValorPelaKey("O4D_SENHA");
    public string O4D_USUARIO => ObterValorPelaKey("O4D_USUARIO");
    public string O4D_URL => ObterValorPelaKey("O4D_URL");
    public string O4D_COD_SERVICO_GERA_TOKEN => ObterValorPelaKey("O4D_COD_SERVICO_GERA_TOKEN");
    public string O4D_COD_SERVICO_GERA_SESSAO => ObterValorPelaKey("O4D_COD_SERVICO_GERA_SESSAO");
    public string ADMUSER_ID_APLICACAO => ObterValorPelaKey("ADMUSER_ID_APLICACAO");

    #endregion

    public string ID_FILIAL => ObterValorPelaKey("ID_FILIAL");
    public string HOST_API => ObterValorPelaKey("HOST_API");

    #region Azure AD

    public string AZURE_AD_CLIENT_ID => ObterValorPelaKey("AZURE_AD_CLIENT_ID");
    public string AZURE_AD_TENANT_ID => ObterValorPelaKey("AZURE_AD_TENANT_ID");

    #endregion

    #region JWT

    public string JWT_EXPIRACAO_HORAS => ObterValorPelaKey("JWT_EXPIRACAO_HORAS");
    public string JWT_CHAVE => ObterValorPelaKey("JWT_CHAVE");
    public string JWT_EXPIRACAO_REFRESH_TOKEN_HORAS => ObterValorPelaKey("JWT_EXPIRACAO_REFRESH_TOKEN_HORAS") ?? "24";

    #endregion


    public string RELATORIOOFFSETX => ObterValorPelaKey("RELATORIOOFFSETX");
    public string RELATORIOOFFSETY => ObterValorPelaKey("RELATORIOOFFSETY");
    public string RELATORIOWIDTHOFFSET => ObterValorPelaKey("RELATORIOWIDTHOFFSET");
    public string RELATORIOHEIGHTOFFSET => ObterValorPelaKey("RELATORIOHEIGHTOFFSET");

    public string IDTEMPLATEEMAIL => ObterValorPelaKey("ID_TEMPLATEEMAIL");
    public string AUT_EMAIL_CC => ObterValorPelaKey("AUT_EMAIL_CC");

    public string ENVIO_EMAIL => ObterValorPelaKey("ENVIO_EMAIL");

    public string URL_O4DCONNECT => ObterValorPelaKey("URL_O4DCONNECT");
    public string O4DCONNECT_USER => ObterValorPelaKey("O4DCONNECT_USER");
    public string O4DCONNECT_SENHA => ObterValorPelaKey("O4DCONNECT_SENHA");

    public string CLASSIFICA_MEDICINA => ObterValorPelaKey("IDCLASSIFICAMEDICINA");

    public string CLASSIFICA_ODONTO => ObterValorPelaKey("IDCLASSIFICAODONTO");
    public string ID_APLICACAO => ObterValorPelaKey("IDAPLICACAO");

    public string TOKEN_IMAGEMACAO => ObterValorPelaKey("TOKENIMAGEMACAO");


    #region Métodos públicos

    /// <summary>
    /// Dependendo do tipo de deployment ou ambiente, a variável pode estar na configuration (key Vault ou app settings) ou no ambiente
    /// </summary>
    /// <param name="nomeVariavel"></param>
    /// <returns></returns>
    public string ObterValorPelaKey(string nomeVariavel)
    {
        var valorVariavelAmbiente = Environment.GetEnvironmentVariable(nomeVariavel);

        if (string.IsNullOrEmpty(valorVariavelAmbiente))
        {
            valorVariavelAmbiente = _configuration[nomeVariavel];
        }

        return valorVariavelAmbiente ?? "";
    }

    /// <summary>
    /// Usar options pattern para deserializar o valor da variável
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="nomeVariavel"></param>
    /// <returns></returns>
    public T? ObterValorPelaKeyOption<T>(string nomeVariavel)
    {
        var valorEmConfiguracao = _configuration[nomeVariavel];
        if (!string.IsNullOrEmpty(valorEmConfiguracao))
        {
            return _configuration.GetValue<T>(nomeVariavel);
        }
        return default;
    }

    #endregion
}
