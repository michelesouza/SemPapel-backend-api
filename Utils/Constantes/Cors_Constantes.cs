namespace AtendimentoSemPapel.WebApi.Utils.Constantes;

public class Cors_Constantes
{
    public static readonly string[] CORS_METODOS_PERMITIDOS = new string[] { "GET", "POST", "PUT", "DELETE", "OPTIONS" };
    public const string NOME_CORS_POLICY = "CORS_Padrao";

    public static string[] GetOriginsCorsPermitidas(IConfiguration configuration)
    {
        var envVariavel = Environment.GetEnvironmentVariable("CORS_ORIGINS_PERMITIDAS");
        if (!string.IsNullOrEmpty(envVariavel))
        {
            return envVariavel.Split(',');
        }
        else
        {
            return configuration["CORS_ORIGINS_PERMITIDAS"]?.Split(',') ?? Array.Empty<string>();
        }
    }
}
