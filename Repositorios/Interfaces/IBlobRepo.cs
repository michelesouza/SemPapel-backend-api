namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{
    public interface IBlobRepo
    {
        Task SalvarNotaFiscalBlobAsync(byte[] conteudo, string idDocumento);
        // Task<string> ObterUrlNotaFiscalAsync(string idDocumento);
    }
}
