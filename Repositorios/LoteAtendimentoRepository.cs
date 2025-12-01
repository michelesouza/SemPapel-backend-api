using AtendimentoSemPapel.WebApi.Dtos.O4d;
using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Lote;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Dapper;

namespace AtendimentoSemPapel.WebApi.Repositorios;

public class LoteAtendimentoRepository : ILoteAtendimentoRepository
{
    private readonly IConfiguration _configuration;
    private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
    private readonly VariaveisAmbiente _variaveisAmbiente;
    public LoteAtendimentoRepository(IConfiguration configuration, IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
        VariaveisAmbiente variaveisAmbiente)
    {
        _configuration = configuration;
        _o4dGatewaytFactory = o4DGatewayOptionsFactory;
        _variaveisAmbiente = variaveisAmbiente;
    }

    public async Task<IEnumerable<LoteModel>> ListaDeLotesAsync(LoteFilter loteFilter)
    {
        try
        {
            return await _o4dGatewaytFactory.Executar<LoteModel>("SASSA000673",
                new Dictionary<string, object> { { "LotId", 0 } }
            ); ;
        }
        catch (System.Exception ex)
        {

            throw ex;
        }

    }
    public async Task<IEnumerable<AtendimentoModel>> ListaDeGuiaLotesAsync(int id)
    {
        return await _o4dGatewaytFactory.Executar<AtendimentoModel>("SASSA000674",
              new Dictionary<string, object> { { "Id", id } });

    }
    public async Task<IEnumerable<AtendimentoModel>> CriarNovoLoteAsync(int? tipo, int? cd_prestador)
    {
        try
        {

            var lote = new CriarLoteRequest
            {
                guide_type = tipo switch
                {
                    1 => 1,
                    2 => 2,
                    3 => 3,
                    4 => 4,
                    _ => throw new ArgumentException("Tipo inválido. Informe 'CONSULTA' ou 'SPADT'.")
                },
                cd_prestador = Convert.ToString(cd_prestador),
                lot_status = 0,
                lot_guide_count = 0,
                document_id = "",
                lot_price = 0,
                lot_sequence_number = "",
                lot_protocol_number = "",
                lot_retrieve = 0,
                lot_version_tiss = "3.05.00"
            };

            var model = new O4DParamDto<CriarLoteRequest>
            {
                filters = new List<CriarLoteRequest> { lote }
            };

            var json = JsonConvert.SerializeObject(model);

            var loteResult = await _o4dGatewaytFactory.Executar<LoteResponse>(
                             "SASSA000685",
                             new Dictionary<string, object> { { "pa_filter_json", json } }
                         );
            int loteId = loteResult?.FirstOrDefault()?.LoteId ?? 0;

            return new List<AtendimentoModel>();
        }
        catch (System.Exception ex)
        {
            throw ex;
        }
    }

    public async Task<List<string>> BuscarGuiasXmlPorLote(int loteId)
    {
        using var connection = new SqlConnection("suaConnectionString");
        string sql = @"SELECT GUIA_XML FROM ATENDIMENTO.Guia WHERE LOTE_ID = @LoteId";
        return connection.Query<string>(sql, new { LoteId = loteId }).ToList();
    }

    public async Task<IEnumerable<dynamic>> AtualizarProtocoloLoteAsync(string numeroprocoloto, int loteId)
    {

        var resultado = await _o4dGatewaytFactory.Executar<dynamic>(
            "SASSA000702",
            new Dictionary<string, object> {
                    { "numeroprocoloto", numeroprocoloto },
                    { "loteId", loteId}
            }
        );

        return resultado;
    }
    public async Task<IEnumerable<dynamic>> AtualizarNotaFiscalLoteAsync(int loteId, string numeroDocumento)
    {

        var resultado = await _o4dGatewaytFactory.Executar<dynamic>(
            "SASSA000705",
            new Dictionary<string, object> {
                    { "numeroDocumento", numeroDocumento },
                    { "loteId", loteId}
            }
        );

        return resultado;
    }

}
