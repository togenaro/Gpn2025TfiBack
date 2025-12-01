using System.Collections.Generic;

namespace Backend_V02.Application.Dtos;

public class ChatbotSession
{
    public string? PhoneNumber { get; set; }
    public string CurrentStep { get; set; } = "Identification";
    public Dictionary<string, string> TempData { get; set; } = new Dictionary<string, string>();
}
