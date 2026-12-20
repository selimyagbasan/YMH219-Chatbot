using System.Text.Json.Serialization;

namespace Chatbot.Models;

/// <summary>Konuşma geçmişindeki tek bir mesaj.</summary>
public class ChatMesaji
{
    /// <summary>Mesajın sahibi: "user" (kullanıcı) veya "assistant" (bot).</summary>
    [JsonPropertyName("role")]
    public string Rol { get; set; } = "";

    [JsonPropertyName("content")]
    public string Icerik { get; set; } = "";

    // JSON çözümleme için parametresiz kurucu gerekir.
    public ChatMesaji()
    {
    }

    public ChatMesaji(string rol, string icerik)
    {
        Rol = rol;
        Icerik = icerik;
    }
}
