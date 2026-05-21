using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.Points
{
    internal class YCbCrPoint: BasePoint
    {
        public float X;
        public float Y;
        public float Z;

        public float Luma;
        public float Cb;
        public float Cr;

        public Color Color;

        public YCbCrPoint(
            float x,
            float y,
            float z,
            float luma,
            float cb,
            float cr,
            Color color)
            : base(
                  x,y,z,color)
        {
            X = x;
            Y = y;
            Z = z;

            Luma = luma;
            Cb = cb;
            Cr = cr;

            Color = color;
        }

        public override string GetInfo()
        {
            return
                $"Y:{Y:F0} " +
                $"Cb:{Cb:F2} " +
                $"Cr:{Cr:F2}";
        }
    }
}
