namespace LocalChat
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            sohbetEkraniText = new TextBox();
            mesajKutusuText = new TextBox();
            gonderButonu = new Button();
            ipKutusuText = new TextBox();
            portKutusuText = new TextBox();
            sunucuButonu = new Button();
            baglanButonu = new Button();
            SuspendLayout();
            // 
            // sohbetEkraniText
            // 
            sohbetEkraniText.BackColor = Color.Turquoise;
            sohbetEkraniText.Location = new Point(65, 120);
            sohbetEkraniText.Multiline = true;
            sohbetEkraniText.Name = "sohbetEkraniText";
            sohbetEkraniText.Size = new Size(626, 260);
            sohbetEkraniText.TabIndex = 0;
            // 
            // mesajKutusuText
            // 
            mesajKutusuText.BackColor = Color.Turquoise;
            mesajKutusuText.Location = new Point(65, 378);
            mesajKutusuText.Name = "mesajKutusuText";
            mesajKutusuText.Size = new Size(547, 27);
            mesajKutusuText.TabIndex = 1;
            // 
            // gonderButonu
            // 
            gonderButonu.BackColor = Color.Turquoise;
            gonderButonu.Location = new Point(610, 378);
            gonderButonu.Name = "gonderButonu";
            gonderButonu.Size = new Size(81, 29);
            gonderButonu.TabIndex = 2;
            gonderButonu.Text = "Gönder";
            gonderButonu.UseVisualStyleBackColor = false;
            gonderButonu.Click += gonderButonu_Click;
            // 
            // ipKutusuText
            // 
            ipKutusuText.Location = new Point(590, 1);
            ipKutusuText.Name = "ipKutusuText";
            ipKutusuText.Size = new Size(209, 27);
            ipKutusuText.TabIndex = 3;
            ipKutusuText.Text = "127.0.0.1";
            ipKutusuText.Visible = false;
            
            // 
            // portKutusuText
            // 
            portKutusuText.Location = new Point(418, 1);
            portKutusuText.Name = "portKutusuText";
            portKutusuText.Size = new Size(166, 27);
            portKutusuText.TabIndex = 4;
            portKutusuText.Text = "8910";
            portKutusuText.Visible = false;
            
            // 
            // sunucuButonu
            // 
            sunucuButonu.BackColor = Color.Turquoise;
            sunucuButonu.ForeColor = SystemColors.ActiveCaptionText;
            sunucuButonu.Location = new Point(65, 87);
            sunucuButonu.Name = "sunucuButonu";
            sunucuButonu.Size = new Size(315, 38);
            sunucuButonu.TabIndex = 5;
            sunucuButonu.Text = "Sunucu Ol";
            sunucuButonu.UseVisualStyleBackColor = false;
            
            // 
            // baglanButonu
            // 
            baglanButonu.BackColor = Color.Turquoise;
            baglanButonu.Location = new Point(376, 87);
            baglanButonu.Name = "baglanButonu";
            baglanButonu.Size = new Size(315, 38);
            baglanButonu.TabIndex = 6;
            baglanButonu.Text = "Bağlan";
            baglanButonu.UseVisualStyleBackColor = false;
            
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Zoom;
            ClientSize = new Size(800, 450);
            Controls.Add(baglanButonu);
            Controls.Add(sunucuButonu);
            Controls.Add(portKutusuText);
            Controls.Add(ipKutusuText);
            Controls.Add(gonderButonu);
            Controls.Add(mesajKutusuText);
            Controls.Add(sohbetEkraniText);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox sohbetEkraniText;
        private TextBox mesajKutusuText;
        private Button gonderButonu;
        private TextBox ipKutusuText;
        private TextBox portKutusuText;
        private Button sunucuButonu;
        private Button baglanButonu;
    }
}
