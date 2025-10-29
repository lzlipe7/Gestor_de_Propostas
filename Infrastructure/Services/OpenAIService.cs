using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Application.Core.Ports;

namespace Infrastructure.Services
{
    public class OpenAIService : IIAService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public OpenAIService(HttpClient http, IConfiguration configuration)
        {
            _http = http;
            _apiKey = configuration["OpenAI:ApiKey"] ?? throw new ArgumentNullException("OpenAI:ApiKey not configured");
            _baseUrl = configuration["OpenAI:BaseUrl"] ?? "https://api.openai.com/v1";
            _http.DefaultRequestHeaders.Add("Authorization", $"Bearer {_apiKey}");
        }

        public async Task<AnaliseResultado> AnalisarPropostaAsync(string textoProposta)
        {
            // Exemplo simples: usa a API de completions (ou chat completions)
            var prompt = $@"
Você é um assistente que analisa propostas comerciais.
Retorne um JSON com campos: sugestoes (array de strings) e riscos (array de strings).
Texto da proposta: {textoProposta}
";

            var body = new
            {
                model = "gpt-4o-mini", // ajuste conforme a disponibilidade
                messages = new[] { new { role = "user", content = prompt } },
                max_tokens = 500
            };

            var response = await _http.PostAsJsonAsync(_baseUrl + "/chat/completions", body);
            var raw = await response.Content.ReadAsStringAsync();
            // Tentamos extrair JSON da resposta; em produção, parsear corretamente.
            var resultado = new AnaliseResultado { RawResponse = raw };

            try
            {
                using var doc = JsonDocument.Parse(raw);
                // busca por conteúdo em choices[0].message.content
                if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
                {
                    var content = choices[0].GetProperty("message").GetProperty("content").GetString() ?? string.Empty;
                    // tenta parsear conteúdo JSON
                    try
                    {
                        var parsed = JsonDocument.Parse(content);
                        if (parsed.RootElement.TryGetProperty("sugestoes", out var s))
                        {
                            var arr = s.EnumerateArray();
                            var list = new System.Collections.Generic.List<string>();
                            foreach(var it in arr) list.Add(it.GetString() ?? string.Empty);
                            resultado.Sugestoes = list.ToArray();
                        }
                        if (parsed.RootElement.TryGetProperty("riscos", out var r))
                        {
                            var arr = r.EnumerateArray();
                            var list = new System.Collections.Generic.List<string>();
                            foreach(var it in arr) list.Add(it.GetString() ?? string.Empty);
                            resultado.Riscos = list.ToArray();
                        }
                    }
                    catch
                    {
                        // fallback: coloca o content como uma sugestão
                        resultado.Sugestoes = new[] { content };
                    }
                }
            }
            catch
            {
                // ignored
            }

            return resultado;
        }
    }
}
