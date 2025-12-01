using System.Text;
using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using static AtendimentoSemPapel.WebApi.Services.Tiss.TissXmlGenerator;
using AtendimentoSemPapel.WebApi.Models.Lote;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.Models.Guia;
using Microsoft.AspNetCore.Authorization;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [AllowAnonymous]
    public class LotesController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILoteAtendimentoRepository _repository;
        private readonly ILogger<LotesController> _logger;
        private readonly IWebHostEnvironment _env;
        private readonly IBlobRepo _blob;


        public LotesController(
            IConfiguration configuration,
            ILoteAtendimentoRepository repository,
            ILogger<LotesController> logger,
            IWebHostEnvironment env,
            IBlobRepo blob
        )
        {
            _configuration = configuration;
            _repository = repository;
            _logger = logger;
            _blob = blob;
            _env = env;
        }

        [HttpGet("Lista-Lotes")]
        [ProducesResponseType(typeof(IEnumerable<dynamic>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetListaAsync([FromQuery] LoteFilter loteFilter)
        {
            _logger.LogInformation($"GetListaAsync called at {DateTime.UtcNow}");
            var result = await _repository.ListaDeLotesAsync(loteFilter);
            return Ok(result);
        }

        [HttpGet("lista-guias-lotes")]
        [ProducesResponseType(typeof(IEnumerable<dynamic>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ListaDeGuiaLotesAsync([FromQuery] int Id)
        {
            _logger.LogInformation($"ListaDeGuiaLotesAsync called at {DateTime.UtcNow}");
            var result = await _repository.ListaDeGuiaLotesAsync(Id);
            return Ok(result);
        }

        [HttpGet("criar-novo-lote")]
        [ProducesResponseType(typeof(IEnumerable<dynamic>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CriarNovoLoteAsync([FromQuery] int? tipo, [FromQuery] int? cd_prestador)
        {
            _logger.LogInformation($"CriarNovoLoteAsync called at {DateTime.UtcNow}");
            var result = await _repository.CriarNovoLoteAsync(tipo, cd_prestador);
            return Ok(result);
        }


        [HttpPost("enviar")]
        public async Task<IActionResult> EnviarLote([FromQuery] int loteId)
        {
            try
            {

                var guiasData = await _repository.ListaDeGuiaLotesAsync(loteId);

                if (guiasData == null || !guiasData.Any())
                    return NotFound("Nenhuma guia encontrada");

                var guiasXml = guiasData
                  .Select(x => XmlHelper.DeserializeXml<GuiaAtendimentoObj>(x.GuiaXml))
                  .ToList();

                var guiasTiss = new List<XElement>();

                if (guiasData.FirstOrDefault().GuiaTipoId == 1)
                {
                     guiasTiss = guiasXml
                                       .Select(ConverterParaGuiaConsulta)
                                       .ToList();
                }
                else if (guiasData.FirstOrDefault().GuiaTipoId == 2)
                {
                     guiasTiss = guiasXml
                                         .Select(ConverterParaGuiaSPADT)
                                         .ToList();
                }
                else if (guiasData.FirstOrDefault().GuiaTipoId == 3)
                {
                     guiasTiss = guiasXml
                                         .Select(ConverterParaGuiaHonorarios)
                                         .ToList();
                }


                var envelope = LoteGuiasXmlBuilder.GerarXmlEnvioLote(
                    guiasTiss,
                    loteId.ToString(),
                    guiasXml.First().guidePerformerCode,
                    guiasXml.First().guideANS
                );

                var content = new StringContent(envelope.ToString(), Encoding.UTF8, "text/xml");

                var soapClient = new HttpClient();
                var result = await soapClient.PostAsync(
                    "http://omtseg-homolog.omint.com.br/tiss/V030200/LoteGuias.asmx",
                    content
                );

                if (!result.IsSuccessStatusCode)
                    return StatusCode((int)result.StatusCode, "Erro no envio do lote");

                var resultContent = await result.Content.ReadAsStringAsync();

                var xmlDoc = XDocument.Parse(resultContent);

                XNamespace ns = "http://www.ans.gov.br/padroes/tiss/schemas";
                var numeroProtocolo = xmlDoc
                    .Descendants(ns + "numeroProtocolo")
                    .FirstOrDefault()?.Value;

                if (numeroProtocolo != null)
                    await _repository.AtualizarProtocoloLoteAsync(numeroProtocolo, loteId);

                return Ok(new { NumeroProtocolo = numeroProtocolo, RespostaCompleta = resultContent });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro: {ex.Message}");
            }
        }
        [HttpPost("upload-nota-fiscal")]
        public async Task<IActionResult> UploadNotaFiscal(int loteId,
                                                            string numeroDocumento,
                                                            IFormFile file)
        {
            //if (file == null || file.Length == 0)
            //    return BadRequest("Arquivo inválido.");

            //// 1) Busca o lote
            //var lote = await _repository.ListaDeGuiaLotesAsync(loteId);
            //if (lote == null) return NotFound("Lote não encontrado.");

            //// 2) Carrega bytes e manda para o blob
            //using var ms = new MemoryStream();
            //await file.CopyToAsync(ms);
            //await _blob.SalvarNotaFiscalBlobAsync(ms.ToArray(), numeroDocumento);
             await _repository.AtualizarNotaFiscalLoteAsync(loteId, numeroDocumento);
            // 3) Atualiza apenas o metadata no seu banco
            //lote.NotaFiscalNumber = numeroDocumento;
            //lote.NotaFiscalUploadedAt = DateTime.UtcNow;
      


            return Ok(new { numeroDocumento });
        }
    }
}
