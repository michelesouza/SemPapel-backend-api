    using AtendimentoSemPapel.Models.Guia;
using AtendimentoSemPapel.WebApi.Application.Services;
using AtendimentoSemPapel.WebApi.Models.Guia;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [AllowAnonymous]
    public class GuiasController : ControllerBase
    {
        private readonly IBeneficiarioRepository _beneficiarioRepository;
        private readonly IGuiaConsultaAppService _guiaConsultaAppService;
        private readonly IGuiaSpSadtAppService _guiaSpSadtAppService;

        public GuiasController(
          IGuiaAtendimentoRepository repository, IGuiaConsultaAppService guiaConsultaAppService, IGuiaSpSadtAppService guiaSpSadtAppService)
        {
            _repository = repository;
            _guiaConsultaAppService = guiaConsultaAppService;
            _guiaSpSadtAppService = guiaSpSadtAppService;
        }

        private readonly IGuiaAtendimentoRepository _repository;

        [HttpGet]
        [Route("api/guia-xml")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetGuiaXmlId([FromQuery] string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return BadRequest("O parâmetro 'id' é obrigatório.");

                var result = await _repository.GetXmlAsync(id);

            if (result == null)
                return NotFound();
            return Ok(result);

        }

        [HttpPost]
        [Route("api/salvar-dados-guia-consulta")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SalvarDadosGuia([FromBody] GuiaAtendimentoObj guiaAtendimento)
        {
            var result = await _repository.SalvarDadosGuiaConsulta(guiaAtendimento);
            //if (result == null)
            //    return NotFound();
            return Ok(new {status = "OK", mensagem = "200"});

        }

        [HttpPost]
        [Route("api/salvar-dados-guia-spsadt")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SalvarDadosGuiaSpsadt([FromBody] GuiaAtendimentoObj guiaAtendimento)
        {
     
            var result = await _repository.SalvarDadosGuiaSpspsadt(guiaAtendimento);

            if (result == null)
                return NotFound();
            return Ok(result);

        }

        [HttpPost]
        [Route("api/salvar-dados-guia-honorarios")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SalvarDadosGuiaHonorarios([FromBody] GuiaAtendimentoObj guiaAtendimento)
        {

            var result = await _repository.SalvarDadosGuiaHonorarios(guiaAtendimento);

            if (result == null)
                return NotFound();
            return Ok(result);

        }


        [HttpPost]
        [Route("api/salvar-dados-guia-odonto")]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> SalvarDadosGuiaOdonto([FromBody] GuiaAtendimentoObj guiaAtendimento)
        {

            var result = await _repository.SalvarDadosGuiaOdonto(guiaAtendimento);

            if (result == null)
                return NotFound();
            return Ok(result);

        }
        
        [HttpDelete]
        [Route("api/guias")]
        [ProducesResponseType(type: typeof(int), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeletaGuiaAsync([FromQuery] GuiaFilterDto guia)
        {
            var result = await _repository.DeletaGuiaAsync(guia);
            return Ok(result);
        }

    }
}
