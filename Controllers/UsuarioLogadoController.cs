using AtendimentoSemPapel.WebApi.Contracts;
using AtendimentoSemPapel.WebApi.Controllers.Base;
using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AtendimentoSemPapel.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuarioLogadoController : BaseControllerComCors
{
    #region Construtores

    private readonly IAdmUserWebRepo _repoAdmUser;

    public UsuarioLogadoController(
        IRequisicaoAtual requisicaoAtual, IAdmUserWebRepo repoAdmUser) : base(requisicaoAtual)
    {
        _repoAdmUser = repoAdmUser;
    }

    #endregion

    #region Métodos públicos

    [HttpGet]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<DadosUsuarioDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
    public IActionResult GetDadosUsuarioAtual()
    {
        var usuarioLogado = _requisicaoAtual.GetUsuarioLogado();
        if (usuarioLogado == null)
        {
            _requisicaoAtual.SetErro(CodigosErros.USUARIO_NAO_ENCONTRADO);
            return CriarResposta<object?>(usuarioLogado);
        }

        return CriarResposta(usuarioLogado);
    }

    /// <summary>HTTPPOST /api/UsuarioLogado/login</summary>
    /// <remarks>Autentica por login/senha e retorna um Bearer JWT.</remarks>
    [HttpGet("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromQuery] UsuarioLogadoLoginRequest body)
    {

        if (string.IsNullOrWhiteSpace(body?.Login) || string.IsNullOrWhiteSpace(body?.Senha))
        {
            _requisicaoAtual.SetErro(CodigosErros.ERRO_INTERNO);
            return CriarResposta<object?>(null);
        }

        var userOmint = await _repoAdmUser.ObterDadosUsuarioRotina(body);

        var url = await _repoAdmUser.ObterUrlBussterQuey((int)userOmint.IdOperacaoPerfilOmint, (int)userOmint.IdOperacaoPerfilVinculoOmint, userOmint.LoginUsuario);
        
        return CriarResposta(new
        {
            userOmint,
            url,
            cd_prestador = (userOmint.DsIdentificacaoVinculo ?? "")
                   .Split(" - ")[0]
                   .Trim()

    });
    }

    #endregion
}
