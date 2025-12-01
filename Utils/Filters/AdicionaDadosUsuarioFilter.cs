using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Dtos.RespostaPadrao;
using AtendimentoSemPapel.WebApi.Services.Criptografia.Interfaces;
using AtendimentoSemPapel.WebApi.Services.Jwt.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Extensions;
using AtendimentoSemPapel.WebApi.Utils.Filters.Attributes;
using AtendimentoSemPapel.WebApi.Utils.Http.Interfaces;

namespace AtendimentoSemPapel.WebApi.Utils.Filters;

/// <summary>
/// Usado para adicionar o usuário logado na requisição atual, em caso de autenticação via JWT com token Microsoft Azure AD <br/>
/// ou outro tipo de identificação de usuário.
/// </summary>
public class AdicionaDadosUsuarioFilter : IAsyncActionFilter
{
    #region Propriedades

    private readonly IDefaultAppLogger _logger;
    private readonly IRequisicaoAtual _requisicaoAtual;
    private readonly IGeradorTokenJwtService _geradorTokenJwtService;
    private readonly ICriptografiaService _criptografiaService;

    #endregion


    #region Construtores

    public AdicionaDadosUsuarioFilter(
        IDefaultAppLogger appLog,
        IRequisicaoAtual requisicaoAtual,
        IGeradorTokenJwtService geradorTokenJwtService,
        ICriptografiaService criptografiaService
    )
    {
        _logger = appLog;
        _requisicaoAtual = requisicaoAtual;
        _geradorTokenJwtService = geradorTokenJwtService;
        _criptografiaService = criptografiaService;
    }

    #endregion


