using Chatbot.Services;

namespace Chatbot.Forms;

/// <summary>Yalnızca arayüz işlerini yapar; sohbet mantığı ChatServisi'ndedir.</summary>
public partial class AnaForm : Form
{
    private readonly ChatServisi _servis = new();

    public AnaForm()
    {
        InitializeComponent();
        lblDurum.Text = $"Hazır - Model: {_servis.Model}";
    }

    private async void btnGonder_Click(object? sender, EventArgs e)
    {
        await GonderAsync();
    }

    private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        // Enter gönderir, Shift+Enter yeni satır ekler.
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await GonderAsync();
        }
    }

    private async Task GonderAsync()
    {
        string mesaj = txtMesaj.Text.Trim();

        // Yanıt beklenirken ikinci bir istek gönderilmez.
        if (!btnGonder.Enabled)
        {
            return;
        }

        if (mesaj.Length == 0)
        {
            lblDurum.Text = "Lütfen bir mesaj yazın.";
            return;
        }

        MesajEkle("Siz", mesaj, Color.RoyalBlue);
        txtMesaj.Clear();
        BeklemeDurumu(true);

        try
        {
            string cevap = await _servis.MesajGonderAsync(mesaj);

            if (IsDisposed)
            {
                return; // Yanıt beklenirken pencere kapatılmış.
            }

            MesajEkle("Bot", cevap, Color.SeaGreen);
            BeklemeDurumu(false);
            lblDurum.Text = $"Hazır - Model: {_servis.Model}";
        }
        catch (ChatServisiHatasi hata)
        {
            HataGoster(hata.Message, mesaj);
        }
        catch (Exception hata)
        {
            // Beklenmeyen bir durumda da uygulama çökmesin.
            HataGoster("Beklenmeyen bir hata oluştu: " + hata.Message, mesaj);
        }
    }

    private void HataGoster(string aciklama, string gonderilemeyenMesaj)
    {
        if (IsDisposed)
        {
            return;
        }

        MesajEkle("Hata", aciklama, Color.Firebrick);
        BeklemeDurumu(false);
        lblDurum.Text = "Mesaj gönderilemedi.";
        txtMesaj.Text = gonderilemeyenMesaj; // Kullanıcı yeniden yazmak zorunda kalmasın.
        txtMesaj.SelectionStart = txtMesaj.TextLength;
    }

    private void BeklemeDurumu(bool bekliyor)
    {
        btnGonder.Enabled = !bekliyor;
        txtMesaj.ReadOnly = bekliyor;

        if (bekliyor)
        {
            lblDurum.Text = "Bot yanıt yazıyor...";
        }
        else
        {
            txtMesaj.Focus();
        }
    }

    private void MesajEkle(string gonderen, string metin, Color renk)
    {
        rtbSohbet.SelectionStart = rtbSohbet.TextLength;
        rtbSohbet.SelectionColor = renk;
        rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, FontStyle.Bold);
        rtbSohbet.AppendText(gonderen + ": ");

        rtbSohbet.SelectionColor = rtbSohbet.ForeColor;
        rtbSohbet.SelectionFont = rtbSohbet.Font;
        rtbSohbet.AppendText(metin + Environment.NewLine + Environment.NewLine);

        rtbSohbet.ScrollToCaret();
    }
}
