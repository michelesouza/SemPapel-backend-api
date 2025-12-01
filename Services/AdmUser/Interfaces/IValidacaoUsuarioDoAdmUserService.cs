using AtendimentoSemPapel.WebApi.Dtos;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Services.AdmUser.Interfaces
{
    /// <summary>
    /// Para os casos onde o usuário logado na requisição é um usuário do AD e usa dados do Adm User
    /// </summary>
    public interface IValidacaoUsuarioDoAdmUserService
    {
        /// <summary>
        /// Recuperar os dados do usuário do AD e validar se ele é um usuário do Adm User. <br/>
        /// Se retornar null, o usuário não é um usuário do Adm User <br/>
        /// Vai tentar extrair o usuário pelos grupos associados a ele no AdmUser pelo Id da aplicação nas variáveis de ambiente <br/>
        /// <see cref="VariaveisAmbiente.ADMUSER_ID_APLICACAO"/>
        /// </summary>
        /// <returns></returns>
        Task<DadosUsuarioDto?> ExtrairUsuarioPelosGruposAdmUser(string login);
    }
}
