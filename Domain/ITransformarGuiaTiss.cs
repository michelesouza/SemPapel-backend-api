using AtendimentoSemPapel.WebApi.Dtos.Requests.Medico;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Procedimentos;
using AtendimentoSemPapel.WebApi.Models.Beneficiario;
using AtendimentoSemPapel.WebApi.Models.Medicos;
using AtendimentoSemPapel.WebApi.Models.Prestador;
using AtendimentoSemPapel.WebApi.Models.Procedimento;

namespace AtendimentoSemPapel.WebApi.Domain
{

    public interface ITransformarGuiaTiss
    {
        Task<IEnumerable<BeneficiarioModel>> GetBeneficiario(BeneficiarioFilter beneficiarioFilter);
        Task<IEnumerable<MedicosModel>> GetMedicos(MedicoRequest medicoRequest, string cd_prestador);
        Task<IEnumerable<ProcedimentoModel>> GetProcedimento(ProcedimentoRequest procedimentoRequest, string cd_beneficiario);
        Task<IEnumerable<PrestadorModels>> GetPrestador(PrestadorRequest prestadorRequest);
    }
}
