using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.Points
{
    internal abstract class BasePoint
    {
        public float X;
        public float Y;
        public float Z;

        public Color Color;

        protected BasePoint(
            float x,
            float y,
            float z,
            Color color)
        {
            X = x;
            Y = y;
            Z = z;
            Color = color;
        }

        public abstract string GetInfo();
    }
}
