namespace AtendimentoSemPapel.WebApi.Services.Jwt.Interfaces
{
    public interface IAzureADJwtLoginService
    {
        Task<ResultadoValidacaoTokenJwtAd> ValidarAccessToken(string tokenIdEnviadoPelaUIGeradoViaMsalJs);
    }
}
