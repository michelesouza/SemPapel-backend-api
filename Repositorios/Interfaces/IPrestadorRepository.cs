using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Models.AnaliseCobertura;
using AtendimentoSemPapel.WebApi.Models.HistoricoMedicoProcedimento;
using AtendimentoSemPapel.WebApi.Models.Medicos;
using AtendimentoSemPapel.WebApi.Models.Prestador;
using AtendimentoSemPapel.WebApi.Models.Procedimento;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{
    public interface IPrestadorRepository
    {
        Task<IEnumerable<MedicosModel>> GetMedicos(string cd_prestador, string ufPrestador, string nomeMedico, string crmMedico);
        Task<IEnumerable<PrestadorModels>> GetPrestadorProgramaAtivo(string codigoPrestador);
        Task<string> GetRedePrestadorElegibilidade(string codigoPrestador, string plano);
        Task<IEnumerable<ProcedimentoModel>> GetProcedimentosAsync(PrestadorFilter prestadorFilter, string cd_beneficiario);
        Task<IEnumerable<AnaliseCoberturaModel>> GetAnaliseCobertura(AnaliseDeCoberturaRequest analise);
        Task<IEnumerable<HistoricoMedicoProcedimento>> GetHistoricoMedicoProcedimentos(int cd_prestador);

    }
}
