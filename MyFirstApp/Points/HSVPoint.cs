using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.Points
{
    internal class HSVPoint: BasePoint
    {
        public float H;
        public float S;
        public float V;

        public HSVPoint(
            float x,
            float y,
            float z,
            float h,
            float s,
            float v,
            Color color)
            : base(
                x,
                y,
                z,
                color)
        {
            H = h;
            S = s;
            V = v;
        }

        public override string GetInfo()
        {
            return
                $"H:{H:F0} " +
                $"S:{S:F2} " +
                $"V:{V:F2}";
        }
    }
}
