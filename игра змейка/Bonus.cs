using System;
using System.Drawing;

namespace игра_змейка
{
    public enum BonusType
    {
        GoldenApple,   
        Scissors,      
        Freeze,        
        Ghost         
    }

    public class Bonus
    {
        public BonusType Type;
        public Point Position;
        public DateTime ExpiresAt;
        public bool IsAlive => DateTime.Now < ExpiresAt;
    }
}