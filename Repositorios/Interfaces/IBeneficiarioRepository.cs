using AtendimentoSemPapel.WebApi.Models.Beneficiario;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
public interface IBeneficiarioRepository
{
    Task<IEnumerable<BeneficiarioModel>> GetBeneficiario(BeneficiarioFilter beneficiarioFilter);
  Task<IEnumerable<dynamic>> GetElegibilidade(Elegibilidade elegibilidade);
Task<IEnumerable<dynamic>> GetElegibilidadeDetalhe(ElegibilidadePlus elegibilidade);
}