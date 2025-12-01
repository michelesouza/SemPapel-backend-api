namespace AtendimentoSemPapel.WebApi.Dtos.Responses;

public class GeracaoTokenJwtInternoDto
{
    public string Token { get; set; }
    public DadosUsuarioDto Usuario { get; set; }


    /// <summary>
    /// Usado para renovar o token
    /// </summary>
    public Guid RefreshToken { get; set; }

    /// <summary>
    /// Se o token expirar, o refresh token pode ser usado para gerar um novo token desde que o refresh token não tenha expirado
    /// </summary>
    public DateTime ExpiracaoRefreshToken { get; set; }
}