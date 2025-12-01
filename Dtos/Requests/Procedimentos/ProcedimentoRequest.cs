using System.ComponentModel.DataAnnotations;

namespace AtendimentoSemPapel.WebApi.Dtos.Requests.Procedimentos
{
    public class ProcedimentoRequest
    {
        [Required(ErrorMessage = "O cd_prestador do prestador é obrigatório.")]
        public string cd_prestador { get; set; }

        public string cd_tabela { get; set; }

        public string? cd_externo { get; set; }

        public string? ds_externo { get; set; }
    }
}
