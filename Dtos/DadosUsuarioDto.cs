namespace AtendimentoSemPapel.WebApi.Dtos;
public class DadosUsuarioDto
{
    public int? Id { get; private set; }

    public string Login { get; private set; }

    public string? Nome { get; private set; }

    public string? Email { get; private set; }

    /// <summary>
    /// Permissões associadas ao usuário na requisição atual. <br/>
    /// Podem ser usados, por exemplo, objetos do AdmUser, { key => id objeto, value => apelido objeto }
    /// </summary>
    public Dictionary<string, string> Permissoes { get; private set; } = new();

    /// <summary>
    /// Grupos associados ao usuário na requisição atual. <br/>
    /// Podem ser usados, por exemplo, grupos do AdmUser, { key => id grupo, value => codigo grupo }
    /// </summary>
    public Dictionary<string, string> Grupos { get; private set; } = new();

    public string? UrlBusster { get; private set; }

    public DadosUsuarioDto()
    {

    }

    public DadosUsuarioDto(
        int? id,
        string login,
        string? nome,
        string? email,
        Dictionary<string, string>? permissoes = null,
        Dictionary<string, string>? grupos = null,
        string? urlBusster = null
        ) : this()
    {
        Id = id;
        Login = login;
        Nome = nome;
        Email = email;
        Permissoes = permissoes ?? new();
        Grupos = grupos ?? new();
        UrlBusster = urlBusster;
    }
}