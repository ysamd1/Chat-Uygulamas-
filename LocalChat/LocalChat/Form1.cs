using System;
using System.Text;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Threading;

namespace LocalChat
{
    public partial class Form1 : Form
    {
        TcpListener sunucu;
        TcpClient istemci;
        NetworkStream baglantiKanali;

        public Form1()
        {
            InitializeComponent();
            CheckForIllegalCrossThreadCalls = false;

            sunucuButonu.Click += sunucuButonu_Click;
            baglanButonu.Click += baglanButonu_Click;

            mesajKutusuText.KeyDown += mesajKutusuText_KeyDown;
        }

        private void sunucuButonu_Click(object sender, EventArgs e)
        {
            int port = int.Parse(portKutusuText.Text);
            sunucu = new TcpListener(IPAddress.Any, port);
            sunucu.Start();

            sohbetEkraniText.Text += "Sunucu başlatıldı! Biri bekleniyor...\r\n";

            Thread beklemeİscisi = new Thread(SunucuBekle);
            beklemeİscisi.IsBackground = true;
            beklemeİscisi.Start();

            sunucuButonu.Enabled = false;
            baglanButonu.Enabled = false;
        }

        private void SunucuBekle()
        {
            istemci = sunucu.AcceptTcpClient();
            baglantiKanali = istemci.GetStream();

            sohbetEkraniText.Text += "Birisi bağlandı! Sohbet edebilirsiniz.\r\n";

            Thread mesajDinleİscisi = new Thread(MesajlariDinle);
            mesajDinleİscisi.IsBackground = true;
            mesajDinleİscisi.Start();
        }

        private void baglanButonu_Click(object sender, EventArgs e)
        {
            string ip = ipKutusuText.Text;
            int port = int.Parse(portKutusuText.Text);

            istemci = new TcpClient();
            istemci.Connect(ip, port);
            baglantiKanali = istemci.GetStream();

            sohbetEkraniText.Text += "Sunucuya başarıyla bağlandın!\r\n";

            Thread mesajDinleİscisi = new Thread(MesajlariDinle);
            mesajDinleİscisi.IsBackground = true;
            mesajDinleİscisi.Start();

            sunucuButonu.Enabled = false;
            baglanButonu.Enabled = false;
        }

        private void gonderButonu_Click(object sender, EventArgs e)
        {
            string mesaj = mesajKutusuText.Text.Trim();

            if (istemci != null && istemci.Connected && mesaj != "")
            {
                byte[] paket = Encoding.UTF8.GetBytes(mesaj);
                baglantiKanali.Write(paket, 0, paket.Length);

                sohbetEkraniText.Text += "Sen: " + mesaj + "\r\n";
                mesajKutusuText.Text = "";
            }
        }

        private void mesajKutusuText_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                gonderButonu.PerformClick();
            }
        }

        private void MesajlariDinle()
        {
            while (true)
            {
                try
                {
                    byte[] paket = new byte[1024];
                    int boyut = baglantiKanali.Read(paket, 0, paket.Length);

                    if (boyut > 0)
                    {
                        string mesaj = Encoding.UTF8.GetString(paket, 0, boyut);
                        sohbetEkraniText.Text += "Karşı Taraf: " + mesaj + "\r\n";
                    }
                }
                catch
                {
                    sohbetEkraniText.Text += "Bağlantı koptu veya karşı taraf çıktı.\r\n";
                    break;
                }
            }
        }
    }
}