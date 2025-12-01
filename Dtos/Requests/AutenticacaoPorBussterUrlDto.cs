using System.ComponentModel.DataAnnotations;

namespace AtendimentoSemPapel.WebApi.Dtos.Requests;

/// <summary>
/// Quando o JWT dessa aplicação é gerado usando uma url busster padrão Omint <br/>
/// </summary>
public class AutenticacaoPorBussterUrlDto
{
    /// <summary>
    /// Valide antes se não está enviando uma URL encoded. <br/>
    /// </summary>
    [Required]
    public string BussterUrl { get; set; }
}
