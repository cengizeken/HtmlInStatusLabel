using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HtmlInStatusLabel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Form içinde kullanımı:
            string cihaz = "Dev4";
            string ao = "ao0";
            string ai = "ai0";

            // [b] etiketleri arasındakiler bold, diğerleri normal görünür
            richLabel.Text = $"[b]Seçili Cihaz:[/b] [c=Red]{cihaz}[/c] | [b]Seçili AO:[/b] {ao} | [b]Seçili AI:[/b] {ai}";
            /*
            // 1. Standart Renk İsimleriyle
            richLabel.Text = "[b]Cihaz:[/b] [c=Red]Dev4[/c] | [b]Durum:[/b] [c=Green]Online[/c]";

            // 2. Hex Kodlarıyla (Özel Renkler)
            richLabel.Text = "[b]Sistem:[/b] [c=#800080]Aktif[/c] | [b]Hız:[/b] [c=#FF4500]Yüksek[/c]";

            // 3. İç İçe veya Karışık Kullanım
            richLabel.Text = "Normal Yazı [b][c=Blue]Koyu Mavi Yazı[/c][/b] Normal Devam";     */
            toolStripStatusLabel1.Text       = "Durum: Hazır";
            Console.WriteLine(richLabel.Text.Count());
        }
    }
}
