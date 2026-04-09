using chatAIAPP.DTO;

namespace chatAIAPP.service
{
	public interface IChatService
	{
	Task<ChatResponse> GetAnswerAsync(ChatRequest request);
	}
}
