using AtendimentoSemPapel.WebApi.Dtos;

namespace AtendimentoSemPapel.WebApi.Services.AdmUser.Interfaces
{
    /// <summary>
    /// Para os casos onde o usuário logado tem seus dados extraídos da query string Busster
    /// </summary>
    public interface IValidacaoBussterQueryStringService
    {
        Task<DadosUsuarioDto?> ExtrairUsuarioPelaQueryStringBusster(string urlETodaQueryString);
    }
}
