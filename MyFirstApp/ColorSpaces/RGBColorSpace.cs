using MyFirstApp.Points;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.ColorSpaces
{
    internal class RGBColorSpace: ColorSpaceBase
    {
        public override void Generate()
        {
            Points.Clear();

            for (int r = 0; r <= 255; r += 16)
            {
                for (int g = 0; g <= 255; g += 16)
                {
                    for (int b = 0; b <= 255; b += 16)
                    {
                        float x =
                            (r / 255f) * 2f - 1f;

                        float y =
                            (g / 255f) * 2f - 1f;

                        float z =
                            (b / 255f) * 2f - 1f;

                        Points.Add(
                            new RGBPoint(
                                x,
                                y,
                                z,
                                r,
                                g,
                                b));
                    }
                }
            }
        }
    }
}
