using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Lote;
using System.Globalization;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using Newtonsoft.Json;
using AtendimentoSemPapel.WebApi.Dtos.O4d;
using AtendimentoSemPapel.WebApi.Services.Tiss;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class AtendimentoRepository : IAtendimentoRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        private readonly VariaveisAmbiente _variaveisAmbiente;
        public AtendimentoRepository(IConfiguration configuration,
            IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
            VariaveisAmbiente variaveisAmbiente)
        {
            _configuration = configuration;
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;
            _variaveisAmbiente = variaveisAmbiente;
        }



        public async Task<IEnumerable<dynamic>> ListAtendimentoAsync(AtendimentoFilter atendimentoFilter)
        {

            return await _o4dGatewaytFactory.Executar<dynamic>("SASSA000669",
                new Dictionary<string, object> { { "cd_prestador", atendimentoFilter.cd_prestador } }
            );

            }

        public async Task<IEnumerable<AtendimentoModel>> ImprimirAtendimentoAsync(GerarAtedimentoResponse gerarAtedimento)
        {
            try
            {
                //if (gerarAtedimento.Beneficiario.tipo == "consulta")
                //    gerarAtedimento.Xml = TissXmlGenerator.TranformarAtendimentoConsultaTiss(gerarAtedimento).ToString();
                //if (gerarAtedimento.Beneficiario.tipo == "spadt")
                //    gerarAtedimento.Xml = TissXmlGenerator.TranformarAtendimentoSPADTTiss(gerarAtedimento).ToString();

                var filtro = gerarAtedimento;
                var model = new O4DParamDto<GerarAtedimentoResponse> { filters = new List<GerarAtedimentoResponse> { filtro } };
                var json = JsonConvert.SerializeObject(model);
                var ValorString = gerarAtedimento.Procedimento.FirstOrDefault()?.Valor ?? "0";
                var Valor = decimal.Parse(ValorString, NumberStyles.Currency, new CultureInfo("pt-BR"));
                decimal totalProcedimentos = gerarAtedimento.Procedimento.Sum(p => decimal.Parse(p.Valor, NumberStyles.Currency, new CultureInfo("pt-BR")));

                return await _o4dGatewaytFactory.Executar<AtendimentoModel>("SASSA000684",
                    new Dictionary<string, object> {
                        { "cd_prestador", "03130103" } ,
                       { "Token", gerarAtedimento.Token } ,
                       { "BeneficiarioNome", gerarAtedimento.Beneficiario.DsPessoa } ,
                       { "BeneficiarioCartao", gerarAtedimento.Beneficiario.CdTitulo } ,
                       { "BeneficiarioCpf", gerarAtedimento.Beneficiario.Cpf } ,
                       { "DataAtendimento", DateTime.Now.ToString("dd/MM/yyyy") } ,
                       { "Valor", totalProcedimentos } ,
                       { "ProcedimentoCd", gerarAtedimento.Procedimento.FirstOrDefault().CdExterno } ,
                       { "ProcedimentoDescricao", gerarAtedimento.Procedimento.FirstOrDefault().DsExterno } ,
                       { "Xml",  gerarAtedimento.Xml } ,
                        { "TipoGuia", gerarAtedimento.Beneficiario.Tipo } ,

                    }
                );
            }
            catch (Exception EX)
            {

                throw EX;
            }
        }


        public async Task<IEnumerable<AtendimentoModel>> PutAtendimentoAsync(GerarAtedimentoResponse gerarAtedimento)
        {
            var filtro = gerarAtedimento;
            var model = new O4DParamDto<GerarAtedimentoResponse> { filters = new List<GerarAtedimentoResponse> { filtro } };
            var json = JsonConvert.SerializeObject(model);
            return await _o4dGatewaytFactory.Executar<AtendimentoModel>("SASSA000688",
                new Dictionary<string, object> { { "pa_filter_json", json } }
            );
        }
        public async Task<dynamic> InserirDocuentId(string guiaId, string idDocumento)
        {
            return await _o4dGatewaytFactory.Executar<dynamic>("SASSA000725",
                new Dictionary<string, object> { { "GUIA_ID", guiaId },
                    { "DOCUMENT_ID", idDocumento} }
            );
        }


        public async Task<dynamic> FecharLoteAtendimentoAsync(FecharLoteRequest request)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            
            if (string.IsNullOrWhiteSpace(request.Tipo))
                throw new ArgumentException("Tipo não informado.");

            var tipoNorm = request.Tipo.Trim();
            var guideTypeMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                ["CONSULTA"] = 1,
                ["SPSADT"] = 2,
                ["SP/SADT"] = 2,
                ["SP-SADT"] = 2,
                ["SPADT"] = 2,
                ["SPSPADT"] = 2,
                ["ODONTO"] = 4
            };
            if (!guideTypeMap.TryGetValue(tipoNorm, out var guideType))
                throw new ArgumentException("Tipo inválido. Use 'CONSULTA', 'SPSADT' ou 'ODONTO'.");


            var rawTotal = (request.ValorTotal ?? "0").Replace("R$", "", StringComparison.OrdinalIgnoreCase).Trim();
            if (!decimal.TryParse(rawTotal, NumberStyles.Any, new CultureInfo("pt-BR"), out var lotPrice) &&
                !decimal.TryParse(rawTotal, NumberStyles.Any, CultureInfo.InvariantCulture, out lotPrice))
            {
                throw new ArgumentException("ValorTotal inválido.");
            }

            var lote = new CriarLoteRequest
            {
                guide_type = guideType,
                cd_prestador = request.Cd_Prestador,
                lot_status = 0,
                lot_guide_count = request.Ids?.Count ?? 0,
                document_id = "",
                lot_price = lotPrice,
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

            var loteId = loteResult?.FirstOrDefault()?.LoteId ?? 0;
            if (loteId <= 0)
                return new { sucesso = false, mensagem = "Falha ao criar lote." };

            // vincula cada guia ao lote criado
            if (request.Ids != null && request.Ids.Count > 0)
            {
                foreach (var guiaId in request.Ids)
                {
                    await _o4dGatewaytFactory.Executar<object>(
                        "SASSA000686",
                        new Dictionary<string, object>
                        {
                    { "lote_id", loteId },     
                    { "guia_id", guiaId }
                        }
                    );
                }
            }

            return new { sucesso = true, lote = loteId, quantidadeGuias = request.Ids?.Count ?? 0 };
        }
    }
}