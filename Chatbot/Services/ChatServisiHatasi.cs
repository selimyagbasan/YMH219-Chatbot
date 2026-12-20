namespace Chatbot.Services;

/// <summary>Kullanıcıya doğrudan gösterilebilecek, anlaşılır mesaj taşıyan hata.</summary>
public class ChatServisiHatasi : Exception
{
    public ChatServisiHatasi(string mesaj, Exception? icHata = null)
        : base(mesaj, icHata)
    {
    }
}
