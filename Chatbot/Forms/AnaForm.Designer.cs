namespace Chatbot.Forms;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
            _servis.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.rtbSohbet = new System.Windows.Forms.RichTextBox();
        this.txtMesaj = new System.Windows.Forms.TextBox();
        this.btnGonder = new System.Windows.Forms.Button();
        this.lblDurum = new System.Windows.Forms.Label();
        this.SuspendLayout();

        // rtbSohbet
        this.rtbSohbet.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.rtbSohbet.BackColor = System.Drawing.Color.White;
        this.rtbSohbet.Location = new System.Drawing.Point(12, 12);
        this.rtbSohbet.Name = "rtbSohbet";
        this.rtbSohbet.ReadOnly = true;
        this.rtbSohbet.Size = new System.Drawing.Size(660, 370);
        this.rtbSohbet.TabIndex = 2;
        this.rtbSohbet.Text = "";

        // txtMesaj
        this.txtMesaj.AcceptsReturn = true;
        this.txtMesaj.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.txtMesaj.Location = new System.Drawing.Point(12, 392);
        this.txtMesaj.Multiline = true;
        this.txtMesaj.Name = "txtMesaj";
        this.txtMesaj.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
        this.txtMesaj.Size = new System.Drawing.Size(550, 60);
        this.txtMesaj.TabIndex = 0;
        this.txtMesaj.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMesaj_KeyDown);

        // btnGonder
        this.btnGonder.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
        this.btnGonder.Location = new System.Drawing.Point(572, 392);
        this.btnGonder.Name = "btnGonder";
        this.btnGonder.Size = new System.Drawing.Size(100, 60);
        this.btnGonder.TabIndex = 1;
        this.btnGonder.Text = "Gönder";
        this.btnGonder.UseVisualStyleBackColor = true;
        this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);

        // lblDurum
        this.lblDurum.Anchor = System.Windows.Forms.AnchorStyles.Bottom
            | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        this.lblDurum.Location = new System.Drawing.Point(12, 460);
        this.lblDurum.Name = "lblDurum";
        this.lblDurum.Size = new System.Drawing.Size(660, 20);
        this.lblDurum.TabIndex = 3;

        // AnaForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(684, 491);
        this.Controls.Add(this.rtbSohbet);
        this.Controls.Add(this.txtMesaj);
        this.Controls.Add(this.btnGonder);
        this.Controls.Add(this.lblDurum);
        this.MinimumSize = new System.Drawing.Size(500, 400);
        this.Name = "AnaForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "YMH219 Chatbot";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    private System.Windows.Forms.RichTextBox rtbSohbet;
    private System.Windows.Forms.TextBox txtMesaj;
    private System.Windows.Forms.Button btnGonder;
    private System.Windows.Forms.Label lblDurum;
}
