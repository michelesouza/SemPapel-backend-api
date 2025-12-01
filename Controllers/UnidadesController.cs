using AtendimentoSemPapel.WebApi.Application.Services;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Unidade;
using AtendimentoSemPapel.WebApi.Models;
using AtendimentoSemPapel.WebApi.Repositorios;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [ApiController]
    [Route("api")]
    [Produces("application/json")]
    [AllowAnonymous]
    public class UnidadeController : ControllerBase
    {
        public UnidadeController(
            IConfiguration configuration,
            ILogger<UnidadeController> logger,
            IUnidadeRepository unidadeRepo)
        {
            _logger = logger;
            _configuration = configuration;
            _unidadeRepo = unidadeRepo;
        }

        private ILogger<UnidadeController> _logger;
        private readonly IConfiguration _configuration;
        private readonly IUnidadeRepository _unidadeRepo;
        private readonly IUnidadeAppService _unidadeAppService;

        
        [HttpGet("Unidades")]
        [ProducesResponseType(type: typeof(IEnumerable<dynamic>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetUnidades([FromQuery] int cd_prestador, int? sr_unidade = null)
        {
            var result = await _unidadeRepo.GetByPrestadorAsync(cd_prestador, sr_unidade);
            return Ok(result);
        }

        [HttpPost("Unidades")]
        public async Task<ActionResult<UnidadeModel>> Post([FromBody] UnidadeRequest request)
        {
            var resp = await _unidadeAppService.CriarAsync(request);
            return Ok(resp);
        }

        [HttpDelete("Unidades")]
        public async Task<IActionResult> Delete([FromBody] int srUnidade)
        {
            var result = await _unidadeRepo.DeletarAsync(srUnidade);
            return Ok(result);
        }

    }
}
