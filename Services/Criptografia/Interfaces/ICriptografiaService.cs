namespace AtendimentoSemPapel.WebApi.Services.Criptografia.Interfaces;

public interface ICriptografiaService
{
    string Criptografar(string texto);
    string Descriptografar(string texto);
}
