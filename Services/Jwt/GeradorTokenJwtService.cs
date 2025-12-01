using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AtendimentoSemPapel.WebApi.Dtos.Responses;
using AtendimentoSemPapel.WebApi.Services.Jwt.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Enums;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;
using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Services.Criptografia.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.DefaultCache.Interfaces;


namespace AtendimentoSemPapel.WebApi.Services.Jwt;

public class GeradorTokenJwtService : IGeradorTokenJwtService
{
    #region Propriedades

    private readonly VariaveisAmbiente _variaveisAmbiente;
    private readonly IDefaultAppLogger _logger;
    private readonly IRequisicaoAtual _requisicaoAtual;
    private readonly ICriptografiaService _criptografiaService;
    private readonly IDefaultAppCache _cache;

    #endregion

    #region Construtor

    public GeradorTokenJwtService(
        VariaveisAmbiente variaveisAmbiente,
        IDefaultAppLogger defaultAppLogger,
        IRequisicaoAtual requisicaoAtual,
        ICriptografiaService criptografiaService
        , IDefaultAppCache cache
    )
    {
        _variaveisAmbiente = variaveisAmbiente;
        _logger = defaultAppLogger;
        _requisicaoAtual = requisicaoAtual;
        _criptografiaService = criptografiaService;
        _cache = cache;
    }

    #endregion

    #region Métodos públicos

    public string GerarToken(GeracaoTokenJwtParam geracaoToken)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var claims = new Claim[]
               {
                    new Claim(ClaimTypes.Name, geracaoToken.NomeCompletoDoUsuario),
                    new Claim(ClaimTypes.Email, geracaoToken.Email),
                    new Claim(ClaimsDoJwtInterno.ID_USUARIO, geracaoToken.IdUsuario),
                    new Claim(ClaimsDoJwtInterno.LOGIN_USUARIO, geracaoToken.LoginUsuario),
                    new Claim(ClaimsDoJwtInterno.TIPO_TOKEN, geracaoToken.TipoToken.ToString()),
                    new Claim(ClaimsDoJwtInterno.NOME_USUARIO, geracaoToken.NomeCompletoDoUsuario),
                    new Claim(ClaimsDoJwtInterno.EMAIL_USUARIO, geracaoToken.Email),
                    new Claim(ClaimsDoJwtInterno.USUARIO_IA, geracaoToken.IdUsuario?? string.Empty)
               };

        // se tem url usada para login, então adiciona a claim de url, mas, criptografada
        if (!string.IsNullOrEmpty(geracaoToken.QuerystringUsadaNaGeracaoDoToken))
        {
            var urlCriptografada = _criptografiaService.Criptografar(geracaoToken.QuerystringUsadaNaGeracaoDoToken);
            claims = claims.Append(new(ClaimsDoJwtInterno.URL_USADA_PARA_LOGIN, urlCriptografada)).ToArray();
        }

        if (!string.IsNullOrEmpty(geracaoToken.TokenIA))
        {
            var tokenIaCriptografado = _criptografiaService.Criptografar(geracaoToken.TokenIA);
            claims = claims.Append(new(ClaimsDoJwtInterno.TOKEN_IA, tokenIaCriptografado)).ToArray();
        }

        var token = AssinarToken(tokenHandler, claims);

        if (string.IsNullOrEmpty(token))
        {
            _requisicaoAtual.SetErro(CodigosErros.ERRO_AO_GERAR_TOKEN);
            return "";
        }

        _logger.Info($"Token gerado para o usuário {geracaoToken.NomeCompletoDoUsuario} com o e-mail {geracaoToken.Email}.");

