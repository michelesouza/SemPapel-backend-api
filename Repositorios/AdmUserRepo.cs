using AtendimentoSemPapel.WebApi.Models.AdmUser;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;
using AtendimentoSemPapel.WebApi.Services.O4d.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Repositorios
{
    public class AdmUserRepo : IAdmUserRepo
    {
        #region Propriedades

        private readonly IO4dGatewayOptionsFactory _o4dGatewaytFactory;
        private readonly VariaveisAmbiente _variaveisAmbiente;

        #endregion


        #region Construtor

        public AdmUserRepo(
            IO4dGatewayOptionsFactory o4DGatewayOptionsFactory,
            VariaveisAmbiente variaveisAmbiente
        )
        {
            _o4dGatewaytFactory = o4DGatewayOptionsFactory;
            _variaveisAmbiente = variaveisAmbiente;
        }

        #endregion


        #region Métodos públicos

        public async Task<IEnumerable<UsuarioGrupoAdmUserModel>?> ObterDadosUsuarioPorGruposAdmUser(int idAplicacao, string apelidoUsuarioNoAdmUser)
        {
            var o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_OBTER_DADOS_USUARIO_GRUPO_ADM_USER")!;

            return await _o4dGatewaytFactory.Executar<UsuarioGrupoAdmUserModel>(o4dCodServico, new Dictionary<string, object?>()
            {
                { "aplicacao", idAplicacao },
                { "ds_login", apelidoUsuarioNoAdmUser }
            });
        }

        public async Task<IEnumerable<ObjetoAdmUserModel>?> ObterObjetosUsuarioAdmUser(int idAplicacao, string apelidoUsuarioNoAdmUser)
        {
            var o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_OBTER_OBJETOS_USUARIO_ADM_USER")!;

            return await _o4dGatewaytFactory.Executar<ObjetoAdmUserModel>(o4dCodServico, new Dictionary<string, object?>()
            {
                { "id_Aplicacao", idAplicacao },
                { "ds_Usuario", apelidoUsuarioNoAdmUser }
            });
        }

        public async Task<DadosUsuario> ObterDadosUsuarioAdmUser(string? ds_Apelido, decimal? id_Usuario, decimal? id_Grupo, decimal? id_Objeto,
            string? ds_Nome, string? ds_Email, int? nr_Ramal, string? ds_Descricao, bool? in_Ativo, decimal? id_ObjetoPai, decimal? id_Aplicacao, string? cd_depto, string? cd_pa)
        {
            var o4dCodServico = _variaveisAmbiente.ObterValorPelaKey("O4D_COD_SERVICO_OBTER_DADOS_USUARIO")!;

            var retorno = await _o4dGatewaytFactory.Executar<DadosUsuario>(o4dCodServico, new Dictionary<string, object?>()
            {
                { "ds_Apelido", ds_Apelido },
                { "id_Usuario", id_Usuario   },
                { "id_Grupo", id_Grupo },
                { "id_Objeto", id_Objeto },
                { "ds_Nome", ds_Nome },
                { "ds_Email", ds_Email },
                { "nr_Ramal", nr_Ramal },
                { "id_ObjetoPai", id_ObjetoPai },
                { "id_Aplicacao", id_Aplicacao },
                { "cd_depto", cd_depto },
                { "cd_pa", cd_pa }

            });

            return retorno.FirstOrDefault();
        }

        #endregion
    }
}
