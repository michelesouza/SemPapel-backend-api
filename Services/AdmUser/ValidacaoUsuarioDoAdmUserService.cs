using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.AdmUser.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;
using AtendimentoSemPapel.WebApi.Utils.DefaultCache.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.DefaultLogger.Interfaces;
using System.Reflection;

namespace AtendimentoSemPapel.WebApi.Services.AdmUser
{
    public class ValidacaoUsuarioDoAdmUserService : IValidacaoUsuarioDoAdmUserService
    {
        #region Propriedades

        private readonly IAdmUserRepo _admUserRepo;
        private readonly VariaveisAmbiente _variaveisAmbiente;
        private readonly IDefaultAppLogger _logger;
        private readonly IDefaultAppCache _cache;

        #endregion


        #region Construtor

        public ValidacaoUsuarioDoAdmUserService(
            IAdmUserRepo admUserRepo,
            VariaveisAmbiente variaveisAmbiente,
            IDefaultAppLogger logger
            , IDefaultAppCache cache
        )
        {
            _admUserRepo = admUserRepo;
            _variaveisAmbiente = variaveisAmbiente;
            _logger = logger;
            _cache = cache;
        }

        #endregion


        #region Métodos públicos

        public async Task<DadosUsuarioDto?> ExtrairUsuarioPelosGruposAdmUser(string login)
        {
            var nomeAplicacao = Assembly.GetEntryAssembly()?.GetName().Name;
            var keyNoCache = $"{nomeAplicacao}:dadosgruposadmuser:{login}";
            var existeNoCache = await _cache.Get<DadosUsuarioDto>(keyNoCache);
            if (existeNoCache != null)
            {
                _logger.Info($"Dados de grupos AdmUser encontrados no cache: {login} na key {keyNoCache}, valor recuperado do cache");
                return existeNoCache;
            }
            var idAplicacaoAdmUser = int.Parse(_variaveisAmbiente.ADMUSER_ID_APLICACAO!);
            var gruposAdmUser = await _admUserRepo.ObterDadosUsuarioPorGruposAdmUser(idAplicacaoAdmUser, login);
            if (gruposAdmUser?.Any() != true)
                return null;

            var objetosAdmUser = await _admUserRepo.ObterObjetosUsuarioAdmUser(idAplicacaoAdmUser, login);

            var primeiroGrupo = gruposAdmUser.First();
            var dados = new DadosUsuarioDto(
                id: primeiroGrupo.id_Usuario,
                login: primeiroGrupo.ds_Login,
                nome: primeiroGrupo.ds_Nome,
                email: primeiroGrupo.ds_Email,

                permissoes: objetosAdmUser?.ToDictionary(
                    objeto => objeto.id_Objeto.ToString(),
                    objeto => objeto.ds_Apelido
                ),


                grupos: gruposAdmUser.ToDictionary(
                    grupo => grupo.id_Grupo.ToString(),
                    grupo => grupo.ds_Grupo
                )
            );


            var tempoManterCacheDadosLogin = _variaveisAmbiente.ObterValorPelaKey("ADMUSER_MINUTOS_MANTER_CACHE_DADOS_LOGIN");
            var cacheMinutos = string.IsNullOrEmpty(tempoManterCacheDadosLogin) ? 5 : int.Parse(tempoManterCacheDadosLogin);
            await _cache.Set(keyNoCache, dados, TimeSpan.FromMinutes(cacheMinutos));

            return dados;
        }

        #endregion
    }
}
