using System.Security.Claims;
using AtendimentoSemPapel.WebApi.Dtos.Responses;
using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Utils.Enums;

namespace AtendimentoSemPapel.WebApi.Services.Jwt.Interfaces;
public interface IGeradorTokenJwtService
{
    string GerarToken(GeracaoTokenJwtParam geracaoToken);
    bool ValidarToken(string token);
    IEnumerable<Claim> ObterClaimsDoToken(string token);
    string ObterClaimDoToken(string token, string tipoClaim);
    TiposJwtInternoEnum ObterTipoToken(string token);
    DateTime GerarDataExpiracaoRefreshToken(string jwtTokenGerado);
    DateTime ObterDataExpiracaoJwt(string jwtTokenGerado);
    string? ObterLoginPeloJwt(string token);

    Task<GeracaoTokenJwtInternoDto?> GerarRespostaAutenticacao(DadosUsuarioDto dadosUsuarioJaResolvidos, TiposJwtInternoEnum tipoToken);


    /// <summary>
    /// Em caso de refresh token, gera um novo jwt token a partir do antigo
    /// </summary>
    /// <returns></returns>
    Task<GeracaoTokenJwtInternoDto?> RenovarToken(Guid refreshToken, string login);
}