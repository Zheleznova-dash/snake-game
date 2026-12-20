using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace игра_змейка
{
    public partial class MenuForm : Form
    {
        private Image bgImage;
        private bool hoverStart, hoverLevels, hoverSettings, hoverExit;

        public MenuForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(500, 450);
            this.Text = "Змейка";

            // Кэшируем фон один раз
            string bgPath = Path.Combine(Application.StartupPath, "menu_bg.jpg");
            if (File.Exists(bgPath))
                bgImage = Image.FromFile(bgPath);

            // Скрываем стандартные кнопки — рисуем сами
            Start.Visible = false;
            Levels.Visible = false;
            Exit.Visible = false;

            this.MouseMove += MenuForm_MouseMove;
            this.MouseClick += MenuForm_MouseClick;
            this.VisibleChanged += MenuForm_VisibleChanged;
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            SoundManager.PlayMenuMusic();
        }

        private void MenuForm_VisibleChanged(object sender, EventArgs e)
        {
            if (this.Visible)
                SoundManager.PlayMenuMusic();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            DrawBackground(g);
            DrawTitle(g, "ЗМЕЙКА", 35);
            DrawButton(g, "Старт", new Rectangle(150, 150, 200, 55), hoverStart);
            DrawButton(g, "Уровни", new Rectangle(150, 220, 200, 55), hoverLevels);
            DrawButton(g, "Настройки", new Rectangle(150, 290, 200, 55), hoverSettings);
            DrawButton(g, "Выход", new Rectangle(150, 360, 200, 55), hoverExit);

            using (var font = new Font("Consolas", 10))
            using (var br = new SolidBrush(Color.FromArgb(160, 200, 200, 200)))
            {
                string hint = "Управление: стрелки / WASD  •  Пауза: Space";
                SizeF hs = g.MeasureString(hint, font);
                g.DrawString(hint, font, br,
                    (this.ClientSize.Width - hs.Width) / 2,
                    this.ClientSize.Height - 25);
            }
        }

        private void DrawBackground(Graphics g)
        {
            if (bgImage != null)
            {
                g.DrawImage(bgImage, this.ClientRectangle);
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
            using (var font = new Font("Consolas", 42, FontStyle.Bold))
            {
                SizeF size = g.MeasureString(title, font);
                float tx = (this.ClientSize.Width - size.Width) / 2;
                float ty = y;

                Rectangle frame = new Rectangle(
                    (int)tx - 25, (int)ty - 10,
                    (int)size.Width + 50, (int)size.Height + 20);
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

        private void DrawButton(Graphics g, string text, Rectangle rect, bool hover)
        {
            using (var path = RoundedRect(rect, 15))
            {
                Color c1 = hover ? Color.FromArgb(60, 220, 120) : Color.FromArgb(30, 160, 80);
                Color c2 = hover ? Color.FromArgb(20, 140, 70) : Color.FromArgb(15, 100, 50);

                using (var br = new LinearGradientBrush(rect, c1, c2, 90f))
                    g.FillPath(br, path);
                using (var pen = new Pen(Color.FromArgb(hover ? 255 : 180, 150, 255, 180), 2))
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

        private void MenuForm_MouseMove(object sender, MouseEventArgs e)
        {
            bool a = hoverStart, b = hoverLevels, c = hoverSettings, d = hoverExit;

            hoverStart = new Rectangle(150, 150, 200, 55).Contains(e.Location);
            hoverLevels = new Rectangle(150, 220, 200, 55).Contains(e.Location);
            hoverSettings = new Rectangle(150, 290, 200, 55).Contains(e.Location);
            hoverExit = new Rectangle(150, 360, 200, 55).Contains(e.Location);

            if (a != hoverStart || b != hoverLevels || c != hoverSettings || d != hoverExit)
            {
                Cursor = (hoverStart || hoverLevels || hoverSettings || hoverExit)
                    ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        private async void MenuForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (new Rectangle(150, 150, 200, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                Start_Click(null, EventArgs.Empty);
            }
            else if (new Rectangle(150, 220, 200, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                Levels_Click(null, EventArgs.Empty);
            }
            else if (new Rectangle(150, 290, 200, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                Settings_Click(null, EventArgs.Empty);
            }
            else if (new Rectangle(150, 360, 200, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                Exit_Click(null, EventArgs.Empty);
            }
        }

        private void Start_Click(object sender, EventArgs e)
        {
            var game = new GameForm();
            game.SetLevel("Медленный");
            game.Show();
            this.Hide();
        }

        private void Levels_Click(object sender, EventArgs e)
        {
            var sel = new LevelSelectForm();
            sel.Show();
            this.Hide();
        }

        private void Settings_Click(object sender, EventArgs e)
        {
            var s = new SettingsForm();
            s.Show();
            this.Hide();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}