using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Chatbot.Models;

namespace Chatbot.Services;

/// <summary>
/// Sohbet mantığını kapsüller: konuşma geçmişini tutar, Ollama'ya HTTP isteği
/// gönderir ve oluşan hataları anlaşılır mesajlara çevirir.
/// </summary>
public class ChatServisi : IDisposable
{
    private readonly HttpClient _istemci;
    private readonly List<ChatMesaji> _gecmis = new();

    public string Model { get; }

    /// <summary>Geçmiş dışarıdan yalnızca okunabilir.</summary>
    public IReadOnlyList<ChatMesaji> Gecmis => _gecmis.AsReadOnly();

    public ChatServisi(
        string model = "gemma3:4b",
        string adres = "http://localhost:11434/",
        TimeSpan? zamanAsimi = null)
    {
        Model = model;
        _istemci = new HttpClient
        {
            BaseAddress = new Uri(adres),
            // Model belleğe ilk kez yüklenirken yanıt uzun sürebilir.
            Timeout = zamanAsimi ?? TimeSpan.FromMinutes(5)
        };
    }

    /// <summary>Kullanıcı mesajını önceki konuşmayla birlikte gönderir, bot yanıtını döndürür.</summary>
    /// <exception cref="ChatServisiHatasi">Servise erişilemez veya yanıt kullanılamazsa.</exception>
    public async Task<string> MesajGonderAsync(string kullaniciMesaji)
    {
        if (string.IsNullOrWhiteSpace(kullaniciMesaji))
        {
            throw new ChatServisiHatasi("Boş mesaj gönderilemez.");
        }

        var soru = new ChatMesaji("user", kullaniciMesaji);

        // Bağlamın korunması için eski mesajlar da her istekte gönderilir.
        var istek = new OllamaIstegi
        {
            Model = Model,
            Mesajlar = new List<ChatMesaji>(_gecmis) { soru },
            Akis = false
        };

        ChatMesaji cevap = await IstekGonderAsync(istek);

        // Geçmişe yalnızca başarılı soru-cevap çiftleri eklenir.
        _gecmis.Add(soru);
        _gecmis.Add(cevap);

        return cevap.Icerik;
    }

    private async Task<ChatMesaji> IstekGonderAsync(OllamaIstegi istek)
    {
        string json = JsonSerializer.Serialize(istek);
        using var govde = new StringContent(json, Encoding.UTF8, "application/json");

        try
        {
            using HttpResponseMessage yanit = await _istemci.PostAsync("api/chat", govde);
            string metin = await yanit.Content.ReadAsStringAsync();

            if (yanit.StatusCode == HttpStatusCode.NotFound)
            {
                throw new ChatServisiHatasi(
                    $"'{Model}' modeli bulunamadı. Komut satırında şunu çalıştırın: ollama pull {Model}");
            }

            if (!yanit.IsSuccessStatusCode)
            {
                throw new ChatServisiHatasi(
                    $"Servis hata döndürdü (HTTP {(int)yanit.StatusCode}). Ollama'yı yeniden başlatıp tekrar deneyin.");
            }

            ChatMesaji? mesaj = JsonSerializer.Deserialize<OllamaYaniti>(metin)?.Mesaj;

            if (mesaj is null || string.IsNullOrWhiteSpace(mesaj.Icerik))
            {
                throw new ChatServisiHatasi("Servisten boş yanıt geldi. Lütfen tekrar deneyin.");
            }

            return mesaj;
        }
        catch (HttpRequestException hata)
        {
            throw new ChatServisiHatasi(
                "Ollama servisine erişilemedi. Ollama'nın kurulu ve çalışır durumda olduğunu kontrol edin.", hata);
        }
        catch (TaskCanceledException hata)
        {
            throw new ChatServisiHatasi("Yanıt zaman aşımına uğradı. Lütfen tekrar deneyin.", hata);
        }
        catch (JsonException hata)
        {
            throw new ChatServisiHatasi("Servisten anlaşılamayan bir yanıt geldi.", hata);
        }
    }

    public void Dispose()
    {
        _istemci.Dispose();
        GC.SuppressFinalize(this);
    }
}
