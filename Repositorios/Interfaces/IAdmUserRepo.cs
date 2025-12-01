using AtendimentoSemPapel.WebApi.Models.AdmUser;

namespace AtendimentoSemPapel.WebApi.Repositorios.Interfaces
{

    /// <summary>
    /// Acessar camada de dados sob domínio do AdmUser (geralmente chamando serviços O4D)
    /// </summary>
    public interface IAdmUserRepo
    {
        Task<IEnumerable<UsuarioGrupoAdmUserModel>?> ObterDadosUsuarioPorGruposAdmUser(int idAplicacao, string apelidoUsuarioNoAdmUser);
        Task<IEnumerable<ObjetoAdmUserModel>?> ObterObjetosUsuarioAdmUser(int idAplicacao, string apelidoUsuarioNoAdmUser);
        Task<DadosUsuario> ObterDadosUsuarioAdmUser(string? ds_Apelido, decimal? id_Usuario, decimal? id_Grupo, decimal? id_Objeto,
            string? ds_Nome, string? ds_Email, int? nr_Ramal, string? ds_Descricao, bool? in_Ativo, decimal? id_ObjetoPai, decimal? id_Aplicacao, string? cd_depto, string? cd_pa);
    }
}
