namespace AtendimentoSemPapel.WebApi.Models.AdmUser
{
    public class UsuarioGrupoAdmUserModel
    {
        public int id_Usuario { get; set; }
        public string ds_Login { get; set; }
        public int? cd_Usuario { get; set; }
        public string? ds_Nome { get; set; }
        public string? ds_Email { get; set; }
        public int id_Grupo { get; set; }
        public int? id_Aplicacao { get; set; }
        public string? ds_Aplicacao { get; set; }
        public string ds_Grupo { get; set; }
    }
}
