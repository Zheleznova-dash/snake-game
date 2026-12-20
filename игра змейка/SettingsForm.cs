using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace игра_змейка
{
    public partial class SettingsForm : Form
    {
        private bool hoverMusic, hoverSound, hoverAll, hoverControls, hoverBack;

        private bool musicOn;
        private bool soundOn;
        private bool allOn;

        public SettingsForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(500, 450);
            this.Text = "Настройки";

            musicOn = SoundManager.MusicEnabled;
            soundOn = SoundManager.SoundEnabled;
            allOn = musicOn && soundOn;

            this.MouseMove += SettingsForm_MouseMove;
            this.MouseClick += SettingsForm_MouseClick;
        }

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            SoundManager.PlayMenuMusic();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            DrawBackground(g);

            float scale = Math.Min(this.ClientSize.Width / 500f, this.ClientSize.Height / 450f);
            g.ScaleTransform(scale, scale);

            DrawTitle(g, "НАСТРОЙКИ", 25);

            DrawToggle(g, "Музыка: " + (musicOn ? "ВКЛ" : "ВЫКЛ"),
                new Rectangle(150, 130, 200, 50), hoverMusic, musicOn);
            DrawToggle(g, "Звуки: " + (soundOn ? "ВКЛ" : "ВЫКЛ"),
                new Rectangle(150, 200, 200, 50), hoverSound, soundOn);
            DrawToggle(g, "Всё: " + (allOn ? "ВКЛ" : "ВЫКЛ"),
                new Rectangle(150, 270, 200, 50), hoverAll, allOn);

            DrawButton(g, "Управление", new Rectangle(150, 340, 200, 45), hoverControls, Color.FromArgb(40, 120, 200));
            DrawButton(g, "Назад", new Rectangle(150, 395, 200, 45), hoverBack, Color.FromArgb(90, 90, 90));
        }

        private void DrawBackground(Graphics g)
        {
            string bgPath = Path.Combine(Application.StartupPath, "menu_bg.jpg");
            if (File.Exists(bgPath))
            {
                using (var img = Image.FromFile(bgPath))
                    g.DrawImage(img, this.ClientRectangle);
                using (var dark = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
                    g.FillRectangle(dark, this.ClientRectangle);
            }
            else
            {
                g.Clear(Color.Black);
            }
        }

        private void DrawTitle(Graphics g, string title, int y)
        {
            using (var font = new Font("Consolas", 32, FontStyle.Bold))
            {
                SizeF size = g.MeasureString(title, font);
                float tx = (500 - size.Width) / 2;
                float ty = y;

                Rectangle frame = new Rectangle(
                    (int)tx - 20, (int)ty - 8,
                    (int)size.Width + 40, (int)size.Height + 16);
                using (var pen1 = new Pen(Color.FromArgb(180, 120, 255, 150), 2))
                    g.DrawRectangle(pen1, frame);
                using (var pen2 = new Pen(Color.FromArgb(100, 120, 255, 150), 1))
                    g.DrawRectangle(pen2, frame.X - 4, frame.Y - 4, frame.Width + 8, frame.Height + 8);

                using (var shadow = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
                    g.DrawString(title, font, shadow, tx + 3, ty + 3);
                using (var glow = new SolidBrush(Color.FromArgb(80, 0, 255, 120)))
                    g.DrawString(title, font, glow, tx - 2, ty - 2);
                using (var brush = new SolidBrush(Color.FromArgb(120, 255, 120)))
                    g.DrawString(title, font, brush, tx, ty);
            }
        }

        private void DrawToggle(Graphics g, string text, Rectangle rect, bool hover, bool on)
        {
            using (var path = RoundedRect(rect, 12))
            {
                Color c1 = on ? Color.FromArgb(60, 200, 100) : Color.FromArgb(150, 50, 50);
                Color c2 = on ? Color.FromArgb(30, 130, 60) : Color.FromArgb(90, 20, 20);
                if (hover) { c1 = ControlPaint.Light(c1, 0.3f); c2 = ControlPaint.Light(c2, 0.3f); }

                using (var br = new LinearGradientBrush(rect, c1, c2, 90f))
                    g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(200, 255, 255, 255), 2))
                    g.DrawPath(pen, path);

                using (var font = new Font("Consolas", 13, FontStyle.Bold))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var tb = new SolidBrush(Color.White))
                    g.DrawString(text, font, tb, rect, sf);
            }
        }

        private void DrawButton(Graphics g, string text, Rectangle rect, bool hover, Color baseColor)
        {
            using (var path = RoundedRect(rect, 12))
            {
                Color c1 = hover ? ControlPaint.Light(baseColor, 0.3f) : baseColor;
                Color c2 = hover ? baseColor : ControlPaint.Dark(baseColor, 0.2f);

                using (var br = new LinearGradientBrush(rect, c1, c2, 90f))
                    g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(200, 255, 255, 255), 2))
                    g.DrawPath(pen, path);

                using (var font = new Font("Consolas", 14, FontStyle.Bold))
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

        private Point ToLogical(Point p)
        {
            float scale = Math.Min(this.ClientSize.Width / 500f, this.ClientSize.Height / 450f);
            return new Point((int)(p.X / scale), (int)(p.Y / scale));
        }

        private void SettingsForm_MouseMove(object sender, MouseEventArgs e)
        {
            Point p = ToLogical(e.Location);
            hoverMusic = new Rectangle(150, 130, 200, 50).Contains(p);
            hoverSound = new Rectangle(150, 200, 200, 50).Contains(p);
            hoverAll = new Rectangle(150, 270, 200, 50).Contains(p);
            hoverControls = new Rectangle(150, 340, 200, 45).Contains(p);
            hoverBack = new Rectangle(150, 395, 200, 45).Contains(p);
            Cursor = (hoverMusic || hoverSound || hoverAll || hoverControls || hoverBack)
                ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }

        private void SettingsForm_MouseClick(object sender, MouseEventArgs e)
        {
            Point p = ToLogical(e.Location);

            if (new Rectangle(150, 130, 200, 50).Contains(p))
            {
                musicOn = !musicOn;
                SoundManager.MusicEnabled = musicOn;
                if (musicOn) SoundManager.PlayMenuMusic(); else SoundManager.StopMusic();
                Invalidate();
            }
            else if (new Rectangle(150, 200, 200, 50).Contains(p))
            {
                soundOn = !soundOn;
                SoundManager.SoundEnabled = soundOn;
                Invalidate();
            }
            else if (new Rectangle(150, 270, 200, 50).Contains(p))
            {
                allOn = !allOn;
                musicOn = allOn;
                soundOn = allOn;
                SoundManager.MusicEnabled = allOn;
                SoundManager.SoundEnabled = allOn;
                if (allOn) SoundManager.PlayMenuMusic(); else SoundManager.StopMusic();
                Invalidate();
            }
            else if (new Rectangle(150, 340, 200, 45).Contains(p))
            {
                var c = new ControlsForm();
                c.Show();
                this.Hide();
            }
            else if (new Rectangle(150, 395, 200, 45).Contains(p))
            {
                foreach (Form f in Application.OpenForms)
                    if (f is MenuForm) { f.Show(); break; }
                this.Close();
            }
        }
    }
}