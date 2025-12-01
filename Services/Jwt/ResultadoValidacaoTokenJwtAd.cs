namespace AtendimentoSemPapel.WebApi.Services.Jwt
{
    public record ResultadoValidacaoTokenJwtAd(
        bool Valido,
        string? EmailExtraidoDoToken,
        string? LoginExtraidoDoToken
    );
}
