using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AtendimentoSemPapel.WebApi.Controllers.Base;
using AtendimentoSemPapel.WebApi.Dtos.Requests;
using AtendimentoSemPapel.WebApi.Dtos.Responses;
using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;
using AtendimentoSemPapel.WebApi.Services.Jwt.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Enums;
using AtendimentoSemPapel.WebApi.Services.AdmUser.Interfaces;
using AtendimentoSemPapel.WebApi.Services.ImagemAcao.Interfaces;

namespace AtendimentoSemPapel.WebApi.Controllers;
[AllowAnonymous]
[Route("api/[controller]")]
[ApiController]
public class AutenticacaoController : BaseControllerComCors
{
    #region Propriedades

    private readonly IGeradorTokenJwtService _geradorJwtToken;
    private readonly IAzureADJwtLoginService _azureADJwtLoginService;
    private readonly IValidacaoUsuarioDoAdmUserService _validacaoUsuarioDoAdmUserService;
    private readonly IValidacaoImagemAcaoQueryStringService _validacaoImagemAcaoQueryStringService;
    private readonly IValidacaoBussterQueryStringService _validacaoBussterQueryStringService;
    #endregion


    #region Construtores

    public AutenticacaoController(
       IRequisicaoAtual requisicaoAtual,
            IGeradorTokenJwtService geradorJwtToken
            , IAzureADJwtLoginService azureADJwtLoginService
            , IValidacaoUsuarioDoAdmUserService validacaoUsuarioDoAdmUserService
            , IValidacaoBussterQueryStringService validacaoBussterQueryStringService
        ) : base(requisicaoAtual)
    {

        _geradorJwtToken = geradorJwtToken;
        _azureADJwtLoginService = azureADJwtLoginService;
        _validacaoUsuarioDoAdmUserService = validacaoUsuarioDoAdmUserService;
        _validacaoBussterQueryStringService = validacaoBussterQueryStringService;
    }

    #endregion


    #region Métodos públicos

    /// <summary>HTTPPOST /api/Autenticacao/gerar-token/busster</summary>
    /// <remarks>Rota: /api/Autenticacao/gerar-token/busster</remarks>

    [HttpPost("gerar-token/busster")]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<GeracaoTokenJwtInternoDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(RespostaPadraoApiDto<object>), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> LoginBusster([FromBody] AutenticacaoPorBussterUrlDto request)
    {
        var bussterValido = await _validacaoBussterQueryStringService.ExtrairUsuarioPelaQueryStringBusster(request.BussterUrl);

        if (bussterValido == null)
        {
            _requisicaoAtual.SetErro(CodigosErros.USUARIO_NAO_ENCONTRADO);
            return CriarResposta<object>(new { });
        }

        var result = await _geradorJwtToken.GerarRespostaAutenticacao(bussterValido, Utils.Enums.TiposJwtInternoEnum.Busster);
        return CriarResposta(result);
    }


    #endregion
}