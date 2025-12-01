using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using AtendimentoSemPapel.WebApi.Application.Services;
using AtendimentoSemPapel.WebApi.Controllers.Base;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Atendimento;
using AtendimentoSemPapel.WebApi.Dtos.Responses.Guia;
using AtendimentoSemPapel.WebApi.Models.Atendimeto;
using AtendimentoSemPapel.WebApi.Models.Lote;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    [Consumes("application/json")]
    public class AtendimentosController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAtendimentoRepository _repository;
        private readonly ILogger<AtendimentosController> _logger;       
        private readonly IGuiaConsultaAppService _appServiceConsulta;       
        private readonly IGuiaSpSadtAppService _appServiceSpadt;
        private readonly IGuiaOdontoAppService _appServiceOdonto;
       
        public AtendimentosController(
            IConfiguration configuration,
            IAtendimentoRepository repository,
            IGuiaConsultaAppService appServiceConsulta,
            IGuiaSpSadtAppService appServiceSpadt,
            IGuiaOdontoAppService appServiceOdonto,
            ILogger<AtendimentosController> logger)
        {
            _configuration = configuration;
            _repository = repository;
            _logger = logger;
            _appServiceConsulta = appServiceConsulta;
            _appServiceOdonto = appServiceOdonto;
            _appServiceSpadt = appServiceSpadt;
                
        }

        [HttpGet("Lista-Atendimentos")]
        [ProducesResponseType(type: typeof(IEnumerable<dynamic>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetListaAsync([FromQuery] AtendimentoFilter atendimentoFilter)
        {
            var result = await _repository.ListAtendimentoAsync(atendimentoFilter);
            return Ok(result);
        }

        [HttpPost("gerar-Atendimentos")]
        [ProducesResponseType(type: typeof(object), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(type: typeof(object), statusCode: StatusCodes.Status400BadRequest)]
        [ProducesResponseType(type: typeof(object), statusCode: StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> PostAtendimentoAsync([FromBody] GerarAtedimentoRequest gerarAtedimento, [FromQuery] ImprimirGuia imprimir = 0)
            {
            try
            {
                GuiaResponse resposta = new GuiaResponse();

                if (gerarAtedimento.Beneficiario.Tipo.Equals("consulta", StringComparison.OrdinalIgnoreCase))
                {
                    if (imprimir == ImprimirGuia.Token)
                        resposta = await _appServiceConsulta.ProcessarGuiaAsync(gerarAtedimento);
                    else
                    {
                        resposta = await _appServiceConsulta.ProcessarGuiaImpressaoAsync(gerarAtedimento);

                        if (resposta != null && !string.IsNullOrEmpty(resposta.NumeroGuiaGerado))
                        {
                            var guiaId = resposta.NumeroGuiaGerado;

                            var http = new HttpClient();
                            var url = $"https://atendimentosempapel-hml.azurewebsites.net/api/arquivo/enviar?guiaId={guiaId}";

                            var response = await http.PostAsync(url, null);
                            var retorno = await response.Content.ReadAsStringAsync();


                            using var json = JsonDocument.Parse(retorno);

                            var resultadoStr = json.RootElement.GetProperty("resultado").GetString();
                            using var resultadoJson = JsonDocument.Parse(resultadoStr);

                            var idDocumento = resultadoJson.RootElement
                                                           .GetProperty("resultado")
                                                           .GetProperty("idDocumento")
                                                           .GetInt32();
                            await _repository.InserirDocuentId(resposta.NumeroGuiaGerado, idDocumento.ToString());

                            return Ok(new
                            {
                                sucesso = true,
                                erros = Array.Empty<string>(),
                                resultado = resposta,
                                idDocumento = idDocumento
                            });
                        }
                        else
                        {
                            return BadRequest(new
                            {
                                sucesso = false,
                                erros = new[] { "erro na impressao" },
                                resultado = (object)null
                            });
                        }
                    }

                }


                else if (gerarAtedimento.Beneficiario.Tipo.Equals("spsadt", StringComparison.OrdinalIgnoreCase))
                {
                    if (imprimir == ImprimirGuia.Token)
                        resposta = await _appServiceSpadt.ProcessarAsync(gerarAtedimento);
                    else
                    {
                        resposta = await _appServiceConsulta.ProcessarGuiaImpressaoAsync(gerarAtedimento);

                        if (resposta != null && !string.IsNullOrEmpty(resposta.NumeroGuiaGerado))
                        {
                            var guiaId = resposta.NumeroGuiaGerado;

                            var http = new HttpClient();
                            var url = $"https://atendimentosempapel-hml.azurewebsites.net/api/arquivo/enviar?guiaId={guiaId}";

                            var response = await http.PostAsync(url, null);
                            var retorno = await response.Content.ReadAsStringAsync();


                            using var json = JsonDocument.Parse(retorno);

                            var resultadoStr = json.RootElement.GetProperty("resultado").GetString();
                            using var resultadoJson = JsonDocument.Parse(resultadoStr);

                            var idDocumento = resultadoJson.RootElement
                                                           .GetProperty("resultado")
                                                           .GetProperty("idDocumento")
                                                           .GetInt32();
                            await _repository.InserirDocuentId(resposta.NumeroGuiaGerado, idDocumento.ToString());

                            return Ok(new
                            {
                                sucesso = true,
                                erros = Array.Empty<string>(),
                                resultado = resposta,
                                idDocumento = idDocumento
                            });
                        }
                        else
                        {
                            return BadRequest(new
                            {
                                sucesso = false,
                                erros = new[] { "erro na impressao" },
                                resultado = (object)null
                            });
                        }
                    }
                }

                else if (gerarAtedimento.Beneficiario.Tipo.Equals("odonto", StringComparison.OrdinalIgnoreCase))
                {
                    if (imprimir == ImprimirGuia.Token)
                        resposta = await _appServiceOdonto.ProcessarAsync(gerarAtedimento);
                    else
                    {
                        resposta = await _appServiceConsulta.ProcessarGuiaImpressaoAsync(gerarAtedimento);

                        if (resposta != null && !string.IsNullOrEmpty(resposta.NumeroGuiaGerado))
                        {
                            var guiaId = resposta.NumeroGuiaGerado;

                            var http = new HttpClient();
                            var url = $"https://atendimentosempapel-hml.azurewebsites.net/api/arquivo/enviar?guiaId={guiaId}";

                            var response = await http.PostAsync(url, null);
                            var retorno = await response.Content.ReadAsStringAsync();


                            using var json = JsonDocument.Parse(retorno);

                            var resultadoStr = json.RootElement.GetProperty("resultado").GetString();
                            using var resultadoJson = JsonDocument.Parse(resultadoStr);

                            var idDocumento = resultadoJson.RootElement
                                                           .GetProperty("resultado")
                                                           .GetProperty("idDocumento")
                                                           .GetInt32();
                            await _repository.InserirDocuentId(resposta.NumeroGuiaGerado, idDocumento.ToString());

                            return Ok(new
                            {
                                sucesso = true,
                                erros = Array.Empty<string>(),
                                resultado = resposta,
                                idDocumento = idDocumento
                            });
                        }
                        else
                        {
                            return BadRequest(new
                            {
                                sucesso = false,
                                erros = new[] { "erro na impressao" },
                                resultado = (object)null
                            });
                        }
                    }   
                    
                }
                return Ok(new
                {
                    sucesso = true,
                    erros = Array.Empty<string>(),
                    resultado = resposta
                });
            }
            catch (ValidationException ex)
            {

                return BadRequest(new
                {
                    sucesso = false,
                    erros = new[] { ex.Message },
                    resultado = (object)null
                });
            }
            catch (Exception)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    sucesso = false,
                    erros = new[] { "Ocorreu um erro interno. Contate o suporte." },
                    resultado = (object)null
                });
            }
        }


        [HttpPost("Fechar-Lote")]
        public async Task<IActionResult> FecharLote([FromBody] FecharLoteRequest request)
        {
            if (request.Ids == null || !request.Ids.Any())
            {
                return BadRequest("Nenhum ID foi enviado.");
            }

            var result = await _repository.FecharLoteAtendimentoAsync(request);

            return Ok(new
            {
                sucesso = true,
                mensagem = "Lote fechado com sucesso.",
                quantidade = request.Ids.Count
            });
        }
    }
}
