using MyFirstApp.Points;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.ColorSpaces
{
    internal class CMYKColorSpace : ColorSpaceBase
    {
        public override void Generate()
        {
            Points.Clear();

            for (float c = 0; c <= 1; c += 0.1f)
            {
                for (float m = 0; m <= 1; m += 0.1f)
                {
                    for (float y = 0; y <= 1; y += 0.1f)
                    {
                        for (float k = 0; k <= 1; k += 0.2f)
                        {
                            Color color =
                                CMYKtoRGB(
                                    c,
                                    m,
                                    y,
                                    k);

                            // 3D MAPPING

                            float x =
                                c * 2f - 1f;

                            float yy =
                                k * 2f - 1f;

                            float z =
                                m * 2f - 1f;

                            // Compress shape based on yellow

                            float scale =
                                1f - y * 0.3f;

                            x *= scale;
                            z *= scale;


                            Points.Add(
                                new CMYKPoint(
                                    x,
                                    yy,
                                    z,
                                    c,
                                    m,
                                    y,
                                    k,
                                    color));
                        }
                    }

                }
            }
        }
        Color CMYKtoRGB(
        float c,
        float m,
        float y,
        float k)
        {
            int r =
                (int)(255 *
                (1 - c) *
                (1 - k));

            int g =
                (int)(255 *
                (1 - m) *
                (1 - k));

            int b =
                (int)(255 *
                (1 - y) *
                (1 - k));

            return Color.FromArgb(r, g, b);
        }
    }
}
