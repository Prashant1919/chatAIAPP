using chatAIAPP.DTO;
using chatAIAPP.repository;

namespace chatAIAPP.service
{
	public class ChatService : IChatService
	{
		private readonly AskQuestioncs askQuestioncs;
		public ChatService(AskQuestioncs askQuestioncs)
		{
			this.askQuestioncs = askQuestioncs;
		}
		public async  Task<ChatResponse> GetAnswerAsync(ChatRequest request)
		{
		// validation 
		 if (string.IsNullOrWhiteSpace(request.Question))
		 {
			return new ChatResponse
			{
				IsSuccess = false,
				ErrorMessage = "Question cannot be empty."
			};
			}
			// call 
			var answer = await askQuestioncs.AskQuestionAsync(request.Question);
			return new ChatResponse
			{
				IsSuccess = true,
				Answer = answer
			};
		}
	}
}
