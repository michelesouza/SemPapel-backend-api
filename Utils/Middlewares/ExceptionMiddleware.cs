using Microsoft.Data.SqlClient;
using System.Net;
using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;

namespace AtendimentoSemPapel.WebApi.Utils.Middlewares;

public class ExceptionMiddleware
{
    #region Propriedades

    private readonly RequestDelegate _next;
    private readonly IDefaultAppLogger _logger;
    private IRequisicaoAtual? RequisicaoAtual;

    #endregion


    #region Construtores



    #endregion


    #region Métodos públicos

    public ExceptionMiddleware(RequestDelegate next, IDefaultAppLogger appLog)
    {
        _next = next;
        _logger = appLog;
    }

    #endregion


    #region Métodos públicos

    public async Task Invoke(HttpContext context, IRequisicaoAtual requisicaoAtual)
    {
        RequisicaoAtual = requisicaoAtual;

        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }

    }

    #endregion


    #region Métodos privados

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var errorResult = new RespostaPadraoApiDto<object>(RequisicaoAtual!.GetErros());

        errorResult.Erros.Add(CodigosErros.ERRO_INTERNO);
        _logger.Error(ex, CodigosErros.ERRO_INTERNO);

        if (ex is SqlException)
        {
            // se a procedure está usando throw error com mensagem específica, se quiser propagar o exato erro da procedure, pode usar BUSINESS-Erro e descomentar aqui
            //if (ex.Message.Contains("BUSINESS-"))
            //{
            //    // erro de negócio
            //    errorResult.Erros.Add(ex.Message.Replace("BUSINESS-", ""));
            //    _logger.Warn("Erro de negócio");
            //}
        }

        string? jsonResult;

        context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
        jsonResult = System.Text.Json.JsonSerializer.Serialize(errorResult, new System.Text.Json.JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
        });

        context.Response.ContentType = "application/json";
        await context.Response.WriteAsync(jsonResult);
    }

    #endregion
}
