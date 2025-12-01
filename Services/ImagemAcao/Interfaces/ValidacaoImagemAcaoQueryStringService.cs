using AtendimentoSemPapel.WebApi.Dtos.Requests;
using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultCache.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;
using System.Reflection;

namespace AtendimentoSemPapel.WebApi.Services.ImagemAcao.Interfaces
{
    public class ValidacaoImagemAcaoQueryStringService : IValidacaoImagemAcaoQueryStringService
    {
        #region Propriedades

        private readonly IAdmUserRepo _admUserRepo;
        private readonly IDefaultAppLogger _logger;
        private readonly VariaveisAmbiente _variaveisAmbiente;
        private readonly IDefaultAppCache _cache;

        #endregion

        #region Construtor

        public ValidacaoImagemAcaoQueryStringService(
            IAdmUserRepo admUserRepo,
            IDefaultAppLogger logger,
            VariaveisAmbiente variaveisAmbiente
            , IDefaultAppCache cache
        )
        {
            _admUserRepo = admUserRepo;
            _logger = logger;
            _variaveisAmbiente = variaveisAmbiente;
            _cache = cache;
        }

        #endregion

        #region Métodos Públicos
        public async Task<DadosUsuarioDto?> ExtrairUsuarioPelaQueryString(AutenticarImagemAcaoDto request)
        {
            if (request.TokenId == _variaveisAmbiente.TOKEN_IMAGEMACAO)
            {
                var nomeAplicacao = Assembly.GetEntryAssembly()?.GetName().Name;
                var keyNoCache = $"{nomeAplicacao}:ia:{request.DsUsuario}";
                var existeNoCache = await _cache.Get<DadosUsuarioDto>(keyNoCache);
                if (existeNoCache != null)
                {
                    _logger.Info($"Email encontrado no cache: {request.DsUsuario} na key {keyNoCache}, valor recuperado do cache");
                    return existeNoCache;
                }


                var idAplicacaoAdmUser = int.Parse(_variaveisAmbiente.ADMUSER_ID_APLICACAO!);

                var dadosLogin = await _admUserRepo.ObterDadosUsuarioAdmUser(request.DsUsuario, null, null, null, null, null, null, null, null, null, Convert.ToDecimal(_variaveisAmbiente.ID_APLICACAO), null, null);
                if (dadosLogin is null)
                    return null;

                var gruposAdmUser = await _admUserRepo.ObterDadosUsuarioPorGruposAdmUser(idAplicacaoAdmUser, request.DsUsuario);
                if (gruposAdmUser?.Any() != true)
                    return null;

                var objetosAdmUser = await _admUserRepo.ObterObjetosUsuarioAdmUser(idAplicacaoAdmUser, request.DsUsuario);

                var primeiroGrupo = gruposAdmUser.First();

                var dados = new DadosUsuarioDto(
                    id: Convert.ToInt16(dadosLogin.id_Usuario),
                    login: dadosLogin.ds_Email,
                    nome: dadosLogin.ds_Nome,
                    email: dadosLogin.ds_Email,
                    permissoes: objetosAdmUser?.ToDictionary(
                        objeto => objeto.id_Objeto.ToString(),
                        objeto => objeto.ds_Apelido
                    ),


                    grupos: gruposAdmUser.ToDictionary(
                        grupo => grupo.id_Grupo.ToString(),
                        grupo => grupo.ds_Grupo
                    )
                );

                var tempoManterCacheDadosLogin = _variaveisAmbiente.ObterValorPelaKey("MINUTOS_MANTER_CACHE_DADOS_LOGIN");
                var cacheMinutos = string.IsNullOrEmpty(tempoManterCacheDadosLogin) ? 5 : int.Parse(tempoManterCacheDadosLogin);
                await _cache.Set(keyNoCache, dados, TimeSpan.FromMinutes(cacheMinutos));

                return dados;
            }
            else { return null; }

        }

        #endregion
    }
}
