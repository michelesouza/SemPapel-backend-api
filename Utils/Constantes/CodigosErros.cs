namespace AtendimentoSemPapel.WebApi.Utils.Constantes;

public class CodigosErros
{
    public const string ERRO_INTERNO = "ERRO_INTERNO";
    public const string ERROS_VALIDACAO = "Erros de validação";
    public const string DADOS_INVALIDOS_PARA_AUTENTICACAO = "Dados inválidos para autenticação";
    public const string USUARIO_NAO_TEM_PERMISSAO_PARA_ACESSAR_ROTA = "Usuário não tem permissão para acessar essa rota";
    public const string ERRO_AO_GERAR_TOKEN = "Erro ao gerar token";
    public const string USUARIO_NAO_ENCONTRADO = "Usuário não encontrado";

    public const string REFRESH_TOKEN_NAO_INFORMADO = "Refresh token não informado";
    public const string REFRESH_TOKEN_NAO_ENCONTRADO = "Refresh token não encontrado";

    public const string USUARIO_NAO_E_DO_AD = "Usuário não é do AD. Essa rota só pode ser acessada por usuários do AD";
    public const string TOKEN_AD_RECEBIDO_INVALIDO = "Token JWT do AD recebido é inválido";
    public const string TOKEN_JWT_SEM_CLAIM_EMAIL = "Token JWT do AD recebido não tem claim email";
    public const string NAO_FOI_POSSIVEL_EXTRAIR_EMAIL_USUARIO_JWT = "Não foi possível extrair o email do usuário do token JWT do AD recebido";


}
