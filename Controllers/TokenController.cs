using AtendimentoSemPapel.WebApi.Dtos.Responses.Guia;
using AtendimentoSemPapel.WebApi.Repositorios;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.Token;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers
{
    [ApiController]
    [Route("api/token")]
    [Produces("application/json")]
    [AllowAnonymous]
    public class TokenController : ControllerBase
    {
        public TokenController(ITokenService tokenService, ITokenRepository tokenRepository)
        {
            _tokenService = tokenService;
            _tokenReposotory = tokenRepository;
        }

        private readonly ITokenService _tokenService;   
        private readonly ITokenRepository _tokenReposotory;
   

        [HttpGet("token")]
        [ProducesResponseType(type: typeof(int), statusCode: StatusCodes.Status200OK)]
        [ProducesResponseType(statusCode: StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetToken(string user)
        {
            return Ok(await _tokenService.TokenValidoAsync(user));
        }

        [HttpGet("confirmar-token-beneficiario/{cd_beneficiario}/{token}")]
        public async Task<IActionResult> ConferirToken(string cd_beneficiario, string token)
        {
            var resposta = await _tokenReposotory.ConferirToken(cd_beneficiario, token);

            if (resposta.Count > 0)
            {
                return Ok(new
                {
                    Token = "Valido"
                });
            }

            return BadRequest(new
            {
                Token = "Invalido"
            });
        }
    }
}
