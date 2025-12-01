using AtendimentoSemPapel.WebApi.Models.Beneficiario;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [ApiController]
    [Route("api")]
    [Produces("application/json")]
    [AllowAnonymous]
    public class BeneficiarioController : ControllerBase
    {
        private readonly IBeneficiarioRepository _beneficiarioRepository;
        public BeneficiarioController(IBeneficiarioRepository beneficiarioRepository)
        {
            _beneficiarioRepository = beneficiarioRepository;

        }

        [HttpGet("beneficiario")]
        [ProducesResponseType(type: typeof(IEnumerable<dynamic>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBenefiario([FromQuery] BeneficiarioFilter beneficiario)
        {
            var result = await _beneficiarioRepository.GetBeneficiario(beneficiario);
            return Ok(result);
        } 
        
        [HttpGet("Elegibilidade")]
        [ProducesResponseType(type: typeof(IEnumerable<dynamic>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBenefiarioElegibilidade([FromQuery] Elegibilidade elegibilidade)
        {
            var result = await _beneficiarioRepository.GetElegibilidade(elegibilidade);
            return Ok(result);
        }
        
        [HttpGet("Elegibilidade-Detalhado")]
        [ProducesResponseType(type: typeof(IEnumerable<dynamic>), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetBenefiarioElegibilidadeDetalhe([FromQuery] ElegibilidadePlus elegibilidade)
        {
            var result = await _beneficiarioRepository.GetElegibilidadeDetalhe(elegibilidade);
            return Ok(result);
        }
    }
}
