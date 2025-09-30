using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Structures
{
    public struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
        public double DistanceTo(Point other)
        {
            int deltaX = other.X - this.X;
            int deltaY = other.Y - this.Y;
            return Math.Sqrt(deltaX * deltaX + deltaY * deltaY);
        }
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }
}
