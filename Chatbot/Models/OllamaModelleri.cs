using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>Ollama /api/chat adresine gönderilen istek gövdesi.</summary>
public class OllamaIstegi
{
    [JsonPropertyName("model")]
    public string Model { get; set; } = "";

    [JsonPropertyName("messages")]
    public List<ChatMesaji> Mesajlar { get; set; } = new();

    // false: yanıt parça parça değil, tek seferde gelir.
    [JsonPropertyName("stream")]
    public bool Akis { get; set; }
}

/// <summary>Ollama'dan dönen yanıtın kullandığımız kısmı.</summary>
public class OllamaYaniti
{
    [JsonPropertyName("message")]
    public ChatMesaji? Mesaj { get; set; }
}
