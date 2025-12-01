using System.Text.Json;
using AtendimentoSemPapel.WebApi.Repositorios.Interfaces;

namespace AtendimentoSemPapel.WebApi.Services.Token
{
    public class TokenService : ITokenService
    {
        private readonly ITokenRepository _repo;
        public TokenService(ITokenRepository repo) => _repo = repo;

        public async Task<string> TokenValidoAsync(string userToken)
        {
            var client = new HttpClient();
            var request = new HttpRequestMessage(HttpMethod.Post, "http://prod.mwsaude.com.br/Token.API/TokenSemPapel/generate-otp");
            var content = new StringContent("{\r\n\t\"SecretKey\": \"2402658500\"\r\n}", null, "application/json");
            request.Content = content;
            var response = await client.SendAsync(request);
            response.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
            string tokenGenerate = doc.RootElement.GetProperty("tokenGenerate").GetString();

            if (!string.IsNullOrEmpty(tokenGenerate))
            {
                await _repo.GravarToken(userToken, tokenGenerate);
            }

            Console.WriteLine(await response.Content.ReadAsStringAsync());
            return tokenGenerate;
        }

    }
}