    #region Métodos públicos

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // se a rota é allow anonymous, segue
        var rotaEhAnomima = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any();
        if (rotaEhAnomima)
        {
            _logger.Info($"Rota é anônima, segue. Usuário não logado.");
            // prossegue com a requisição
            await next.Invoke();
        }
        else
        {
            var usuarioLogadoOk = await SetUsuarioLogado(context);
            if (!usuarioLogadoOk)
            {
                LogErro($"Usuário não logado. Rota não é anônima e não foi possível obter dados do usuário.");
                context.Result = CriarRespostaErro(CodigosErros.DADOS_INVALIDOS_PARA_AUTENTICACAO, isUnauthorized: true);
                return; // erro já foi gerado, não prossegue com a requisição
            }

            // chegando aqui, usuário está logado e temos dados na requisição atual
            var usuarioLogado = _requisicaoAtual.GetUsuarioLogado()!;

            var isRotaParaUsuariosAD = context.Filters.Any(a => a is RotaUsuariosADAttribute);

            // se a rota é para usuários AD, verificar os grupos e objetos a ela associados
            if (isRotaParaUsuariosAD)
            {
                var gruposDePermissaoValidos = ValidarGruposDePermissao(context, usuarioLogado);
                if (!gruposDePermissaoValidos)
                    return; // erro já foi gerado, não prossegue com a requisição

                var objetosDePermissaoValidos = ValidarObjetosPermissao(context, usuarioLogado);
                if (!objetosDePermissaoValidos)
                    return; // erro já foi gerado, não prossegue com a requisição
            }

            // prossegue com a requisição
            await next.Invoke();
        }
    }

    #endregion


    #region Métodos privados

    private void LogErro(string mensagem)
    {
        _logger.Error(new Exception(mensagem), mensagem);
    }

    private static IActionResult CriarRespostaErro(string erro, bool isUnauthorized = false)
    {
        if (isUnauthorized)
            return new UnauthorizedObjectResult(new RespostaPadraoApiDto<object>(new List<string>() { erro }));

        return new BadRequestObjectResult(new RespostaPadraoApiDto<object>(new List<string>() { erro }));
    }

    private async Task<bool> SetUsuarioLogado(ActionExecutingContext context)
    {
        // Se o Bearer for nulo, não tem usuário logado
        var jwtToken = context.HttpContext.Request.GetAuthorizationHeaderJwtValue();
        if (string.IsNullOrEmpty(jwtToken))
        {
            LogErro($"Token JWT não informado. Usuário não logado.");
            return false;
        }

        // validar bearer
        var tokenValido = _geradorTokenJwtService.ValidarToken(jwtToken);
        if (!tokenValido)
        {
            LogErro($"Token JWT inválido. Usuário não logado.");
            return false;
        }

        var tipoToken = _geradorTokenJwtService.ObterTipoToken(jwtToken);

        switch (tipoToken)
        {
            case Enums.TiposJwtInternoEnum.AD:
                throw new NotImplementedException("Tipo de login não implementado nessa aplicação");

            case Enums.TiposJwtInternoEnum.Busster:    
                throw new NotImplementedException("Tipo de login não implementado nessa aplicação");
        }

        return await Task.FromResult(false);
    }

    /// <summary>
    /// Se a rota tem grupos associados, se o usuário tem os grupos necessários para acessar a rota <br/>
    /// Geralmente aqui falamos de grupos do AdmUser
    /// </summary>
    /// <param name="context"></param>
    /// <param name="usuarioLogado"></param>
    /// <returns></returns>
    private bool ValidarGruposDePermissao(ActionExecutingContext context, DadosUsuarioDto usuarioLogado)
    {
        var gruposNecessarios = context.Filters.OfType<RotaUsuariosADAttribute>().FirstOrDefault()?.GruposDoAdmUser;
        if (gruposNecessarios?.Any() == true)
        {
            // tendo grupos na rota, o usuário tem que ter os grupos associados
            // busca por id do grupo
            var usuarioTemGruposNecessarios = usuarioLogado.Grupos.Any(a =>
                gruposNecessarios.Contains(a.Key, StringComparer.InvariantCultureIgnoreCase)
            );
			
			// busca pela descrição, pois, aceitamos o nome do grupo
			if (!usuarioTemGruposNecessarios)
			{
				usuarioTemGruposNecessarios = usuarioLogado.Grupos.Any(a =>
					gruposNecessarios.Contains(a.Value, StringComparer.InvariantCultureIgnoreCase)
				);
			}			
			
            // não tendo os grupos, retorna erro
            if (!usuarioTemGruposNecessarios)
            {
                LogErro($"Usuário não tem os grupos necessários para acessar a rota. Grupos necessários: {string.Join(", ", gruposNecessarios)}");
                context.Result = CriarRespostaErro(CodigosErros.USUARIO_NAO_TEM_PERMISSAO_PARA_ACESSAR_ROTA, isUnauthorized: false);
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Se a rota tem objetos associados, se o usuário tem os objetos necessários para acessar a rota <br/>
    /// Geralemnte aqui falamos de objetos do AdmUser
    /// </summary>
    /// <param name="context"></param>
    /// <param name="usuarioLogado"></param>
    /// <returns></returns>
    private bool ValidarObjetosPermissao(ActionExecutingContext context, DadosUsuarioDto usuarioLogado)
    {
        var objetosNecessarios = context.Filters.OfType<RotaUsuariosADAttribute>().FirstOrDefault()?.ObjetosDoAdmUser;
        if (objetosNecessarios?.Any() == true)
        {
            // tendo objetos na rota, o usuário tem que ter os objetos associados
            // busca por id do objeto
            var usuarioTemObjetosNecessarios = usuarioLogado.Permissoes.Any(a =>
                objetosNecessarios.Contains(a.Key, StringComparer.InvariantCultureIgnoreCase)
            );

            // busca pela descrição, pois, aceitamos o nome do objeto
            if (!usuarioTemObjetosNecessarios)
            {
                usuarioTemObjetosNecessarios = usuarioLogado.Permissoes.Any(a =>
                    objetosNecessarios.Contains(a.Value, StringComparer.InvariantCultureIgnoreCase)
                );
            }

            // não tendo os objetos, retorna erro
            if (!usuarioTemObjetosNecessarios)
            {
                LogErro($"Usuário não tem os objetos necessários para acessar a rota. Objetos necessários: {string.Join(", ", objetosNecessarios)}");
                context.Result = CriarRespostaErro(CodigosErros.USUARIO_NAO_TEM_PERMISSAO_PARA_ACESSAR_ROTA, isUnauthorized: false);
                return false;
            }
        }

        return true;
    }

    #endregion
}
