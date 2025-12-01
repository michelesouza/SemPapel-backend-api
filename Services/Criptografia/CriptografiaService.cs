using System.Security.Cryptography;
using System.Text;
using AtendimentoSemPapel.WebApi.Services.Criptografia.Interfaces;
using AtendimentoSemPapel.WebApi.Utils.Constantes;

namespace AtendimentoSemPapel.WebApi.Services.Criptografia;

public class CriptografiaService : ICriptografiaService
{
    #region Propriedades

    private readonly VariaveisAmbiente _variaveisAmbiente;

    #endregion


    #region Construtores

    public CriptografiaService(VariaveisAmbiente variaveisAmbiente)
    {
        _variaveisAmbiente = variaveisAmbiente;
    }

    #endregion


    #region Métodos Públicos

    public string Criptografar(string valorParaEncriptar)
    {
        byte[] clearBytes = Encoding.Unicode.GetBytes(valorParaEncriptar);
        using (Aes encryptor = Aes.Create())
        {
            IniciarEncriptor(encryptor);
            using MemoryStream ms = new();
            using (CryptoStream cs = new(ms, encryptor.CreateEncryptor(), CryptoStreamMode.Write))
            {
                cs.Write(clearBytes, 0, clearBytes.Length);
                cs.Close();
            }
            valorParaEncriptar = Convert.ToBase64String(ms.ToArray());
        }
        return valorParaEncriptar;
    }

    public string Descriptografar(string valorEncriptado)
    {
        byte[] cipherBytes = Convert.FromBase64String(valorEncriptado);
        using (Aes encryptor = Aes.Create())
        {
            IniciarEncriptor(encryptor);
            using MemoryStream ms = new();
            using (CryptoStream cs = new(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write))
            {
                cs.Write(cipherBytes, 0, cipherBytes.Length);
                cs.Close();
            }
            valorEncriptado = Encoding.Unicode.GetString(ms.ToArray());
        }
        return valorEncriptado;
    }

    #endregion

    #region Métodos privados

    private void IniciarEncriptor(Aes encryptor)
    {
        // Estamos usando o HKDF porque geralmente iremos usar esse fluxo para criptografar e descriptografar items simples como URLs, tokens, etc.
        // Se for usar para senhas, credenciais, etc, é recomendado usar o PBKDF2 (Rfc2898DeriveBytes) ou outro com mais iterações.
        var salt = Encoding.UTF8.GetBytes("Omint API Template");
        var pwd = Encoding.UTF8.GetBytes(_variaveisAmbiente.ObterValorPelaKey("KEY_CRIPTOGRAFIA"));
        var prk = HKDF.Extract(HashAlgorithmName.SHA256, pwd, salt);
        encryptor.Key = HKDF.Expand(HashAlgorithmName.SHA256, prk, 32);
        encryptor.IV = HKDF.Expand(HashAlgorithmName.SHA256, prk, 16);
    }

    #endregion
}
