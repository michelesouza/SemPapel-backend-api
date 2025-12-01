using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class TokenRepository : ITokenRepository
    {
        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        public TokenRepository(IO4dGatewayOptionsFactory o4DGatewayOptionsFactory)
        {
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;

        }


        public async Task GravarToken(string user, string token)
        {
            await _o4dGatewaytFactory.Executar<dynamic>("SASSA000722",
                new Dictionary<string, object> {
                    { "Patient", user} ,
                    {"Token",  token },
                    {"Created", DateTime.Now}
                }
            );
        }
        public async Task<dynamic> ConferirToken(string user, string token)
        {
           return await _o4dGatewaytFactory.Executar<dynamic>("SASSA000724",
                new Dictionary<string, object> {
                    { "User", user} ,
                    {"Token",  token }
                }
            );
        }
    }
}
