using AtendimentoSemPapel.Models.Guia;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Atendimento;
using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Guia;


namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces;

public interface IGuiaAtendimentoRepository
{
    Task<IEnumerable<AtendimentoModel>> ListGuiasAsync();
    Task<IEnumerable<dynamic>> DeletaGuiaAsync(GuiaFilterDto filter);
    Task<IEnumerable<GerarAtedimentoResponse>> GetByIdAsync(string id_guia);
    Task<IEnumerable<GuiaAtendimentoObj>> GetXmlAsync(string id_guia);
    Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaConsulta(GuiaAtendimentoObj guiaAtendimento);
    Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaSpspsadt(GuiaAtendimentoObj guiaAtendimento);
    Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaHonorarios(GuiaAtendimentoObj guiaAtendimento);
    Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaOdonto(GuiaAtendimentoObj guiaAtendimento);
    Task<IEnumerable<GerarGuiaModel>> PostGuiaAsync(GerarAtedimentoRequest gerarAtedimento);
    Task<IEnumerable<dynamic>> AlterarXml(GuiaAtendimentoObj guia);
}


