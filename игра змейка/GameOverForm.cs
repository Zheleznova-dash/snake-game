using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace игра_змейка
{
    public partial class GameOverForm : Form
    {
        private Image bgImage;
        private bool hoverYes, hoverNo;

        private string titleText;
        private string[] lines;
        private Color titleColor;

        public GameOverForm(string title, int foodEaten, int bonusesCollected, int points, int highScore, bool isWin)
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(500, 450);
            this.Text = title;

            titleText = title;
            titleColor = isWin ? Color.FromArgb(120, 255, 120) : Color.FromArgb(255, 120, 120);

            lines = new[]
            {
                $"Яблок съедено: {foodEaten}",
                $"Бонусов собрано: {bonusesCollected}",
                $"Очки: {points}",
                $"Лучший результат: {highScore}"
            };

            string bgPath = Path.Combine(Application.StartupPath, "menu_bg.jpg");
            if (File.Exists(bgPath))
                bgImage = Image.FromFile(bgPath);

            this.MouseMove += GameOverForm_MouseMove;
            this.MouseClick += GameOverForm_MouseClick;
        }

        private void GameOverForm_Load(object sender, EventArgs e) { }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            DrawBackground(g);
            DrawTitle(g, titleText, 40, titleColor);
            using (var font = new Font("Consolas", 14))
            using (var br = new SolidBrush(Color.White))
            {
                int y = 130;
                foreach (var line in lines)
                {
                    SizeF sz = g.MeasureString(line, font);
                    g.DrawString(line, font, br, (this.ClientSize.Width - sz.Width) / 2, y);
                    y += 32;
                }
            }
            DrawButton(g, "Заново", new Rectangle(80, 330, 160, 55), hoverYes, Color.FromArgb(40, 160, 80));
            DrawButton(g, "В меню", new Rectangle(260, 330, 160, 55), hoverNo, Color.FromArgb(90, 90, 90));
        }

        private void DrawBackground(Graphics g)
        {
            if (bgImage != null)
            {
                g.DrawImage(bgImage, this.ClientRectangle);
                using (var dark = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                    g.FillRectangle(dark, this.ClientRectangle);
            }
            else
            {
                g.Clear(Color.Black);
            }
        }

        private void DrawTitle(Graphics g, string title, int y, Color color)
        {
            using (var font = new Font("Consolas", 32, FontStyle.Bold))
            {
                SizeF size = g.MeasureString(title, font);
                float tx = (this.ClientSize.Width - size.Width) / 2;
                float ty = y;

                Rectangle frame = new Rectangle(
                    (int)tx - 20, (int)ty - 8,
                    (int)size.Width + 40, (int)size.Height + 16);
                using (var pen1 = new Pen(Color.FromArgb(180, color), 2))
                    g.DrawRectangle(pen1, frame);
                using (var pen2 = new Pen(Color.FromArgb(100, color), 1))
                    g.DrawRectangle(pen2, frame.X - 4, frame.Y - 4, frame.Width + 8, frame.Height + 8);

                using (var shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                    g.DrawString(title, font, shadow, tx + 3, ty + 3);
                using (var brush = new SolidBrush(color))
                    g.DrawString(title, font, brush, tx, ty);
            }
        }

        private void DrawButton(Graphics g, string text, Rectangle rect, bool hover, Color baseColor)
        {
            using (var path = RoundedRect(rect, 15))
            {
                Color c1 = hover ? ControlPaint.Light(baseColor, 0.3f) : baseColor;
                Color c2 = hover ? baseColor : ControlPaint.Dark(baseColor, 0.2f);

                using (var br = new LinearGradientBrush(rect, c1, c2, 90f))
                    g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(hover ? 255 : 180, 255, 255, 255), 2))
                    g.DrawPath(pen, path);

                using (var font = new Font("Consolas", 16, FontStyle.Bold))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var tb = new SolidBrush(Color.White))
                    g.DrawString(text, font, tb, rect, sf);
            }
        }
        private static GraphicsPath RoundedRect(Rectangle b, int r)
        {
            int d = r * 2;
            var p = new GraphicsPath();
            p.AddArc(b.X, b.Y, d, d, 180, 90);
            p.AddArc(b.Right - d, b.Y, d, d, 270, 90);
            p.AddArc(b.Right - d, b.Bottom - d, d, d, 0, 90);
            p.AddArc(b.X, b.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        private void GameOverForm_MouseMove(object sender, MouseEventArgs e)
        {
            bool a = hoverYes, b = hoverNo;
            hoverYes = new Rectangle(80, 330, 160, 55).Contains(e.Location);
            hoverNo = new Rectangle(260, 330, 160, 55).Contains(e.Location);
            if (a != hoverYes || b != hoverNo)
            {
                Cursor = (hoverYes || hoverNo) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }
        private void GameOverForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (new Rectangle(80, 330, 160, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                this.DialogResult = DialogResult.Yes;
                this.Close();
            }
            else if (new Rectangle(260, 330, 160, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                this.DialogResult = DialogResult.No;
                this.Close();
            }
        }
    }
}