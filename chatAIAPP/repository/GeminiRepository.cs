using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace chatAIAPP.repository
{
	public class GeminiRepository : AskQuestioncs
	{
		private readonly HttpClient _httpClient;
		private readonly string _apiKey;
		private const string _apiUrl = "https://api.anthropic.com/v1/messages";
		private const string _model = "claude-haiku-4-5-20251001";
		private const string _version = "2023-06-01";

		public GeminiRepository(HttpClient httpClient, IConfiguration configuration)
		{
			_httpClient = httpClient;
			_apiKey = configuration["Claude:ApiKey"] ?? throw new Exception("Claude ApiKey not found in configuration");
		}

		public async Task<string> AskQuestionAsync(string question)
		{
			// Build request body
			var requestBody = new
			{
				model = _model,
				max_tokens = 1024,
				messages = new[]
				{
					new { role = "user", content = question }
				}
			};

			var json = JsonSerializer.Serialize(requestBody);
			var content = new StringContent(json, Encoding.UTF8, "application/json");

			// Set Claude headers
			_httpClient.DefaultRequestHeaders.Clear();
			_httpClient.DefaultRequestHeaders.Add("x-api-key", _apiKey);
			_httpClient.DefaultRequestHeaders.Add("anthropic-version", _version);

			// Call Claude API
			var response = await _httpClient.PostAsync(_apiUrl, content);

			if (!response.IsSuccessStatusCode)
			{
				var error = await response.Content.ReadAsStringAsync();
				throw new Exception($"Claude API error: {error}");
			}

			// Parse response
			var responseJson = await response.Content.ReadAsStringAsync();
			using var doc = JsonDocument.Parse(responseJson);

			var answer = doc.RootElement
				.GetProperty("content")[0]
				.GetProperty("text")
				.GetString();

			return answer ?? "No response from AI.";
		}
	}
}