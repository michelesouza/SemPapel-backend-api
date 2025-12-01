namespace AtendimentoSemPapel.WebApi.Models.AdmUser
{
    public class DadosUsuario
    {
        public decimal id_Usuario { get; set; }
        public decimal id_UsuarioTipo { get; set; }
        public string ds_Nome { get; set; }
        public string ds_Apelido { get; set; }
        public string ds_Email { get; set; }
        public int nr_Ramal { get; set; }
        public string ds_Descricao { get; set; }
        public bool in_Ativo { get; set; }
        public int nr_Dependencia { get; set; }
        public string cd_depto { get; set; }
        public string ds_depto { get; set; }
        public string cd_pa { get; set; }
        public string ds_pa { get; set; }
    }
}
