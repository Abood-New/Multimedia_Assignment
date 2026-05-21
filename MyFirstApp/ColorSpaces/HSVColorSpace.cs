using MyFirstApp.Points;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.ColorSpaces
{
    internal class HSVColorSpace: ColorSpaceBase
    {
        public override void Generate()
        {
            Points.Clear();

            for (float h = 0; h < 360; h += 10)
            {
                for (float s = 0; s <= 1; s += 0.1f)
                {
                    for (float v = 0; v <= 1; v += 0.1f)
                    {
                        float angle =
                            h * (float)Math.PI / 180f;

                        float radius = s * v;

                        float x =
                            radius * (float)Math.Cos(angle);

                        float z =
                            radius * (float)Math.Sin(angle);

                        float y =
                            v * 2f - 1f;

                        Color color =
                            HSVtoRGB(h, s, v);

                        Points.Add(
                            new HSVPoint(
                                x,
                                y,
                                z,
                                h,
                                s,
                                v,
                                color));
                    }
                }
            }
        }
        Color HSVtoRGB(float h, float s, float v)
        {
            float c = v * s;
            float x = c * (1 - Math.Abs((h / 60f) % 2 - 1));
            float m = v - c;

            float r = 0;
            float g = 0;
            float b = 0;

            if (h < 60)
            {
                r = c; g = x; b = 0;
            }
            else if (h < 120)
            {
                r = x; g = c; b = 0;
            }
            else if (h < 180)
            {
                r = 0; g = c; b = x;
            }
            else if (h < 240)
            {
                r = 0; g = x; b = c;
            }
            else if (h < 300)
            {
                r = x; g = 0; b = c;
            }
            else
            {
                r = c; g = 0; b = x;
            }

            int R = (int)((r + m) * 255);
            int G = (int)((g + m) * 255);
            int B = (int)((b + m) * 255);

            return Color.FromArgb(R, G, B);
        }
    }
}
