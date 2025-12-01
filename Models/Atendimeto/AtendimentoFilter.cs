using System.ComponentModel.DataAnnotations;

namespace AtendimentoSemPapel.WebApi.Models.Atendimeto;
public class AtendimentoFilter
{
    [Required(ErrorMessage = "O cd_prestador do prestador é obrigatório.")]
    public string cd_prestador { get; set; }
    public string? dataInicio { get; set; }
    public string? dataFim { get; set; }
    public string? numeroGuia { get; set; }
    public string? carteirinha { get; set; }
    public string? TipoGuia { get; set; }
    public bool? isToken { get; set; }
}
