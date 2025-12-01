using System.ComponentModel.DataAnnotations;

namespace AtendimentoSemPapel.WebApi.Models.Prestador
{
    public class PrestadorFilter
    {
        [Required(ErrorMessage = "O cd_prestador do prestador é obrigatório.")]
        public string cd_prestador { get; set; }

        public string dt_atendimento { get; set; }

        public string? cd_externo { get; set; }

        public string? ds_externo { get; set; }
        public string? tp_rede { get; set; }

        public PrestadorFilter()
        {

        }
    }
}
