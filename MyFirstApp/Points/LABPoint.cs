using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.Points
{
    internal class LABPoint: BasePoint
    {
        public float X;
        public float Y;
        public float Z;

        public float L;
        public float A;
        public float B;

        public LABPoint(
            float x,
            float y,
            float z,
            float l,
            float a,
            float b,
            Color color)
            : base(
                x,
                y,
                z,
                color)
        {
            X = x;
            Y = y;
            Z = z;

            L = l;
            A = a;
            B = b;

            Color = color;
        }

        public override string GetInfo()
        {
            return
                $"L:{L:F0} " +
                $"A:{A:F2} " +
                $"B:{B:F2}";
        }
    }
}
