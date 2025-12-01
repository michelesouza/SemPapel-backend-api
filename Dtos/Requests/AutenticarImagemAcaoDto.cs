using System.ComponentModel.DataAnnotations;

namespace AtendimentoSemPapel.WebApi.Dtos.Requests
{
    public class AutenticarImagemAcaoDto
    {
        [Required]
        public string TokenId { get; set; }

        public string DsUsuario { get; set; }
    }
}
