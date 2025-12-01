
namespace AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;

public interface IDefaultAppLogger
{
    /// <summary>
    /// Trace de info, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="messageParams"></param>
    void Info(string message, params object[] messageParams);

    /// <summary>
    /// Trace de info, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <typeparam name="T0"></typeparam>
    /// <typeparam name="T1"></typeparam>
    /// <typeparam name="T2"></typeparam>
    /// <param name="messageTemplate"></param>
    /// <param name="propertyValue0"></param>
    /// <param name="propertyValue1"></param>
    /// <param name="propertyValue2"></param>
    void Info<T0, T1, T2>(string messageTemplate, T0 propertyValue0, T1 propertyValue1, T2 propertyValue2);
    

    /// <summary>
    /// Trace de debug, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="messageParams"></param>
    void Debug(string message, params object[] messageParams);
    

    /// <summary>
    /// Trace de debug, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <typeparam name="T0"></typeparam>
    /// <typeparam name="T1"></typeparam>
    /// <typeparam name="T2"></typeparam>
    /// <param name="messageTemplate"></param>
    /// <param name="propertyValue0"></param>
    /// <param name="propertyValue1"></param>
    /// <param name="propertyValue2"></param>
    void Debug<T0, T1, T2>(string messageTemplate, T0 propertyValue0, T1 propertyValue1, T2 propertyValue2);
    
    /// <summary>
    /// Trace de warning, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="ex"></param>
    /// <param name="messageParams"></param>
    void Warn(string message, Exception? ex = null, params object[] messageParams);
    
    /// <summary>
    /// Trace de warning, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <typeparam name="T0"></typeparam>
    /// <typeparam name="T1"></typeparam>
    /// <typeparam name="T2"></typeparam>
    /// <param name="messageTemplate"></param>
    /// <param name="propertyValue0"></param>
    /// <param name="propertyValue1"></param>
    /// <param name="propertyValue2"></param>
    void Warn<T0, T1, T2>(string messageTemplate, T0 propertyValue0, T1 propertyValue1, T2 propertyValue2);
    
    /// <summary>
    /// Trace de error, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <param name="ex"></param>
    /// <param name="message"></param>
    void Error(Exception ex, string message);
    
    /// <summary>
    /// Trace de error, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="ex"></param>
    /// <param name="messageParams"></param>
    void Error(string message, Exception? ex, params object[] messageParams);
    
    /// <summary>
    /// Trace de error, padrão é logar no ApplicationInsights ou console em caso de debug.
    /// </summary>
    /// <typeparam name="T0"></typeparam>
    /// <typeparam name="T1"></typeparam>
    /// <typeparam name="T2"></typeparam>
    /// <param name="messageTemplate"></param>
    /// <param name="propertyValue0"></param>
    /// <param name="propertyValue1"></param>
    /// <param name="propertyValue2"></param>
    void Error<T0, T1, T2>(string messageTemplate, T0 propertyValue0, T1 propertyValue1, T2 propertyValue2);
}
