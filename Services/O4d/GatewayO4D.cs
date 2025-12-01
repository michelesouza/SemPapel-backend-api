using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AtendimentoSemPapel.WebApi.Dtos.O4d;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Extensions;

namespace AtendimentoSemPapel.WebApi.Services.O4d;

public class GatewayO4D : IGatewayO4D
{
    #region Propriedades

    private readonly IRequisicaoAtual _requisicaoAtual;

    private static readonly string APPLICATION_JSON = "application/json";

    private readonly GatewayO4DConfiguracao _configOptions;
    private readonly HttpClient _httpClient;

    public string CodigoServicoGerarToken => _configOptions.CodigoServicoGerarToken;
    public string CodigoServicoGerarSessao => _configOptions.CodigoServicoGerarSessao;

    #endregion

    #region Construtor

    public GatewayO4D(GatewayO4DConfiguracao configOptions,
        IRequisicaoAtual requisicaoAtual)
    {
        _requisicaoAtual = requisicaoAtual;

        _configOptions = configOptions ??
            throw new TypeInitializationException(GetType().Name, new Exception("É necessário informar as opções de configuração. Utilize a classe GatewaySasConfigOptions."));

        _configOptions.Validar();

        _httpClient = new HttpClient();
    }

    #endregion

    #region Métodos públicos

    public async Task<SessaoLoginDto?> GerarSessao(
        List<RequisicaoParametroDto>? additionalParameters = null,
        bool usarSomenteEssesParametros = false
    )
    {
        var parametros = new List<RequisicaoParametroDto>();

        if (!usarSomenteEssesParametros)
        {
            // login enviando headers
            _httpClient.DefaultRequestHeaders.Add("X-Login", _configOptions.Usuario);
            _httpClient.DefaultRequestHeaders.Add("X-Senha", _configOptions.Senha);
        }

        if (additionalParameters != null && additionalParameters.Any())
        {
            parametros.AddRange(additionalParameters);
        }

        var token = await GerarToken(parametros);
        if (token?.Token == null)
            return new SessaoLoginDto();

        var session = await GerarSessao(parametros, token.Token);

        return session;
    }

    public async Task<U?> ExecutarServico<U>(RequisicaoComServicoBaseDto requestDTO)
    {
        var content = GetStringContent(requestDTO);
        return await ExecutarApi<U>(content);
    }

    //Para serviços REST que não devolvem um IEnumerable dentro do campo Resultado
    public async Task<U?> ExecutarServicoUnicoResult<U>(RequisicaoComServicoBaseDto requestDTO)
    {
        var content = GetStringContent(requestDTO);

        var result = await _httpClient.PostAsync(new Uri(_configOptions.UrlExecutarServico), content);

        var stringResult = await result.Content.ReadAsStringAsync();

        // se o serviço retornar erro, lança exceção
        if (!result.IsSuccessStatusCode)
            throw new HttpRequestException(
                $"Erro ao executar serviço. \n Http Status: {result.StatusCode} \n resposta do serviço: \n [{stringResult}]");

        var deserialized = JsonSerializer.Deserialize<U>(stringResult, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        });

        if (deserialized == null)
            return default;

        return deserialized;
    }

    #endregion


    #region Métodos privados

    private async Task<TokenLoginDto?> GerarToken(List<RequisicaoParametroDto> parameterList)
    {
        var dto = new RequisicaoComServicoBaseDto()
        {
            CodigoServico = CodigoServicoGerarToken,
            Parametros = parameterList
        };

        var result = await ExecutarServico<TokenLoginDto>(dto);

        return result;
    }

    private async Task<SessaoLoginDto?> GerarSessao(List<RequisicaoParametroDto> parameterList, string deserializedJsonToken)
    {
        var dto = new RequisicaoParaGerarSessaoDto()
        {
            CodigoServico = CodigoServicoGerarSessao,
            Token = deserializedJsonToken,
            Parametros = parameterList
        };

        var result = await ExecutarServico<SessaoLoginDto>(dto);

        return result;
    }

    private async Task<U?> ExecutarServico<U>(RequisicaoParaGerarSessaoDto requestDTO)
    {
        var content = GetStringContent(requestDTO);
        return await ExecutarApi<U>(content);
    }

    private StringContent GetStringContent<T>(T envio)
    {
        // Add application/json header
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(APPLICATION_JSON));

        // Serialize content
        var jsonEnviar = JsonSerializer.Serialize(envio, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        });
        var content = new StringContent(jsonEnviar, Encoding.UTF8, APPLICATION_JSON);
        return content;
    }

    private async Task<U?> ExecutarApi<U>(StringContent content)
    {
        var result = await _httpClient.PostAsync(new Uri(_configOptions.UrlExecutarServico), content);

        var stringResult = await result.Content.ReadAsStringAsync();

        // se o serviço retornar erro, lança exceção
        if (!result.IsSuccessStatusCode)
        {
            // se o retorno do O4D puder ser desserializado para a RespostaPadraoDto<object>, recupera a lista de erros e informa na requição atual
            // desde que não seja ERRO_INTERNO
            var jsonRespostaErro = stringResult.TryDesserialize<RespostaPadraoDto<object>>();
            if (jsonRespostaErro != null && jsonRespostaErro.Erros != null && jsonRespostaErro.Erros.Any())
            {
                var erros = jsonRespostaErro.Erros.Where(x => x != "ERRO_INTERNO").ToList();
                if (erros.Any())
                    _requisicaoAtual.SetErro(string.Join("\n", erros));
            }

            throw new HttpRequestException(
                $"Erro ao executar serviço. \n Http Status: {result.StatusCode} \n resposta do serviço: \n [{stringResult}]");
        }

        var deserialized = JsonSerializer.Deserialize<RespostaPadraoDto<U>>(stringResult, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            PropertyNameCaseInsensitive = true
        });

        if (deserialized == null)
            return default;

        return deserialized.Resultado;
    }

    #endregion
}