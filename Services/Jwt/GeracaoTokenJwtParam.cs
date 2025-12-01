using AtendimentoSemPapel.WebApi.Utils.Enums;

namespace AtendimentoSemPapel.WebApi.Services.Jwt;
public record GeracaoTokenJwtParam(
       string NomeCompletoDoUsuario,
       string LoginUsuario,
       string Email,
       string IdUsuario,
       TiposJwtInternoEnum TipoToken,
       string? QuerystringUsadaNaGeracaoDoToken = null,
       string? TokenIA = null,
       string? UsuarioIA = null
   );