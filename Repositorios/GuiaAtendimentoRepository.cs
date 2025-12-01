using System;
using System.Globalization;
using AtendimentoSemPapel.Models.Guia;
using AtendimentoSemPapel.WebApi.Dtos.O4d;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Atendimento;
using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Guia;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Services.Tiss;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using Newtonsoft.Json;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class GuiaAtendimentoRepository : IGuiaAtendimentoRepository
    {
        private readonly IConfiguration _configuration;
        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        private readonly VariaveisAmbiente _variaveisAmbiente;

        public GuiaAtendimentoRepository(
            IConfiguration configuration,
            IO4dGatewayOptionsFactory o4dGatewayOptionsFactory,
            VariaveisAmbiente variaveisAmbiente)
        {
            _configuration = configuration;
            _o4dGatewaytFactory = o4dGatewayOptionsFactory;
            _variaveisAmbiente = variaveisAmbiente;
        }

        public async Task<IEnumerable<AtendimentoModel>> ListGuiasAsync()
        {
            var json = JsonConvert.SerializeObject(new Dictionary<string, object?>());
            return await _o4dGatewaytFactory.Executar<AtendimentoModel>(
                "SASSA000672",
                new Dictionary<string, object> { { "pa_filter_json", json } }
            );
        }

        public async Task<IEnumerable<GerarAtedimentoResponse>> GetByIdAsync(string id_guia)
        {
            var filtro = new O4DParamDto<Dictionary<string, string>>
            {
                filters = new List<Dictionary<string, string>> { new() { { "id_guia", id_guia } } }
            };

            var json = JsonConvert.SerializeObject(filtro);
            var resultado = await _o4dGatewaytFactory.Executar<dynamic>(
                "SASSA000687",
                new Dictionary<string, object> { { "pa_filter_json", json } }
            );

            var item = resultado.FirstOrDefault();
            if (item?.request_json == null) return null;

            var wrapper = JsonConvert.DeserializeObject<GerarAtedimentoResponseWrapper>(item.request_json.ToString());
            return wrapper?.filters;
        }

        public async Task<IEnumerable<GuiaAtendimentoObj>> GetXmlAsync(string id_guia)
        {
            var filtro = new O4DParamDto<Dictionary<string, string>>
            {
                filters = new List<Dictionary<string, string>> { new() { { "GuiaId", id_guia } } }
            };

            var json = JsonConvert.SerializeObject(filtro);
            var resultado = await _o4dGatewaytFactory.Executar<GuiaAtendimentoObj>(
                "SASSA000690",
                new Dictionary<string, object> { { "pa_filter_json", json } }
            );

            var xml = resultado.FirstOrDefault()?.guideXML;
            if (string.IsNullOrWhiteSpace(xml)) return Enumerable.Empty<GuiaAtendimentoObj>();

            var guiaDeserializada = TissXmlGenerator.DeserealizarXmlGuia(xml);
            return new List<GuiaAtendimentoObj> { guiaDeserializada };
        }

        public async Task<IEnumerable<dynamic>> DeletaGuiaAsync(GuiaFilterDto filterDto)
        {
            var model = new O4DParamDto<GuiaFilterDto> { filters = new List<GuiaFilterDto> { filterDto } };
            var json = JsonConvert.SerializeObject(model);

            return await _o4dGatewaytFactory.Executar<dynamic>(
                "SASSA000679",
                new Dictionary<string, object> { { "pa_filter_json", json } }
            );
        }

        public async Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaConsulta(GuiaAtendimentoObj guiaAtendimento)
        {
            guiaAtendimento.guidePriceGrandTotal = LimparValor(guiaAtendimento.guidePriceGrandTotal);
            guiaAtendimento.guideXML = TissXmlGenerator.GerarXmlTissConsulta(guiaAtendimento).ToString();

            if (guiaAtendimento.guideId == 0)
            {
                var gerarAtendimento = CriarGerarAtendimentoRequest(guiaAtendimento, "consulta");
                AdicionarProcedimentos(gerarAtendimento, guiaAtendimento);

                var guiaNumero = await PostGuiaAsync(gerarAtendimento);
                if (guiaAtendimento.lotId >= 0 && guiaNumero.Any())
                {
                    await _o4dGatewaytFactory.Executar<object>(
                        "SASSA000686",
                        new Dictionary<string, object>
                        {
                            { "lote_id", guiaAtendimento.lotId },
                            { "guia_id", guiaNumero.First().GuiaId }
                        });
                }

                return Enumerable.Empty<GuiaAtendimentoObj>();
            }

            return await AtualizarGuia(guiaAtendimento);
        }

        public async Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaSpspsadt(GuiaAtendimentoObj guiaAtendimento)
        {
            guiaAtendimento.guidePriceGrandTotal = LimparValor(guiaAtendimento.guidePriceGrandTotal);
            guiaAtendimento.guideXML = TissXmlGenerator.GerarXmlTissSPADT(guiaAtendimento).ToString();

            if (guiaAtendimento.guideId == 0)
            {
                var gerarAtendimento = CriarGerarAtendimentoRequest(guiaAtendimento, "spsadt");
                AdicionarProcedimentos(gerarAtendimento, guiaAtendimento);

                var guiaNumero = await PostGuiaAsync(gerarAtendimento);
                if (!guiaNumero.Any()) return Enumerable.Empty<GuiaAtendimentoObj>();

                var guia = guiaNumero.First();
                guiaAtendimento.guideNumber = guia.GuiaNumero;
                guiaAtendimento.guideId = Convert.ToInt32(guia.GuiaId);

                await AlterarXml(guiaAtendimento);

                await _o4dGatewaytFactory.Executar<object>(
                    "SASSA000686",
                    new Dictionary<string, object>
                    {
                        { "lote_id", guiaAtendimento.lotId == 0 ? null : (int?)guiaAtendimento.lotId },
                        { "guia_id", guia.GuiaId }
                    });

                return Enumerable.Empty<GuiaAtendimentoObj>();
            }

            return await AtualizarGuia(guiaAtendimento);
        }

        public async Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaOdonto(GuiaAtendimentoObj guiaAtendimento)
        {
            guiaAtendimento.guidePriceGrandTotal = LimparValor(guiaAtendimento.guidePriceGrandTotal);

            if (string.IsNullOrWhiteSpace(guiaAtendimento.guidePriceGrandTotal) ||
                guiaAtendimento.guidePriceGrandTotal == "0")
            {
                var somaTotal = guiaAtendimento.guideProcedures?
                    .Where(p => !string.IsNullOrWhiteSpace(p.priceTotal))
                    .Select(p =>
                    {
                        var v = p.priceTotal.Replace("R$", "").Replace(",", ".").Trim();
                        return decimal.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0;
                    })
                    .Sum() ?? 0;

                guiaAtendimento.guidePriceGrandTotal = somaTotal.ToString("0.00", CultureInfo.InvariantCulture);
            }

            guiaAtendimento.guideXML = TissXmlGenerator.GerarXmlTissOdonto(guiaAtendimento).ToString();

            if (guiaAtendimento.guideId == 0)
            {
                var gerarAtendimento = CriarGerarAtendimentoRequest(guiaAtendimento, "odonto");
                AdicionarProcedimentos(gerarAtendimento, guiaAtendimento);

                var guiaNumero = await PostGuiaAsync(gerarAtendimento);
                if (!guiaNumero.Any()) return Enumerable.Empty<GuiaAtendimentoObj>();

                var guia = guiaNumero.First();
                guiaAtendimento.guideNumber = guia.GuiaNumero;
                guiaAtendimento.guideId = Convert.ToInt32(guia.GuiaId);

                await AlterarXml(guiaAtendimento);

                await _o4dGatewaytFactory.Executar<object>(
                    "SASSA000686",
                    new Dictionary<string, object>
                    {
                        { "lote_id", guiaAtendimento.lotId == 0 ? null : (int?)guiaAtendimento.lotId },
                        { "guia_id", guia.GuiaId }
                    });

                return Enumerable.Empty<GuiaAtendimentoObj>();
            }

            return await AtualizarGuia(guiaAtendimento);
        }

        public async Task<IEnumerable<GuiaAtendimentoObj>> SalvarDadosGuiaHonorarios(GuiaAtendimentoObj guiaAtendimento)
        {
            guiaAtendimento.guidePriceGrandTotal = LimparValor(guiaAtendimento.guidePriceGrandTotal);

            if (string.IsNullOrWhiteSpace(guiaAtendimento.guidePriceGrandTotal) ||
                guiaAtendimento.guidePriceGrandTotal == "0")
            {
                var somaTotal = guiaAtendimento.guideProcedures?
                    .Where(p => !string.IsNullOrWhiteSpace(p.priceTotal))
                    .Select(p =>
                    {
                        var v = p.priceTotal.Replace("R$", "").Replace(",", ".").Trim();
                        return decimal.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out var val) ? val : 0;
                    })
                    .Sum() ?? 0;

                guiaAtendimento.guidePriceGrandTotal = somaTotal.ToString("0.00", CultureInfo.InvariantCulture);
            }

           
            guiaAtendimento.guideXML = TissXmlGenerator.GerarXmlTissHonorarios(guiaAtendimento).ToString();

           
            if (guiaAtendimento.guideId == 0)
            {
                var gerarAtendimento = CriarGerarAtendimentoRequest(guiaAtendimento, "honorarios");
                AdicionarProcedimentos(gerarAtendimento, guiaAtendimento);

                var guiaNumero = await PostGuiaAsync(gerarAtendimento);
                if (!guiaNumero.Any()) return Enumerable.Empty<GuiaAtendimentoObj>();

                var guia = guiaNumero.First();
                guiaAtendimento.guideNumber = guia.GuiaNumero;
                guiaAtendimento.guideId = Convert.ToInt32(guia.GuiaId);

                await AlterarXml(guiaAtendimento);

                
                await _o4dGatewaytFactory.Executar<object>(
                    "SASSA000686",
                    new Dictionary<string, object>
                    {
                { "lote_id", guiaAtendimento.lotId == 0 ? null : (int?)guiaAtendimento.lotId },
                { "guia_id", guia.GuiaId }
                    });

                return Enumerable.Empty<GuiaAtendimentoObj>();
            }

            return await AtualizarGuia(guiaAtendimento);
        }

        public async Task<IEnumerable<GerarGuiaModel>> PostGuiaAsync(GerarAtedimentoRequest gerarAtedimento)
        {
            try
            {
                var proc = gerarAtedimento.Procedimento.FirstOrDefault();
                if (proc == null) return Enumerable.Empty<GerarGuiaModel>();

                var parametros = new Dictionary<string, object>
                {
                    { "cd_prestador", gerarAtedimento.cd_prestador },
                    { "Token", gerarAtedimento.Token },
                    { "BeneficiarioNome", gerarAtedimento.Beneficiario.DsPessoa },
                    { "BeneficiarioCartao", gerarAtedimento.Beneficiario.CdTitulo },
                    { "BeneficiarioCpf", gerarAtedimento.Beneficiario.Cpf },
                    { "DataAtendimento", DateTime.Now.ToString("dd/MM/yyyy") },
                    { "Valor", proc.Valor },
                    { "ProcedimentoCd", proc.CdExterno },
                    { "ProcedimentoDescricao", proc.DsExterno },
                    { "Xml", gerarAtedimento.Xml },
                    { "TipoGuia", gerarAtedimento.Beneficiario.Tipo }
                };

                return await _o4dGatewaytFactory.Executar<GerarGuiaModel>("SASSA000684", parametros);
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao executar PostGuiaAsync", ex);
            }
        }

        public async Task<IEnumerable<dynamic>> AlterarXml(GuiaAtendimentoObj guia)
        {
            var parametros = new Dictionary<string, object>
            {
                { "valor", guia.guidePriceGrandTotal },
                { "guia_id", guia.GuiaId > 0 ? guia.GuiaId : guia.guideId },
                { "xml", guia.guideXML }
            };

            return await _o4dGatewaytFactory.Executar<dynamic>("SASSA000688", parametros);
        }

        private static string LimparValor(string valor)
            => valor?.Replace("R$", "").Replace(",", ".").Trim() ?? "0";

        private static GerarAtedimentoRequest CriarGerarAtendimentoRequest(GuiaAtendimentoObj guia, string tipo)
            => new()
            {
                cd_prestador = guia.providerId,
                Token = string.Empty,
                Xml = guia.guideXML,
                Beneficiario = new BeneficiarioDto
                {
                    DsPessoa = guia.guideBeneficiaryName,
                    CdTitulo = guia.guideBeneficiaryNumber,
                    Cpf = guia.guideBeneficiaryNumber,
                    Tipo = tipo
                },
                Medico = new MedicoDto(),
                Procedimento = new List<ProcedimentoDto>()
            };

        private static void AdicionarProcedimentos(GerarAtedimentoRequest request, GuiaAtendimentoObj guia)
        {
            if (guia.guideProcedures == null || guia.guideProcedures.Count == 0) return;

            foreach (var proc in guia.guideProcedures)
            {
                request.Procedimento.Add(new ProcedimentoDto
                {
                    CdExterno = proc.procedureNumber,
                    DsExterno = proc.procedureDescription,
                    Valor = guia.guidePriceGrandTotal
                });
            }
        }

        private async Task<IEnumerable<GuiaAtendimentoObj>> AtualizarGuia(GuiaAtendimentoObj guia)
        {
            var parametros = new Dictionary<string, object>
            {
                { "valor", guia.guidePriceGrandTotal },
                { "guia_id", guia.guideId },
                { "xml", guia.guideXML }
            };

            return await _o4dGatewaytFactory.Executar<GuiaAtendimentoObj>("SASSA000688", parametros);
        }
    }
}
