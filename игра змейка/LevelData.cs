
using System.Collections.Generic;
using System.Drawing;

namespace игра_змейка
{
    public enum CellType
    {
        Empty,
        Wall,
        PlateRed,
        PlateBlue,
        GateRed,
        GateBlue,
        Portal
    }

    public enum PortalMode { Bidirectional, OneWay }

    public class LevelConfig
    {
        public List<Point> GateRedPositions = new List<Point>();
        public List<Point> GateBluePositions = new List<Point>();
        public int Rows, Cols;
        public int BaseInterval;
        public int SpeedIncrement;
        public bool WrapThroughWalls;
        public CellType[,] Cells;
        public PortalMode PortalMode = PortalMode.Bidirectional;
        public bool HasShiftingArena;
        public Point PortalA, PortalB;
    }
}