using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [AllowAnonymous]
    [ApiController]
    [Route("api/[controller]")]
    [Consumes("application/json")]
    public class ArquivoController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IArquivoRepository _arquivoRepository;
        private readonly HttpClient _httpClient;

        public ArquivoController(IConfiguration configuration,
            IArquivoRepository arquivoRepository,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _arquivoRepository = arquivoRepository;
            _httpClient = httpClientFactory.CreateClient();
        }

        [AllowAnonymous]
        [HttpGet("download")]
        public async Task<IActionResult> Download([FromQuery] string idDocumento)
        {
            var teste = await _arquivoRepository.ObterImagemPorIdDocumento(idDocumento);
            return Ok(new { idDocumento, teste });
        }

        [AllowAnonymous]
        [HttpPost("enviar")]
        public async Task<IActionResult> Enviar([FromQuery] int guiaId)
        {
            var urlDestino = "https://1-168-o4ddoc-hml.azurewebsites.net/api/documento/gerar";

            var payload = new
            {
                idTemplate = "14",
                servicosO4D = new[]
                {
            new {
                codServicoO4D = "SASSA000703",
                multiplosResults = false,
                parametros = new[]
                {
                    new { nome = "guiaId", valor = guiaId }
                }
            }
        }
            };

            var json = JsonSerializer.Serialize(payload);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // Limpando headers antigos
            _httpClient.DefaultRequestHeaders.Clear();

            // Headers obrigatórios
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer",
                    "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ1bmlxdWVfbmFtZSI6IkNvbnN1bHRvcmlhIE1lZGhpdmVyIC0gTWljaGVsZSBTb3V6YSIsImVtYWlsIjoiIiwiaWRfdXN1YXJpbyI6IjEyNzIiLCJsb2dpbl91c3VhcmlvIjoidXNybWVkaGl2ZXIwMiIsInRpcG9fdG9rZW4iOiJBRCIsIm5vbWVfdXN1YXJpbyI6IkNvbnN1bHRvcmlhIE1lZGhpdmVyIC0gTWljaGVsZSBTb3V6YSIsImVtYWlsX3VzdWFyaW8iOiIiLCJuYmYiOjE3NTk0MjAxNDgsImV4cCI6MTc1OTQyMzc0OCwiaWF0IjoxNzU5NDIwMTQ4fQ.7oCjeYvVg9tMqP_ypGnY8tc4ze6cF1TEONnf7qROyHo");

            _httpClient.DefaultRequestHeaders.Add("X-O4ddoc-Api-Key",
                "wypnvoexpyjtltsnwiinifflfefuxffrtahsjserogsriawypcidngeqqfeueimphbxpfndwzfwozjytmvkjomxdulhwpzjsjgmkdfaeizxauqarbyzsdcsukzjwqhis");

            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Add("Accept", "text/plain, */*");

            _httpClient.DefaultRequestHeaders.Add("Origin", "https://hmlo4ddoc.omint.com.br");
            _httpClient.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/140.0.0.0 Safari/537.36");
            _httpClient.DefaultRequestHeaders.Connection.Add("keep-alive");

            var response = await _httpClient.PostAsync(urlDestino, content);
            var result = await response.Content.ReadAsStringAsync();

            return Ok(new
            {
                sucesso = response.IsSuccessStatusCode,
                statusCode = response.StatusCode,
                resultado = result
            });
        }


    }
}
