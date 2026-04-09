namespace chatAIAPP.DTO
{
	public class ChatResponse
	{
	 public bool IsSuccess { get; set; }
	 public string Answer { get; set; }=string.Empty;
	 public string? ErrorMessage { get; set; }
	}
}