        return token;
    }

    public bool ValidarToken(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var chave = Encoding.ASCII.GetBytes(_variaveisAmbiente.JWT_CHAVE!);

        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(chave),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            return true;
        }
        catch (Exception ex)
        {
            _logger.Error(ex, $"Erro ao validar token: {ex.Message}");
            return false;
        }
    }

    public IEnumerable<Claim> ObterClaimsDoToken(string token)
    {
        var tokenEhValido = ValidarToken(token);
        if (!tokenEhValido)
            return new List<Claim>();

        var tokenHandler = new JwtSecurityTokenHandler();
        return tokenHandler.ReadJwtToken(token).Claims;
    }

    public string ObterClaimDoToken(string token, string tipoClaim)
    {
        var claims = ObterClaimsDoToken(token);
        return claims.FirstOrDefault(x => x.Type == tipoClaim)?.Value ?? "";
    }

    public TiposJwtInternoEnum ObterTipoToken(string token)
    {
        var tipoToken = ObterClaimDoToken(token, ClaimsDoJwtInterno.TIPO_TOKEN);
        return 0;
    }

    public string? ObterLoginPeloJwt(string token)
    {
        return ObterClaimDoToken(token, ClaimsDoJwtInterno.LOGIN_USUARIO);
    }

    public DateTime GerarDataExpiracaoRefreshToken(string jwtTokenGerado)
    {
        var expiracaoHoras = int.Parse(_variaveisAmbiente.JWT_EXPIRACAO_REFRESH_TOKEN_HORAS!);
        var dataExpiracaoRefreshToken = DateTime.UtcNow.AddHours(expiracaoHoras);

        // se a validade do jwt for maior que a validade do refresh token, então a validade do refresh token será a validade do jwt + as horas de expiração do refresh token
        var dataExpiracaoJwt = ObterDataExpiracaoJwt(jwtTokenGerado);
        if (dataExpiracaoJwt > dataExpiracaoRefreshToken)
            dataExpiracaoRefreshToken = dataExpiracaoJwt.AddHours(expiracaoHoras);

        return dataExpiracaoRefreshToken;
    }

    public DateTime ObterDataExpiracaoJwt(string jwtTokenGerado)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var jwtToken = tokenHandler.ReadJwtToken(jwtTokenGerado);
        return jwtToken.ValidTo;
    }

    public async Task<GeracaoTokenJwtInternoDto?> GerarRespostaAutenticacao(DadosUsuarioDto dadosUsuarioJaResolvidos, TiposJwtInternoEnum tipoToken)
    {
        var token = await Task.FromResult(
            GerarToken(new GeracaoTokenJwtParam(
                NomeCompletoDoUsuario: dadosUsuarioJaResolvidos.Nome ?? "",
                LoginUsuario: dadosUsuarioJaResolvidos.Login,
                Email: dadosUsuarioJaResolvidos.Email ?? "",
                IdUsuario: dadosUsuarioJaResolvidos.Id!.ToString()!, // não pode existir usuário sem Id
                TipoToken: tipoToken,
                QuerystringUsadaNaGeracaoDoToken: dadosUsuarioJaResolvidos.UrlBusster
            ))
        );

        if (string.IsNullOrEmpty(token))
        {
            _requisicaoAtual.SetErro(CodigosErros.ERRO_AO_GERAR_TOKEN);
            return null;
        }

        var refreshToken = Guid.NewGuid();
        var expiracaoRefreshToken = GerarDataExpiracaoRefreshToken(token);
        // salva no cache o refresh token
        await _cache.Set(refreshToken.ToString(), new GeracaoTokenJwtInternoDto()
        {
            Token = token,
            Usuario = dadosUsuarioJaResolvidos
        },
        expiracaoRefreshToken - DateTime.Now
        );
        return new GeracaoTokenJwtInternoDto()
        {
            Token = token,
            Usuario = dadosUsuarioJaResolvidos

            ,
            RefreshToken = refreshToken,
            ExpiracaoRefreshToken = expiracaoRefreshToken
        };
    }

    public async Task<GeracaoTokenJwtInternoDto?> RenovarToken(Guid refreshToken, string login)
    {
        var refreshTokenNoCache = await _cache.Get<GeracaoTokenJwtInternoDto>(refreshToken.ToString());
        if (refreshTokenNoCache == null || refreshTokenNoCache.Usuario?.Login != login)
        {
            _requisicaoAtual.SetErro(CodigosErros.REFRESH_TOKEN_NAO_ENCONTRADO);
            return null;
        }

        var tokenHandler = new JwtSecurityTokenHandler();

        var claims = tokenHandler.ReadJwtToken(refreshTokenNoCache.Token).Claims;
        var token = AssinarToken(tokenHandler, claims);

        if (string.IsNullOrEmpty(token))
        {
            _requisicaoAtual.SetErro(CodigosErros.ERRO_AO_GERAR_TOKEN);
            return null;
        }

        _logger.Info($"[REFRESH_TOKEN] - Novo token gerado a partir do token {refreshTokenNoCache.Token}.");

        // remove antigo refresh token
        await _cache.Remover(refreshToken.ToString());

        var novoRefreshToken = Guid.NewGuid();
        var expiracaoRefreshToken = GerarDataExpiracaoRefreshToken(token);
        // salva no cache o novo refresh token
        await _cache.Set(novoRefreshToken.ToString(), new GeracaoTokenJwtInternoDto()
        {
            Token = token,
            Usuario = refreshTokenNoCache.Usuario
        },
        expiracaoRefreshToken - DateTime.Now
        );

        return new GeracaoTokenJwtInternoDto()
        {
            Token = token,
            Usuario = refreshTokenNoCache.Usuario,
            RefreshToken = novoRefreshToken,
            ExpiracaoRefreshToken = expiracaoRefreshToken
        };
    }

    #endregion


    #region Métodos privados

    private string AssinarToken(JwtSecurityTokenHandler tokenHandler, IEnumerable<Claim> claims)
    {
        var expiracaoHoras = int.Parse(_variaveisAmbiente.JWT_EXPIRACAO_HORAS!);
        var chave = Encoding.ASCII.GetBytes(_variaveisAmbiente.JWT_CHAVE!);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(expiracaoHoras),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(chave), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }

    #endregion
}
