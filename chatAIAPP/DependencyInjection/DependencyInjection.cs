using chatAIAPP.repository;
using chatAIAPP.service;

namespace chatAIAPP.DependencyInjection
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddChatAIApp(this IServiceCollection services)
		{
			// Register HttpClient for GeminiRepository
			services.AddHttpClient<AskQuestioncs, GeminiRepository>();

			// Register ChatService
			services.AddScoped<IChatService, ChatService>();
			return services;
		}
	}
}
