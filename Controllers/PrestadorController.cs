using AtendimentoSemPapel.WebApi.Application.Services;
using AtendimentoSemPapel.WebApi.Dtos.Requests.Prestador;
using AtendimentoSemPapel.WebApi.Models.Prestador;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [ApiController]
    [Route("api/prestador")]
    [Produces("application/json")]
    [AllowAnonymous]
    public class PrestadorController : ControllerBase
    {
        public PrestadorController(IPrestadorRepository prestadorRepo, IAnaliseDeCoberturaAppSerice analiseDeCoberturaAppSerice)
        {
            _prestadorRepo = prestadorRepo;
            _analiseDeCoberturaAppSerice = analiseDeCoberturaAppSerice;
        }

        private readonly IPrestadorRepository _prestadorRepo;
        private readonly IAnaliseDeCoberturaAppSerice _analiseDeCoberturaAppSerice;
        [HttpGet("{identificacaoPrestador}")]
        [ProducesResponseType(type: typeof(int), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetPrestadorProgramaAtivo(string identificacaoPrestador)
        {
            try
            {
                var result = await _prestadorRepo.GetPrestadorProgramaAtivo(identificacaoPrestador);
                return Ok(result);
            }
            catch (System.Exception ex)
            {

                return BadRequest(new { error = $"{ex.Message} /n {ex?.StackTrace} /n {ex.Data}" });
            }
        }


        [HttpGet("medicos")]
        [ProducesResponseType(type: typeof(int), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetMedicos([FromQuery] string identificacaoPrestador, [FromQuery] string ufPrestador, [FromQuery] string? crmMedico, [FromQuery] string? nomeMedico)
        {
            var result = await _prestadorRepo.GetMedicos(identificacaoPrestador, ufPrestador, nomeMedico, crmMedico);
            return Ok(result);
        }

        [HttpGet("procedimentos")]
        [ProducesResponseType(type: typeof(int), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetProcedimentos([FromQuery] PrestadorFilter prestadorFilter, [FromQuery] string cd_beneficiario)
        {
            var result = await _prestadorRepo.GetProcedimentosAsync(prestadorFilter, cd_beneficiario);
            var query = (from r in result
                          select new
                          {
                              cd_externo = r.cd_externo.Trim(),
                              ds_externo = r.ds_externo.Trim(),
                          })
                .DistinctBy(x => x.cd_externo)
                .ToList();

            return Ok(query.ToList());
        }

        [HttpGet("analise-cobertura")]
        [ProducesResponseType(type: typeof(int), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAnaliseCobertura([FromQuery] AnaliseDeCoberturaRequest analise)
        {
            var result = await _prestadorRepo.GetAnaliseCobertura(analise);
            return Ok(result);
        }


        [HttpGet("historico-medico-procedimento")]
        [ProducesResponseType(type: typeof(int), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetHistoricoMedicoProcedimentos([FromQuery] int cd_prestador)
        {
            var result = await _prestadorRepo.GetHistoricoMedicoProcedimentos(cd_prestador);
            return Ok(result);
        }

    }
}
