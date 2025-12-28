using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace HtmlInStatusLabel
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;
    using System.Text.RegularExpressions;

    public class RichToolStripStatusLabel : ToolStripStatusLabel
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            // Arka planı temizle
            using (var backBrush = new SolidBrush(this.BackColor))
            {
                e.Graphics.FillRectangle(backBrush, e.ClipRectangle);
            }

            // Regex: [b], [/b], [c=Color], [/c] etiketlerini yakalar
            string pattern = @"(\[b\]|\[/b\]|\[c=.*?\]|\[/c\])";
            var parts = Regex.Split(this.Text, pattern);

            float currentX = 2;
            Font regularFont = this.Font;
            Font boldFont = new Font(this.Font, FontStyle.Bold);

            Font currentFont = regularFont;
            Color currentColor = this.ForeColor;

            foreach (var part in parts)
            {
                if (string.IsNullOrEmpty(part)) continue;

                // Koyu Yazı Kontrolü
                if (part.Equals("[b]", StringComparison.OrdinalIgnoreCase)) { currentFont = boldFont; continue; }
                if (part.Equals("[/b]", StringComparison.OrdinalIgnoreCase)) { currentFont = regularFont; continue; }

                // Renk Başlatma Kontrolü: [c=Red] veya [c=#FF0000]
                if (part.StartsWith("[c=", StringComparison.OrdinalIgnoreCase) && part.EndsWith("]"))
                {
                    string colorValue = part.Substring(3, part.Length - 4);
                    currentColor = ParseColor(colorValue, this.ForeColor);
                    continue;
                }

                // Renk Kapatma Kontrolü
                if (part.Equals("[/c]", StringComparison.OrdinalIgnoreCase))
                {
                    currentColor = this.ForeColor;
                    continue;
                }

                // Metni Çiz
                TextRenderer.DrawText(e.Graphics, part, currentFont,
                    new Point((int)currentX, (this.Height - currentFont.Height) / 2),
                    currentColor, TextFormatFlags.NoPadding);

                // Genişliği ölç ve ilerle
                currentX += TextRenderer.MeasureText(e.Graphics, part, currentFont,
                    Size.Empty, TextFormatFlags.NoPadding).Width;
            }
            Console.WriteLine(currentX);
        }

        public override Size GetPreferredSize(Size constrainingSize)
        {
            if (string.IsNullOrEmpty(this.Text))
                return base.GetPreferredSize(constrainingSize);

            // Etiketleri temizle
            string cleanText = Regex.Replace(this.Text, @"(\[b\]|\[/b\]|\[c=.*?\]|\[/c\])", "");

            // Ölçüm için bir Graphics nesnesi oluştur (Parent null olsa bile çalışır)
            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                // Not: Bazı harfler Bold olduğunda daha geniş yer kaplar. 
                // En sağlıklı ölçüm için Bold fontu baz alıyoruz.
                using (Font measureFont = new Font(this.Font, FontStyle.Bold))
                {
                    Size size = TextRenderer.MeasureText(g, cleanText, measureFont,
                        Size.Empty, TextFormatFlags.NoPadding);

                    // Genişliğe küçük bir tolerans payı (Buffer) ekliyoruz
                    return new Size(size.Width + 8, size.Height);
                }
            }
        }
        public Size GetPreferredSizeV2(Size constrainingSize)
        {
            // Etiketleri temizleyip gerçek metni buluyoruz
            string cleanText = Regex.Replace(this.Text, @"(\[b\]|\[/b\]|\[c=.*?\]|\[/c\])", "");

            using (Graphics g = this.Parent.CreateGraphics())
            {
                // Gerçek metnin kaplayacağı alanı ölçüyoruz
                // Not: Bold olan kısımlar biraz daha geniş yer tutar, 
                // bu yüzden ölçümü en geniş font ihtimaline göre (Bold) yapmak daha güvenlidir.
                Font measureFont = new Font(this.Font, FontStyle.Bold);
                Size size = TextRenderer.MeasureText(g, cleanText, measureFont,
                    Size.Empty, TextFormatFlags.NoPadding);

                // ToolStrip'in kendi padding değerlerini de ekleyerek tam genişliği veriyoruz
                return new Size(size.Width + 5, size.Height);
            }
        }
        // String ifadeden Color objesi üreten yardımcı metod
        private Color ParseColor(string colorName, Color defaultColor)
        {
            try
            {
                if (colorName.StartsWith("#"))
                    return ColorTranslator.FromHtml(colorName);

                return Color.FromName(colorName);
            }
            catch
            {
                return defaultColor; // Hatalı renk girilirse varsayılanı dön
            }
        }
    }
}
