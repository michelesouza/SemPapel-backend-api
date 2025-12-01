using System.ComponentModel.DataAnnotations;

namespace AtendimentoSemPapel.WebApi.Dtos.Requests;

/// <summary>
/// Quando a UI envia um token do Azure AD para ser validado <br/>
/// Gerado usando msal.js apondanto para o AD da Omint.
/// </summary>
public class AutenticacaoPorTokenIdAzureADDto
{
    [Required]
    public string TokenId { get; set; }
}
