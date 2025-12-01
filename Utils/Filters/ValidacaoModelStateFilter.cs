using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Utils.Filters;

/// <summary>
/// Usado para criar resposta padrão em caso de erro de validação
/// </summary>
public class ValidacaoModelStateFilter : IAsyncResultFilter
{
    #region Métodos públicos

    public async Task OnResultExecutionAsync(ResultExecutingContext filterContext, ResultExecutionDelegate next)
    {
        if (!filterContext.ModelState.IsValid)
        {
            var errorResult = new RespostaPadraoApiDto<object>(new List<string>() { CodigosErros.ERROS_VALIDACAO });

            var errorListValidation = filterContext.ModelState
                .Where(w => w.Value != null && w.Value.Errors.Any())
                .Select(s =>
                    s.Value != null ?
                        $"{s.Key} - {string.Join('|', s.Value.Errors.Select(s => s.ErrorMessage))}"
                        :
                        string.Empty
                )
                .Where(w => !string.IsNullOrEmpty(w));

            errorResult.Erros.AddRange(errorListValidation);

            filterContext.Result = new BadRequestObjectResult(errorResult);
        }
        await next();
    }

    #endregion
}
