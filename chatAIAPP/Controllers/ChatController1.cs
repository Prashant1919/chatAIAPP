using chatAIAPP.service;
using Microsoft.AspNetCore.Mvc;

namespace chatAIAPP.Controllers
{
	public class ChatController1 : ControllerBase
	{
		private readonly IChatService  _chatService;
		public ChatController1(IChatService chatService)
		{
			_chatService = chatService;
		}

		[HttpPost("ask")]
		public async Task<IActionResult> AskQuestion([FromBody] DTO.ChatRequest request)
		{
			var response = await _chatService.GetAnswerAsync(request);
			if (response.IsSuccess)
			{
				return Ok(response);
			}
			return BadRequest(response);
		}
	}
}
