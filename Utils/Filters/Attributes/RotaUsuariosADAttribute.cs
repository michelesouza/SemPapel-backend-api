using Microsoft.AspNetCore.Mvc.Filters;

namespace AtendimentoSemPapel.WebApi.Utils.Filters.Attributes;

/// <summary>
/// Usamos esse attribute para marcar as rotas que só podem ser acessadas por usuários do AD
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class RotaUsuariosADAttribute : Attribute, IFilterMetadata
{
    public string[] GruposDoAdmUser { get; set; } = Array.Empty<string>();
    public string[] ObjetosDoAdmUser { get; set; } = Array.Empty<string>();

    public RotaUsuariosADAttribute(string[]? gruposDoAdmUser = null, string[]? objetosDoAdmUser = null)
    {
        GruposDoAdmUser = gruposDoAdmUser ?? Array.Empty<string>();
        ObjetosDoAdmUser = objetosDoAdmUser ?? Array.Empty<string>();
    }
}
