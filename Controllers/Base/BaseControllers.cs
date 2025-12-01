using Microsoft.AspNetCore.Mvc;
using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;

namespace AtendimentoSemPapel.WebApi.Controllers.Base;

/// <summary>
/// Classe base para todos os controllers da API.
/// </summary>
public class BaseControllers : ControllerBase
{
    #region Propriedades

    internal readonly IRequisicaoAtual _requisicaoAtual;

    #endregion

    #region Constructor

    public BaseControllers(IRequisicaoAtual requisicaoAtual)
    {
        _requisicaoAtual = requisicaoAtual;
    }

    #endregion

    #region Métodos internos

    /// <summary>
    /// Se a requisição atual tiver erros, retorna BadRequest com os erros, senão retorna Ok com o resultado
    /// </summary>
    /// <typeparam name="TResult"></typeparam>
    /// <param name="resultado"></param>
    /// <returns></returns>
    internal IActionResult CriarResposta<TResult>(TResult resultado)
    {
        if (_requisicaoAtual.TemErros())
        {
            return BadRequest(new RespostaPadraoApiDto<TResult>(_requisicaoAtual.GetErros()));
        }
        else
        {
            return Ok(new RespostaPadraoApiDto<TResult>(resultado));
        }
    }

    #endregion
}
