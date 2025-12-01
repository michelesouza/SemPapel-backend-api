namespace AtendimentoSemPapel.WebApi.Contracts
{
    /// <summary>Query da rota GET /api/UsuarioLogado/login</summary>
    public sealed class UsuarioLogadoLoginRequest
    {
        public string? Login { get; set; }
        public string? Senha { get; set; }
    }

}
