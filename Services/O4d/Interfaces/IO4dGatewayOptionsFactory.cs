namespace AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;

/// <summary>
/// Usada para criar a configuração do Gateway O4D e centralizar execução de serviços do Gateway O4D.
/// </summary>
public interface IO4dGatewayOptionsFactory
{
    GatewayO4D CriarConfig();

    /// <summary>
    /// Centralizar execução de serviços do Gateway O4D. <br/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="codigoServico"></param>
    /// <param name="parametros"></param>
    /// <returns></returns>
    Task<IEnumerable<T>?> Executar<T>(string codigoServico, Dictionary<string, object?> parametros);

    Task<T?> ExecutarUnicoResult<T>(string codigoServico, Dictionary<string, object?> parametros);
}