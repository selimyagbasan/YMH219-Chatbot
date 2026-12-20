# YMH219 Chatbot

Yerel çalışan bir büyük dil modeliyle (LLM) sohbet eden Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) ek uygulama ödevi olarak geliştirilmiştir.

**Servis tercihi:** Yerel model — [Ollama](https://ollama.com) (ücretsiz). API anahtarı gerekmez.

## Kullanılan Teknolojiler / NuGet Paketleri

- C# / .NET 10, Windows Forms
- `HttpClient` ile POST isteği, `async/await`
- `System.Text.Json` ile JSON serileştirme ve çözümleme
- Ollama `/api/chat` servisi, `gemma3:4b` modeli
- Ek NuGet paketi kullanılmamıştır (`System.Text.Json` .NET ile birlikte gelir).

## Kurulum ve Çalıştırma

1. **Visual Studio 2026**'yı ".NET masaüstü geliştirme" iş yüküyle kurun.
2. [ollama.com/download](https://ollama.com/download) adresinden Ollama'yı kurun.
3. Komut satırında modeli indirin (yaklaşık 3,3 GB):
   ```
   ollama pull gemma3:4b
   ```
4. Ollama'nın çalıştığından emin olun (görev çubuğunda simgesi görünür; görünmüyorsa `ollama serve`).
5. Depoyu indirin:
   ```
   git clone https://github.com/KULLANICI_ADI/YMH219-Chatbot.git
   ```
6. `YMH219-Chatbot.sln` dosyasını açın ve **F5** ile çalıştırın.

> Visual Studio 2022 kullanılıyorsa `Chatbot/Chatbot.csproj` içindeki `net10.0-windows` değeri `net8.0-windows` yapılmalıdır.

## Temel Özellikler

- Mesaj yazıp **Gönder** düğmesi veya **Enter** ile gönderme (**Shift+Enter** yeni satır)
- Konuşma geçmişi her istekte modele gönderilir, böylece bağlam korunur
- Yanıt beklenirken arayüz donmaz; durum satırında bilgi gösterilir
- Servise erişilemezse, model yoksa veya zaman aşımı olursa anlaşılır hata mesajı gösterilir
- Gönderilemeyen mesaj yazı kutusunda korunur

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `Chatbot/Services/ChatServisi.cs` | Sohbet mantığı, geçmiş, HTTP isteği, hata yönetimi |
| `Chatbot/Services/ChatServisiHatasi.cs` | Kullanıcıya gösterilecek özel hata sınıfı |
| `Chatbot/Models/` | Mesaj, istek ve yanıt sınıfları |
| `Chatbot/Forms/` | Arayüz |
| `Chatbot/Program.cs` | Başlangıç noktası |

## Ekran Görüntüleri

### Bağlamı koruyan sohbet
![Sohbet ekranı](ekran-goruntuleri/sohbet.png)

### Servise erişilemediğinde hata mesajı
![Hata mesajı](ekran-goruntuleri/hata.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Sohbet geçmişi yalnızca bellekte tutulur; uygulama kapanınca silinir.
- Yanıt tek parça olarak gelir (akış yok); ilk yanıt model yüklenirken uzun sürebilir.
- Çok uzun sohbetlerde modelin bağlam sınırı aşılır ve eski mesajlar dikkate alınmayabilir.
- Model adı ve servis adresi kodda varsayılan değer olarak tanımlıdır (`ChatServisi` kurucusu).
- Model hatalı veya uydurma bilgi verebilir. Uygulama yalnızca yasal ve eğitsel amaçla kullanılmalıdır.

## Öğrenci Bilgileri

- Selim Yağbasan
- 250541111
