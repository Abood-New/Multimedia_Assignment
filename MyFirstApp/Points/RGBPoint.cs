using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.Points
{
    internal class RGBPoint: BasePoint
    {
        public int R;
        public int G;
        public int B;

        public RGBPoint(
            float x,
            float y,
            float z,
            int r,
            int g,
            int b)
            : base(
                x,
                y,
                z,
                Color.FromArgb(r, g, b))
        {
            R = r;
            G = g;
            B = b;
        }

        public override string GetInfo()
        {
            return $"R:{R} G:{G} B:{B}";
        }
    }
}
