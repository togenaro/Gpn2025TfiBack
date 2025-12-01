namespace Backend_V02.Application.Dtos;

public class ChatbotInputDto
{
    public string? FromNumber { get; set; }
    public string? MessageBody { get; set; }
}

public class ChatbotOutputDto
{
    public string? Reply { get; set; }
}
