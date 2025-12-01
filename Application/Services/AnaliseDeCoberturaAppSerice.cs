using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Models.AnaliseCobertura;
using AtendimentoSemPapel.WebApi.Models.Medicos;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;

namespace AtendimentoSemPapel.WebApi.Application.Services
{
    public class AnaliseDeCoberturaAppSerice : IAnaliseDeCoberturaAppSerice
    {
        private readonly IPrestadorRepository _prestadorRepository;

        public AnaliseDeCoberturaAppSerice(IPrestadorRepository prestadorRepository)
        {
                _prestadorRepository = prestadorRepository;
        }


        public async Task<IEnumerable<AnaliseCoberturaModel>> AnalisarCoberturaBeneficiario(AnaliseDeCoberturaRequest analise)
        {
         return await _prestadorRepository.GetAnaliseCobertura(analise);
        }
    }
}
