namespace AtendimentoSemPapel.WebApi.Services.Token
{
    public interface ITokenService
    {
        Task<string> TokenValidoAsync(string user);
    }
}
