using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace игра_змейка
{
    public partial class GameForm : Form
    {
        private List<Bonus> bonuses = new List<Bonus>();
        private Random bonusRand = new Random();
        private DateTime ghostUntil = DateTime.MinValue;
        private DateTime tempSpeedEnd = DateTime.MinValue;
        private double tempSpeedMultiplier = 1.0;
        private System.Windows.Forms.Timer timerBonusSpawn =
            new System.Windows.Forms.Timer { Interval = 5000 };
        private System.Windows.Forms.Timer timerArenaShift =
    new System.Windows.Forms.Timer { Interval = 17000 };
        private const int CELL_SIZE_PIXELS = 30;
        private  int ROWS_NUMBER = 15;
        private  int COLS_NUMBER = 15;
        private const int FIELD_LEFT_OFFSET_PIXELS = 40;
        private const int FIELD_TOP_OFFESET_PIXELS = 15;
        private static readonly Color COLOR_LIGHT = Color.FromArgb(144, 238, 144);
        private static readonly Color COLOR_DARK = Color.FromArgb(50, 205, 50);
        private const int SPEED_INCREMENT_BY = 5;
        private const int WIN_SNAKE_LENGTH = 25;
        private int initialSnakeSpeedInterval = 300;
        private string selectedLevel = "Средний";
        private enum SnakeDirection { Left, Right, Up, Down }
        private SnakeDirection snakeDirection = SnakeDirection.Up;
        private LinkedList<Point> snake = new LinkedList<Point>();
        private Point food;
        private Random rand = new Random();
        private bool isGameEnded;
        private int foodAlpha = 255;
        private int foodAlphaInc = -25;
        private bool isGamePaused;
        private Stopwatch keyPressSensivityStopwatch = new Stopwatch();
        private int points = 0;
        private int bonusesCollected = 0;
        private int foodEaten = 0;
        private int highScore = 0;
        private string highScorePath = Path.Combine(Application.StartupPath, "highscore.txt");
        private bool gateRedOpen = false;
        private bool gateBlueOpen = false;
        private bool reversePortals = false;
        public GameForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }
        public void SetLevel(string level)
        {
            int levelNumber = 1;
            if (level == "Средний") levelNumber = 2;
            else if (level == "Быстрый") levelNumber = 3;

            selectedLevel = level;
            initialSnakeSpeedInterval = levelNumber == 1 ? 400
                                      : levelNumber == 2 ? 300 : 180;

            ROWS_NUMBER = 15;
            COLS_NUMBER = 15;

            levelConfig = LevelFactory.Create(levelNumber, ROWS_NUMBER, COLS_NUMBER,
                                              initialSnakeSpeedInterval, SPEED_INCREMENT_BY, false);

            if (TimeGame.Enabled)
                TimeGame.Interval = initialSnakeSpeedInterval;
            Invalidate();
        }
        private void menuStart_Click(object sender, EventArgs e)
        {
            StartGame();
        }
        private void menuPause_Click(object sender, EventArgs e)
        {
            PauseOrUnpauseGame();
        }
        private void menuExit_Click(object sender, EventArgs e)
        {
            TimeGame.Stop();
            TimerFoodBlink.Stop();
            Close();
        }
        private LevelConfig levelConfig;
        public void InitializeSnake()
        {
            snakeDirection = SnakeDirection.Up;
            snake.Clear();
            snake.AddFirst(new Point(ROWS_NUMBER - 1, COLS_NUMBER / 2 - 1));
        }
        private void DrawStatsAndKeyboardHints(Graphics g)
        {
            Font fontStats = new Font("Consolas", 14);
            int statsLeftOffset = FIELD_LEFT_OFFSET_PIXELS + CELL_SIZE_PIXELS * COLS_NUMBER + 10;
            g.DrawString(string.Format("Рекорд: {0}", highScore), fontStats, Brushes.Orange, new Point(statsLeftOffset, 130));
            g.DrawString(string.Format("Длина змейки: {0}", snake.Count), fontStats, Brushes.Lime, new Point(statsLeftOffset, 10));
            g.DrawString(string.Format("Скорость: {0}", initialSnakeSpeedInterval - TimeGame.Interval + 5), fontStats, Brushes.Lime, new Point(statsLeftOffset, 30));
            g.DrawString(string.Format("Очки: {0}", points), fontStats, Brushes.Goldenrod, new Point(statsLeftOffset, 50));
            g.DrawString(string.Format("Еды съедено: {0}", foodEaten), fontStats, Brushes.Crimson, new Point(statsLeftOffset, 70));
            g.DrawString(string.Format("Уровень: {0}", selectedLevel), fontStats, Brushes.Cyan, new Point(statsLeftOffset, 90));
            g.DrawString(string.Format("Цель: длина {0}", WIN_SNAKE_LENGTH), fontStats,
            Brushes.LightGreen, new Point(statsLeftOffset, 110));
            if (isGamePaused)
                g.DrawString("Игра на паузе...", fontStats, Brushes.Yellow, new Point(statsLeftOffset, 350));
            if (isGameEnded)
                g.DrawString("Игра окончена", fontStats, Brushes.Red, new Point(statsLeftOffset, 370));
            fontStats.Dispose();
        }
        private void DrawBonuses(Graphics g)
        {
            foreach (Bonus b in bonuses)
            {
                Rectangle rect = new Rectangle(
                    FIELD_LEFT_OFFSET_PIXELS + b.Position.Y * CELL_SIZE_PIXELS + 3,
                    FIELD_TOP_OFFESET_PIXELS + b.Position.X * CELL_SIZE_PIXELS + 3,
                    CELL_SIZE_PIXELS - 6, CELL_SIZE_PIXELS - 6);
                Color color;
                string label;
                switch (b.Type)
                {
                    case BonusType.GoldenApple: color = Color.Gold; label = "G"; break;
                    case BonusType.Scissors: color = Color.Silver; label = "N"; break;
                    case BonusType.Freeze: color = Color.LightBlue; label = "F"; break;
                    default: color = Color.MediumPurple; label = "P"; break;
                }
                using (var br = new SolidBrush(color))
                    g.FillEllipse(br, rect);

                using (var pen = new Pen(Color.White, 2))
                    g.DrawEllipse(pen, rect);

                using (var font = new Font("Consolas", 12, FontStyle.Bold))
                    g.DrawString(label, font, Brushes.Black, rect.X + 7, rect.Y + 3);
            }
        }
        private void FrmSnake_Load(object sender, EventArgs e)
        {
            DoubleBuffered = true;
            BackColor = Color.Black;
            timerBonusSpawn.Tick += TimerBonusSpawn_Tick;
            timerArenaShift.Tick += TimerArenaShift_Tick;
            if (levelConfig == null)
                SetLevel("Средний");
            LoadHighScore();
            StartGame();
        }
        private async void StartGame()
        {
            await Task.Delay(200);  
            SoundManager.PlayGameMusic();
            bonuses.Clear();
            ghostUntil = DateTime.MinValue;
            tempSpeedMultiplier = 1.0;
            tempSpeedEnd = DateTime.MinValue;
            timerBonusSpawn.Start();
            InitializeSnake();
            GenerateFood();
            isGameEnded = false;
            isGamePaused = false;
            foodAlpha = 255;
            foodAlphaInc = -25;
            points = 0;
            foodEaten = 0;
            bonusesCollected = 0;
            TimeGame.Interval = initialSnakeSpeedInterval;
            TimeGame.Start();
            TimerFoodBlink.Start();
            Invalidate();
            timerArenaShift.Enabled = levelConfig != null && levelConfig.HasShiftingArena;
            arenaShiftDir = 1;
            reversePortals = false;
        }
        private void PauseOrUnpauseGame()
        {
            SoundManager.StopMusic();
            SoundManager.PlayGameMusic();
            if (isGameEnded) return;

            if (!isGamePaused)
            {
                TimeGame.Stop();
                TimerFoodBlink.Stop();
                Invalidate();
            }
            else
            {
                TimeGame.Start();
                TimerFoodBlink.Start();
            }
            isGamePaused = !isGamePaused;
            Invalidate();
        }
        private void MoveSnake()
        {   
            LinkedListNode<Point> head = snake.First;
            Point newHead = new Point(0, 0);
            switch (snakeDirection)
            {
                case SnakeDirection.Left: newHead = new Point(head.Value.X, head.Value.Y - 1); break;
                case SnakeDirection.Right: newHead = new Point(head.Value.X, head.Value.Y + 1); break;
                case SnakeDirection.Down: newHead = new Point(head.Value.X + 1, head.Value.Y); break;
                case SnakeDirection.Up: newHead = new Point(head.Value.X - 1, head.Value.Y); break;
            }
            if (DateTime.Now > ghostUntil)
                foreach (Point p in snake)
                {
                    if (p.X == newHead.X && p.Y == newHead.Y)
                    {
                        Invalidate();
                        GameOver();
                        return;
                    }
                }
            if (levelConfig.WrapThroughWalls)
            {
                newHead = new Point(
                    (newHead.X + ROWS_NUMBER) % ROWS_NUMBER,
                    (newHead.Y + COLS_NUMBER) % COLS_NUMBER);
            }
            snake.AddFirst(newHead);
            if (newHead.X == food.X && newHead.Y == food.Y)
            {
                AddPlayerPoints();
                foodEaten++;
                SoundManager.PlayEat();
                GenerateFood();
            }
            else
            {
                snake.RemoveLast();
            }
            for (int i = bonuses.Count - 1; i >= 0; i--)
            {
                if (bonuses[i].Position.X == newHead.X && bonuses[i].Position.Y == newHead.Y)
                {
                    ApplyBonus(bonuses[i]);
                    bonuses.RemoveAt(i);
                }
            }
            CheckTileUnderHead();
            CheckPortal();
                        if (snake.Count >= WIN_SNAKE_LENGTH)
                        {
                            WinGame();
                            return;
                        }                          
        }
        private void WinGame()
        {
            isGameEnded = true;
            TimeGame.Stop();
            TimerFoodBlink.Stop();
            timerBonusSpawn?.Stop();
            timerArenaShift?.Stop();

            if (points > highScore)
            {
                highScore = points;
                SaveHighScore();
            }

            Invalidate();
            var form = new GameOverForm("ПОБЕДА!", foodEaten, bonusesCollected, points, highScore, true);
            var result = form.ShowDialog();

            if (result == DialogResult.Yes)
            {
                StartGame();
            }
            else
            {
                foreach (Form f in Application.OpenForms)
                {
                    if (f is MenuForm)
                    {
                        f.Show();
                        break;
                    }
                }
                SoundManager.PlayMenuMusic();
                this.Close();
            }
        }
        private void ApplyBonus(Bonus b)
        {
            bonusesCollected++;
            SoundManager.PlayEat();
            switch (b.Type)
            {
                case BonusType.GoldenApple:
                    points += 750;
                    tempSpeedMultiplier = 0.7;
                    tempSpeedEnd = DateTime.Now.AddSeconds(5);
                    break;

                case BonusType.Scissors:
                    for (int i = 0; i < 2 && snake.Count > 2; i++)
                        snake.RemoveLast();
                    break;

                case BonusType.Freeze:
                    tempSpeedMultiplier = 1.6;
                    tempSpeedEnd = DateTime.Now.AddSeconds(5);
                    break;

                case BonusType.Ghost:
                    ghostUntil = DateTime.Now.AddSeconds(6);
                    break;
            }
            Invalidate();
        }
        private void GenerateFood()
        {
            int attempts = 0;
            do
            {
                food = new Point(rand.Next(0, ROWS_NUMBER), rand.Next(0, COLS_NUMBER));
                attempts++;
                if (attempts > 1000) break;  
            }
            while (IsCellBlocked(food));

            if (TimeGame.Interval > 80)
                TimeGame.Interval -= SPEED_INCREMENT_BY;

            foodAlpha = 255;
            foodAlphaInc = -25;
        }
        private bool IsCellBlocked(Point p)
        {
            if (levelConfig != null)
            {
                CellType cell = levelConfig.Cells[p.X, p.Y];
                if (cell == CellType.Wall || cell == CellType.GateRed ||
                    cell == CellType.GateBlue || cell == CellType.Portal)
                    return true;
            }
            foreach (Point s in snake)
                if (s.X == p.X && s.Y == p.Y)
                    return true;

            return false;
        }
        private void FrmSnake_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.HighQuality;
            DrawGrid(g);
            DrawFood(g);
            DrawBonuses(g);
            DrawSnake(g);
            DrawStatsAndKeyboardHints(g);
        }
        private void DrawGrid(Graphics g)
        {
            for (int row = 0; row < ROWS_NUMBER; row++)
            {
                for (int col = 0; col < COLS_NUMBER; col++)
                {
                    Color cellColor = ((row + col) % 2 == 0) ? COLOR_LIGHT : COLOR_DARK;
                    Rectangle cellRect = new Rectangle(
                        FIELD_LEFT_OFFSET_PIXELS + col * CELL_SIZE_PIXELS,
                        FIELD_TOP_OFFESET_PIXELS + row * CELL_SIZE_PIXELS,
                        CELL_SIZE_PIXELS, CELL_SIZE_PIXELS);
                    using (SolidBrush brush = new SolidBrush(cellColor))
                        g.FillRectangle(brush, cellRect);
                    if (levelConfig != null)
                    {
                        CellType cell = levelConfig.Cells[row, col];
                        if (cell == CellType.Wall)
                        {
                            using (var b = new SolidBrush(Color.Gray))
                                g.FillRectangle(b, cellRect);
                        }
                        else if (cell == CellType.PlateRed)
                        {
                            using (var b = new SolidBrush(Color.Red))
                                g.FillEllipse(b, cellRect);
                        }
                        else if (cell == CellType.PlateBlue)
                        {
                            using (var b = new SolidBrush(Color.Blue))
                                g.FillEllipse(b, cellRect);
                        }
                        else if (cell == CellType.GateRed)
                        {
                            using (var b = new SolidBrush(Color.DarkRed))
                                g.FillRectangle(b, cellRect);
                        }
                        else if (cell == CellType.GateBlue)
                        {
                            using (var b = new SolidBrush(Color.DarkBlue))
                                g.FillRectangle(b, cellRect);
                        }
                        else if (cell == CellType.Portal)
                        {
                            using (var b = new SolidBrush(Color.Magenta))
                                g.FillEllipse(b, cellRect);
                        }
                    }
                }
            }
        }
        private void DrawSnake(Graphics g)
        {
            int snakePoint = 0;
            Color darkBlue = Color.FromArgb(30, 60, 120);
            Color lightBlue = Color.FromArgb(70, 180, 255);
            foreach (Point p in snake)
            {
                Rectangle snakeBodyRestangle = new Rectangle(
                    FIELD_LEFT_OFFSET_PIXELS + p.Y * CELL_SIZE_PIXELS + 1,
                    FIELD_TOP_OFFESET_PIXELS + p.X * CELL_SIZE_PIXELS + 1,
                    CELL_SIZE_PIXELS - 1, CELL_SIZE_PIXELS - 1);
                Brush brushSnakeBodyGradient = new LinearGradientBrush(
                    snakeBodyRestangle,
                    snakePoint == 0 ? darkBlue : lightBlue,
                    snakePoint == 0 ? lightBlue : darkBlue,
                    100, true);
                g.FillRectangle(brushSnakeBodyGradient, snakeBodyRestangle);
                brushSnakeBodyGradient.Dispose();
                if (snakePoint == 0)
                {
                    int offsetLeftEyeX = 0, offsetLeftEyeCircleX = 0;
                    int offsetLeftEyeY = 0, offsetLeftEyeCircleY = 0;
                    int offsetRightEyeX = 0, offsetRightEyeCircleX = 0;
                    int offsetRightEyeY = 0, offsetRightEyeCircleY = 0;
                    int eyeWidth = 0, eyeHeight = 0;
                    switch (snakeDirection)
                    {
                        case SnakeDirection.Left:
                            eyeWidth = 10; eyeHeight = 3; offsetLeftEyeX = 5; offsetLeftEyeY = 22; offsetRightEyeX = 5; offsetRightEyeY = 5;
                            offsetLeftEyeCircleX = 7; offsetRightEyeCircleX = 7; offsetLeftEyeCircleY = 22; offsetRightEyeCircleY = 5;
                            break;
                        case SnakeDirection.Right:
                            eyeWidth = 10; eyeHeight = 3; offsetLeftEyeX = CELL_SIZE_PIXELS - eyeWidth - 5; offsetLeftEyeY = 5; offsetRightEyeX = CELL_SIZE_PIXELS - eyeWidth - 5; offsetRightEyeY = 22;
                            offsetLeftEyeCircleX = CELL_SIZE_PIXELS - eyeWidth - 5 + 5;
                            offsetRightEyeCircleX = CELL_SIZE_PIXELS - eyeWidth - 5 + 5;
                            offsetLeftEyeCircleY = 5; offsetRightEyeCircleY = 22;
                            break;
                        case SnakeDirection.Up:
                            eyeWidth = 3; eyeHeight = 10; offsetLeftEyeX = 5; offsetLeftEyeY = 5; offsetRightEyeX = 22; offsetRightEyeY = 5;
                            offsetLeftEyeCircleX = offsetLeftEyeX; offsetRightEyeCircleX = offsetRightEyeX;
                            offsetLeftEyeCircleY = offsetLeftEyeY + 2; offsetRightEyeCircleY = offsetRightEyeY + 2;
                            break;
                        case SnakeDirection.Down:
                            eyeWidth = 3; eyeHeight = 10; offsetLeftEyeX = 22; offsetLeftEyeY = CELL_SIZE_PIXELS - eyeHeight - 5; offsetRightEyeX = 5; offsetRightEyeY = CELL_SIZE_PIXELS - eyeHeight - 5;
                            offsetLeftEyeCircleX = offsetLeftEyeX; offsetRightEyeCircleX = offsetRightEyeX;
                            offsetLeftEyeCircleY = CELL_SIZE_PIXELS - eyeHeight - 5 + 5; offsetRightEyeCircleY = CELL_SIZE_PIXELS - eyeHeight - 5 + 5;
                            break;
                    }
                    g.FillEllipse(Brushes.Yellow, new Rectangle(
                        FIELD_LEFT_OFFSET_PIXELS + p.Y * CELL_SIZE_PIXELS + 1 + offsetRightEyeX,
                        FIELD_TOP_OFFESET_PIXELS + p.X * CELL_SIZE_PIXELS + 1 + offsetRightEyeY,
                        eyeWidth, eyeHeight));
                    g.FillEllipse(Brushes.Black, new Rectangle(
                        FIELD_LEFT_OFFSET_PIXELS + p.Y * CELL_SIZE_PIXELS + 1 + offsetRightEyeCircleX,
                        FIELD_TOP_OFFESET_PIXELS + p.X * CELL_SIZE_PIXELS + 1 + offsetRightEyeCircleY,
                        3, 3));
                    g.FillEllipse(Brushes.Yellow, new Rectangle(
                        FIELD_LEFT_OFFSET_PIXELS + p.Y * CELL_SIZE_PIXELS + 1 + offsetLeftEyeX,
                        FIELD_TOP_OFFESET_PIXELS + p.X * CELL_SIZE_PIXELS + 1 + offsetLeftEyeY,
                        eyeWidth, eyeHeight));
                    g.FillEllipse(Brushes.Black, new Rectangle(
                        FIELD_LEFT_OFFSET_PIXELS + p.Y * CELL_SIZE_PIXELS + 1 + offsetLeftEyeCircleX,
                        FIELD_TOP_OFFESET_PIXELS + p.X * CELL_SIZE_PIXELS + 1 + offsetLeftEyeCircleY,
                        3, 3));
                }
                snakePoint++;
            }
        }
        private void DrawFood(Graphics g)
        {
            Rectangle foodRectangle = new Rectangle(
                FIELD_LEFT_OFFSET_PIXELS + food.Y * CELL_SIZE_PIXELS + 1,
                FIELD_TOP_OFFESET_PIXELS + food.X * CELL_SIZE_PIXELS + 1,
                CELL_SIZE_PIXELS - 1, CELL_SIZE_PIXELS - 1);
            Brush brushFood = new LinearGradientBrush(foodRectangle,
                Color.FromArgb(foodAlpha, Color.Crimson.R, Color.Crimson.G, Color.Crimson.B),
                Color.FromArgb(foodAlpha, Color.RosyBrown.R, Color.RosyBrown.G, Color.RosyBrown.B),
                100, true);
            g.FillEllipse(brushFood, foodRectangle);
            Brush brushFoodBorder = new SolidBrush(Color.FromArgb(foodAlpha, Color.Red.R, Color.Red.G, Color.Red.B));
            Pen penFoodBorder = new Pen(brushFoodBorder);
            g.DrawEllipse(penFoodBorder, foodRectangle);
            brushFood.Dispose();
            penFoodBorder.Dispose();
            brushFoodBorder.Dispose();
        }
        private void AddPlayerPoints()
        {
            if (food.X == 0 && food.Y == 0 || food.X == ROWS_NUMBER - 1 && food.Y == 0 || food.X == ROWS_NUMBER - 1 && food.Y == COLS_NUMBER - 1 || food.X == 0 && food.Y == COLS_NUMBER - 1)
                points += 1000;
            else if (food.X == 0 || food.X == ROWS_NUMBER - 1 || food.Y == COLS_NUMBER - 1)
                points += 500;
            else
                points += 250;
        }

        private void GameOver()
        {
            SoundManager.StopMusic();
            SoundManager.PlayCrash();

            isGameEnded = true;
            TimeGame.Stop();
            TimerFoodBlink.Stop();
            timerBonusSpawn.Stop();
            timerArenaShift.Stop();

            if (points > highScore)
            {
                highScore = points;
                SaveHighScore();
            }

            Invalidate();

            var form = new GameOverForm("КОНЕЦ ИГРЫ", foodEaten, bonusesCollected, points, highScore, false);
            var result = form.ShowDialog();

            if (result == DialogResult.Yes)
            {
                StartGame();
            }
            else
            {
                foreach (Form f in Application.OpenForms)
                {
                    if (f is MenuForm)
                    {
                        f.Show();
                        break;
                    }
                }
                SoundManager.PlayMenuMusic();
                this.Close();
            }
        }
        private bool IsGameOver()
        {
            LinkedListNode<Point> head = snake.First;
            int nx = head.Value.X, ny = head.Value.Y;
            switch (snakeDirection)
            {
                case SnakeDirection.Left: ny--; break;
                case SnakeDirection.Right: ny++; break;
                case SnakeDirection.Up: nx--; break;
                case SnakeDirection.Down: nx++; break;
            }
            if (levelConfig.WrapThroughWalls)
            {
                nx = (nx + ROWS_NUMBER) % ROWS_NUMBER;
                ny = (ny + COLS_NUMBER) % COLS_NUMBER;
            }
            else
            {
                if (nx < 0 || nx >= ROWS_NUMBER || ny < 0 || ny >= COLS_NUMBER)
                    return true;
            }
            CellType cell = levelConfig.Cells[nx, ny];
            if (cell == CellType.Wall || cell == CellType.GateRed || cell == CellType.GateBlue)
                return true;

            return false;   
        }
        private void TimeGame_Tick(object sender, EventArgs e)
        {
            if (DateTime.Now > tempSpeedEnd)
                tempSpeedMultiplier = 1.0;
            int baseInterval = levelConfig != null ? levelConfig.BaseInterval : initialSnakeSpeedInterval;
            TimeGame.Interval = (int)(baseInterval * tempSpeedMultiplier);
            if (IsGameOver())
                GameOver();
            else
            {
                MoveSnake();
                Invalidate();
            }
        }
        private void ChangeSnakeDirection(SnakeDirection restrictedDirection, SnakeDirection newDirection)
        {
            if (snakeDirection != restrictedDirection)
                snakeDirection = newDirection;
        }
        private void FrmSnake_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.A:
                    ChangeSnakeDirection(SnakeDirection.Right, SnakeDirection.Left);
                    break;
                case Keys.Right:
                case Keys.D:
                    ChangeSnakeDirection(SnakeDirection.Left, SnakeDirection.Right);
                    break;
                case Keys.Down:
                case Keys.S:
                    ChangeSnakeDirection(SnakeDirection.Up, SnakeDirection.Down);
                    break;
                case Keys.Up:
                case Keys.W:
                    ChangeSnakeDirection(SnakeDirection.Down, SnakeDirection.Up);
                    break;
                case Keys.Escape:
                    TimeGame.Stop();
                    TimerFoodBlink.Stop();
                    Close();
                    break;
                case Keys.Space:
                    if (isGameEnded && !TimeGame.Enabled)
                        StartGame();
                    else
                        PauseOrUnpauseGame();
                    break;
            }
        }
        private void TimerFoodBlink_Tick(object sender, EventArgs e)
        {
            if (foodAlpha + 25 > 255) foodAlphaInc = -25;
            else if (foodAlpha - 25 < 0) foodAlphaInc = 25;
            foodAlpha += foodAlphaInc;
            Invalidate();
            bonuses.RemoveAll(b => !b.IsAlive);
        }
        private void TimerBonusSpawn_Tick(object sender, EventArgs e)
        {
            if (isGamePaused || isGameEnded) return;
            if (bonuses.Count >= 2) return;
            if (bonusRand.Next(0, 100) >= 40) return;

            for (int tries = 0; tries < 50; tries++)
            {
                int r = bonusRand.Next(1, ROWS_NUMBER - 1);
                int c = bonusRand.Next(1, COLS_NUMBER - 1);
                Point p = new Point(r, c);

                if (IsCellBlocked(p)) continue;
                if (r == food.X && c == food.Y) continue;

                BonusType type = (BonusType)bonusRand.Next(0, 4);
                bonuses.Add(new Bonus
                {
                    Type = type,
                    Position = p,
                    ExpiresAt = DateTime.Now.AddSeconds(8)
                });
                return;
            }
        }
        public void SetLevelFromMenu(string level)
        {
            selectedLevel = level;
            switch (level)
            {
                case "Медленный": initialSnakeSpeedInterval = 400; break;
                case "Средний": initialSnakeSpeedInterval = 300; break;
                case "Быстрый": initialSnakeSpeedInterval = 180; break;
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            foreach (Form f in Application.OpenForms)
            {
                if (f is MenuForm)
                {
                    f.Show();
                    break;
                }
            }
            SoundManager.PlayMenuMusic();
        }
        private void CheckTileUnderHead()
        { 
            var head = snake.First.Value;
            CellType cell = levelConfig.Cells[head.X, head.Y];
            if (cell == CellType.PlateRed)
                ToggleGates(CellType.GateRed, ref gateRedOpen, levelConfig.GateRedPositions);
            reversePortals = !reversePortals;
            if (cell == CellType.PlateBlue)
                ToggleGates(CellType.GateBlue, ref gateBlueOpen, levelConfig.GateBluePositions);
            reversePortals = !reversePortals;
            Invalidate();
        }
        private void ToggleGates(CellType gate, ref bool isOpen, List<Point> positions)
        {
            isOpen = !isOpen;
            foreach (Point p in positions)
                levelConfig.Cells[p.X, p.Y] = isOpen ? CellType.Empty : gate;
            Invalidate();
        }
        private void CheckPortal()
        {
            if (levelConfig == null) return;
            var head = snake.First.Value;
            bool fromA = head.X == levelConfig.PortalA.X && head.Y == levelConfig.PortalA.Y;
            bool fromB = head.X == levelConfig.PortalB.X && head.Y == levelConfig.PortalB.Y;
            if (!fromA && !fromB) return;
            if (levelConfig.PortalMode == PortalMode.OneWay)
            {
                if (!reversePortals && fromA)
                    TeleportTo(levelConfig.PortalB);
                else if (reversePortals && fromB)
                    TeleportTo(levelConfig.PortalA);
            }
            else
            {
                if (fromA) TeleportTo(levelConfig.PortalB);
                else if (fromB) TeleportTo(levelConfig.PortalA);
            }
        }
        private void TeleportTo(Point target)
        {
            snake.First.Value = target;
            Invalidate();
        }
        private int arenaShiftDir = 1; 
        private void TimerArenaShift_Tick(object sender, EventArgs e)
        {
            if (isGamePaused || isGameEnded || levelConfig == null || !levelConfig.HasShiftingArena) return;
            int midCol = COLS_NUMBER / 2;
            for (int r = 2; r < ROWS_NUMBER - 2; r++)
                if (levelConfig.Cells[r, midCol] == CellType.Wall)
                    levelConfig.Cells[r, midCol] = CellType.Empty;
            int newMid = midCol + arenaShiftDir;
            if (newMid <= 1 || newMid >= COLS_NUMBER - 2)
            {
                arenaShiftDir = -arenaShiftDir;
                newMid = midCol + arenaShiftDir;
            }
            for (int r = 2; r < ROWS_NUMBER - 2; r++)
                levelConfig.Cells[r, newMid] = CellType.Wall;
            foreach (Point p in snake)
            {
                if (levelConfig.Cells[p.X, p.Y] == CellType.Wall)
                {
                    GameOver();
                    return;
                }
            }
            Invalidate();
        }
        private void LoadHighScore()
        {
            try
            {
                if (File.Exists(highScorePath))
                {
                    string text = File.ReadAllText(highScorePath);
                    if (int.TryParse(text, out int hs))
                        highScore = hs;
                }
            }
            catch { highScore = 0; }
        }

        private void SaveHighScore()
        {
            try
            {
                File.WriteAllText(highScorePath, highScore.ToString());
            }
            catch 
            {

            }
        }
    }
}
