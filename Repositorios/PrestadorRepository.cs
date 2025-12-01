using System.Runtime.CompilerServices;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Models.AnaliseCobertura;
using AtendimentoSemPapel.WebApi.Models.HistoricoMedicoProcedimento;
using AtendimentoSemPapel.WebApi.Models.Medicos;
using AtendimentoSemPapel.WebApi.Models.Prestador;
using AtendimentoSemPapel.WebApi.Models.Procedimento;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Repositorios;

public class PrestadorRepository : IPrestadorRepository
{
    #region Propriedades
    private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
    private readonly VariaveisAmbiente _variaveisAmbiente;
    #endregion
    public PrestadorRepository(
        IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
        VariaveisAmbiente variaveisAmbiente
    )
    {
        _o4dGatewaytFactory = o4DGatewayOptionsFactory;
        _variaveisAmbiente = variaveisAmbiente;
    }

    public async Task<IEnumerable<PrestadorModels>> GetPrestadorProgramaAtivo(string codigoPrestador)
    {

        return await _o4dGatewaytFactory.Executar<PrestadorModels>(
            "SASSA000584",
            new Dictionary<string, object?>()
        {
                { "cd_prestador", codigoPrestador }
        });
    }
    public async Task<string> GetRedePrestadorElegibilidade(string codigoPrestador, string plano)
    {
        var o4dCodServico = _variaveisAmbiente.ObterValorPelaKey(
            "O4D_COD_SERVICO_OBTEM_REDE_DE_SUBORDINACAO_POR_PLANO");
        var data = await _o4dGatewaytFactory.Executar<dynamic>(
            o4dCodServico,
            new Dictionary<string, object?>()
        {
                { "cd_prestador", codigoPrestador },
                { "cd_plano", plano }
        });

        return data.Select(d => d.rede).FirstOrDefault();
    }
    public async Task<IEnumerable<MedicosModel>> GetMedicos(string identificacaoPrestador, string ufPrestador, string nomeMedico, string crmMedico)
    {
        return await _o4dGatewaytFactory.Executar<MedicosModel>(
            "SASSA000587",
            new Dictionary<string, object?>()
        {
                { "cd_prestador", identificacaoPrestador },
                { "uf_prestador", ufPrestador },
                { "medico", nomeMedico },
                { "cd_crm", crmMedico }
        });
    }
    public async Task<IEnumerable<ProcedimentoModel>> GetProcedimentosAsync(PrestadorFilter prestadorFilter, string cd_beneficiario)
    {
        prestadorFilter.dt_atendimento = NormalizarData(prestadorFilter.dt_atendimento);


        return await _o4dGatewaytFactory.Executar<ProcedimentoModel>("SASSA000691",
           new Dictionary<string, object>
        {
            { "cd_prestador", prestadorFilter.cd_prestador },
            { "cd_titulo", cd_beneficiario },
            { "cd_externo", prestadorFilter.cd_externo },
            { "dt_atendimento", prestadorFilter.dt_atendimento },
            { "ds_externo", prestadorFilter.ds_externo },
            { "tp_atendimento", prestadorFilter.tp_rede },
        }
        );
    }

    public async Task<IEnumerable<HistoricoMedicoProcedimento>> GetHistoricoMedicoProcedimentos(int cd_prestador)
    {
        return await _o4dGatewaytFactory.Executar<HistoricoMedicoProcedimento>("SASSA000704",
            new Dictionary<string, object> {
                        { "cd_prestador", cd_prestador },

            }
        );
    }

    public async Task<IEnumerable<AnaliseCoberturaModel>> GetAnaliseCobertura(AnaliseDeCoberturaRequest analise)
    {
        return await _o4dGatewaytFactory.Executar<AnaliseCoberturaModel>(
            "SASSA000726",
            new Dictionary<string, object?>()
        {
                { "cd_prestador", analise.cd_prestador },
                { "cd_titulo", analise.cd_titulo },
                { "cd_externo", analise.cd_externo },
                { "dt_atendimento", DateTime.Now.ToShortDateString() },
                { "tp_atendimento", analise.tp_atendimento }
        });
    }

    private string NormalizarData(string dataEntrada)
    {
        if (DateTime.TryParse(dataEntrada, out var data))
        {
            // sempre devolve no formato dd-MM-yyyy
            return data.ToString("dd-MM-yyyy");
        }

        throw new ArgumentException($"Data inválida: {dataEntrada}");
    }


}