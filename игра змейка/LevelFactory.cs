using System.Drawing;

namespace игра_змейка
{
    public static class LevelFactory
    {
        public static LevelConfig Create(int levelNumber, int rows, int cols,
                                         int baseInterval, int speedInc, bool wrap)
        {
            var cfg = new LevelConfig
            {
                Rows = rows,
                Cols = cols,
                BaseInterval = baseInterval,
                SpeedIncrement = speedInc,
                WrapThroughWalls = wrap,
                Cells = new CellType[rows, cols]
            };

            switch (levelNumber)
            {
                case 1:
                    cfg.WrapThroughWalls = true;
                    break;

                    case 2:
                    cfg.WrapThroughWalls = false;
                    AddBorderWalls(cfg);

                    cfg.Cells[5, 5] = CellType.PlateRed;
                    cfg.Cells[5, cols - 5] = CellType.GateRed;
                    cfg.GateRedPositions.Add(new Point(5, cols - 5));

                    cfg.Cells[rows - 5, 5] = CellType.PlateBlue;
                    cfg.Cells[rows - 5, cols - 5] = CellType.GateBlue;
                    cfg.GateBluePositions.Add(new Point(rows - 5, cols - 5));
                    break;

                case 3:
                    cfg.WrapThroughWalls = false;
                    AddBorderWalls(cfg);
                    for (int r = 3; r < rows - 3; r++)
                        cfg.Cells[r, cols / 2] = CellType.Wall;
                    cfg.PortalA = new Point(3, 3);
                    cfg.PortalB = new Point(rows - 4, cols - 4);
                    cfg.Cells[cfg.PortalA.X, cfg.PortalA.Y] = CellType.Portal;
                    cfg.Cells[cfg.PortalB.X, cfg.PortalB.Y] = CellType.Portal;
                    cfg.GateRedPositions.Add(new Point(5, cols - 5));
                    cfg.PortalMode = PortalMode.Bidirectional;
                    cfg.Cells[5, 5] = CellType.PlateRed;
                    cfg.Cells[5, cols - 5] = CellType.GateRed;
                    cfg.HasShiftingArena = true;
                    cfg.GateBluePositions.Add(new Point(rows - 5, cols - 5));
                    break;
            }
            return cfg;
        }
        private static void AddBorderWalls(LevelConfig cfg)
        {
            for (int c = 0; c < cfg.Cols; c++)
            {
                cfg.Cells[0, c] = CellType.Wall;
                cfg.Cells[cfg.Rows - 1, c] = CellType.Wall;
            }
            for (int r = 0; r < cfg.Rows; r++)
            {
                cfg.Cells[r, 0] = CellType.Wall;
                cfg.Cells[r, cfg.Cols - 1] = CellType.Wall;
            }
        }
    }
}