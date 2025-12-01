using AtendimentoSemPapel.WebApi.Dtos.Requests.Medico;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Procedimentos;
using AtendimentoSemPapel.WebApi.Models.Beneficiario;
using AtendimentoSemPapel.WebApi.Models.Medicos;
using AtendimentoSemPapel.WebApi.Models.Prestador;
using AtendimentoSemPapel.WebApi.Models.Procedimento;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AutoMapper;


namespace AtendimentoSemPapel.WebApi.Domain
{
    public class TransformarGuiaTiss : ITransformarGuiaTiss
    {

        public readonly IBeneficiarioRepository _beneficiarioRepository;
        public readonly IPrestadorRepository _prestadorRepository;



        public TransformarGuiaTiss(IBeneficiarioRepository beneficiarioRepository, IPrestadorRepository prestadorRepository)
        {
            _beneficiarioRepository = beneficiarioRepository;
            _prestadorRepository = prestadorRepository;

        }


        public async Task<IEnumerable<BeneficiarioModel>> GetBeneficiario(BeneficiarioFilter beneficiarioFilter)
        {
            return await _beneficiarioRepository.GetBeneficiario(beneficiarioFilter);
        }
        public async Task<IEnumerable<MedicosModel>> GetMedicos(MedicoRequest medicoRequest, string cd_prestador)
        {
            return await _prestadorRepository.GetMedicos(cd_prestador, medicoRequest.SiglaUF, medicoRequest.Nome, medicoRequest.Crm);
        }
        public async Task<IEnumerable<ProcedimentoModel>> GetProcedimento(ProcedimentoRequest procedimentoRequest, string cd_beneficiario)
        {
            var prestadorFilter = new PrestadorFilter
            {
                cd_prestador = procedimentoRequest.cd_prestador,
                dt_atendimento = DateTime.Now.ToString("yyyy-MM-dd"),
                cd_externo = procedimentoRequest.cd_externo,
                ds_externo = procedimentoRequest.ds_externo
            };

            return await _prestadorRepository.GetProcedimentosAsync(prestadorFilter, cd_beneficiario);
        }

        public async Task<IEnumerable<PrestadorModels>> GetPrestador(PrestadorRequest prestadorRequest)
        {
            return await _prestadorRepository.GetPrestadorProgramaAtivo(prestadorRequest.Cd_Prestador);
        }

    }
}
