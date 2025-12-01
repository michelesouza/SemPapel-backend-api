namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{
    public interface ITokenRepository
    {        
        Task GravarToken(string userToken, string tokenGenerate);
        Task<dynamic> ConferirToken(string user, string token);
    }
}
