using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.Points
{
    internal class CMYKPoint: BasePoint
    {
        public float X;
        public float Y;
        public float Z;

        public float C;
        public float M;
        public float YK;
        public float K;

        public Color Color;

        public CMYKPoint(
            float x,
            float y,
            float z,
            float c,
            float m,
            float yk,
            float k,
            Color color)
            : base (
                  x,y,z,color)
        {
            X = x;
            Y = y;
            Z = z;

            C = c;
            M = m;
            YK = yk;
            K = k;

            Color = color;
        }

        public override string GetInfo()
        {
            return
                $"C:{C:F0} " +
                $"M:{M:F2} " +
                $"Y:{Y:F2}" +
                $"K:{K:F2}";
        }
    }
}
