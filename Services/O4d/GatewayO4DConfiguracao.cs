namespace AtendimentoSemPapel.WebApi.Services.O4d;

public class GatewayO4DConfiguracao
{
    public string Usuario { get; set; } = "";
    public string Senha { get; set; } = "";
    public string UrlExecutarServico { get; set; } = "";
    public string CodigoServicoGerarToken { get; set; } = "";
    public string CodigoServicoGerarSessao { get; set; } = "";

    internal void Validar()
    {
        if (string.IsNullOrWhiteSpace(Usuario))
            throw new TypeInitializationException(GetType().Name, new Exception("É necessário informar o usuário."));

        if (string.IsNullOrWhiteSpace(Senha))
            throw new TypeInitializationException(GetType().Name, new Exception("É necessário informar a senha."));

        if (string.IsNullOrWhiteSpace(UrlExecutarServico))
            throw new TypeInitializationException(GetType().Name, new Exception("É necessário informar a URL do serviço de geração de token e sessão."));

        if (string.IsNullOrWhiteSpace(CodigoServicoGerarToken))
            throw new TypeInitializationException(GetType().Name, new Exception("É necessário informar o identificador do serviço de geração de token."));
    }
}
