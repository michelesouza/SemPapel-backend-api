using System.ComponentModel.DataAnnotations;

namespace AtendimentoSemPapel.WebApi.Dtos.Requests
{
    /// <summary>
    /// Dado um refresh token, gera um novo jwt token, se o refresh token não tiver expirado
    /// </summary>
    public class RenovarJwtTokenDto
    {
        [Required]
        public Guid RefreshToken { get; set; }

        [Required]
        public string Login { get; set; }
    }
}
