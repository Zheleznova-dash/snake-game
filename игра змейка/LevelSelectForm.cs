using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace игра_змейка
{
    public partial class LevelSelectForm : Form
    {
        private Image bgImage;
        private bool hover1, hover2, hover3, hoverBack;

        public LevelSelectForm()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(500, 450);
            this.Text = "Выбор уровня";
            string bgPath = Path.Combine(Application.StartupPath, "menu_bg.jpg");
            if (File.Exists(bgPath))
                bgImage = Image.FromFile(bgPath);
            btnLevel1.Visible = false;
            btnLevel2.Visible = false;
            btnLevel3.Visible = false;
            btnBack.Visible = false;

            this.MouseMove += LevelSelectForm_MouseMove;
            this.MouseClick += LevelSelectForm_MouseClick;
        }

        private void LevelSelectForm_Load(object sender, EventArgs e)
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
            DrawTitle(g, "ВЫБОР УРОВНЯ", 35);

            DrawButton(g, "Медленный", new Rectangle(150, 150, 200, 55), hover1, Color.FromArgb(40, 160, 80));
            DrawButton(g, "Средний", new Rectangle(150, 220, 200, 55), hover2, Color.FromArgb(40, 120, 200));
            DrawButton(g, "Быстрый", new Rectangle(150, 290, 200, 55), hover3, Color.FromArgb(200, 60, 60));
            DrawButton(g, "Назад", new Rectangle(150, 360, 200, 45), hoverBack, Color.FromArgb(90, 90, 90));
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
            using (var font = new Font("Consolas", 32, FontStyle.Bold))
            {
                SizeF size = g.MeasureString(title, font);
                float tx = (this.ClientSize.Width - size.Width) / 2;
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

                using (var font = new Font("Consolas", 15, FontStyle.Bold))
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

        private void LevelSelectForm_MouseMove(object sender, MouseEventArgs e)
        {
            bool a = hover1, b = hover2, c = hover3, d = hoverBack;

            hover1 = new Rectangle(150, 150, 200, 55).Contains(e.Location);
            hover2 = new Rectangle(150, 220, 200, 55).Contains(e.Location);
            hover3 = new Rectangle(150, 290, 200, 55).Contains(e.Location);
            hoverBack = new Rectangle(150, 360, 200, 45).Contains(e.Location);

            if (a != hover1 || b != hover2 || c != hover3 || d != hoverBack)
            {
                Cursor = (hover1 || hover2 || hover3 || hoverBack) ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }

        private async void LevelSelectForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (new Rectangle(150, 150, 200, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                StartLevel("Медленный");
            }
            else if (new Rectangle(150, 220, 200, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                StartLevel("Средний");
            }
            else if (new Rectangle(150, 290, 200, 55).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                StartLevel("Быстрый");
            }
            else if (new Rectangle(150, 360, 200, 45).Contains(e.Location))
            {
                SoundManager.PlayClick();
                await Task.Delay(200);
                btnBack_Click(null, EventArgs.Empty);
            }
        }

        private void StartLevel(string level)
        {
            var game = new GameForm();
            game.SetLevel(level);
            game.Show();
            this.Close();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
                if (f is MenuForm) { f.Show(); break; }
            this.Close();
        }
        private void btnLevel1_Click(object sender, EventArgs e) { }
        private void btnLevel2_Click(object sender, EventArgs e) { }
        private void btnLevel3_Click(object sender, EventArgs e) { }
    }
}