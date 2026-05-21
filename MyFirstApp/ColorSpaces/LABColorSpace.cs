using MyFirstApp.Points;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.ColorSpaces
{
    internal class LABColorSpace: ColorSpaceBase
    {
        public override void Generate()
        {
            Points.Clear();

            for (float l = 0; l <= 100; l += 5)
            {
                for (float h = 0; h < 360; h += 10)
                {
                    float maxChroma =
                    100f *
                    (1f - Math.Abs(l - 50f) / 50f);
                    for (float c = 0; c <= maxChroma; c += 5)
                    {

                        float angle =
                            h * (float)Math.PI / 180f;

                        float x =
                            c * (float)Math.Cos(angle);

                        float z =
                            c * (float)Math.Sin(angle);

                        float y =
                            (l / 100f) * 2f - 1f;

                        // Convert LCh -> LAB

                        float a =
                            c * (float)Math.Cos(angle);

                        float b =
                            c * (float)Math.Sin(angle);

                        float r, g, bb;

                        bool valid =
                            LABtoRGB(
                                l,
                                a,
                                b,
                                out r,
                                out g,
                                out bb);

                        if (!valid)
                            continue;

                        Color color =
                            Color.FromArgb(
                                (int)(r * 255),
                                (int)(g * 255),
                                (int)(bb * 255));

                        Points.Add(
                            new LABPoint(
                                x / 100f,
                                y,
                                z / 100f,
                                l,
                                a,
                                b,
                                color));
                    }
                }
            }
        }
        bool LABtoRGB(
        float l,
        float a,
        float b,
        out float r,
        out float g,
        out float bb)
        {
            float y = (l + 16f) / 116f;
            float x = a / 500f + y;
            float z = y - b / 200f;

            x = PivotXYZ(x) * 95.047f;
            y = PivotXYZ(y) * 100.000f;
            z = PivotXYZ(z) * 108.883f;

            x /= 100f;
            y /= 100f;
            z /= 100f;

            r =
                x * 3.2406f +
                y * -1.5372f +
                z * -0.4986f;

            g =
                x * -0.9689f +
                y * 1.8758f +
                z * 0.0415f;

            bb =
                x * 0.0557f +
                y * -0.2040f +
                z * 1.0570f;

            r = PivotRGB(r);
            g = PivotRGB(g);
            bb = PivotRGB(bb);

            // VALIDATION HERE

            if (r < 0 || r > 1 ||
                g < 0 || g > 1 ||
                bb < 0 || bb > 1)
            {
                return false;
            }

            return true;
        }
        float PivotXYZ(float n)
        {
            float cube = n * n * n;

            return cube > 0.008856f
                ? cube
                : (n - 16f / 116f) / 7.787f;
        }

        float PivotRGB(float n)
        {
            return n > 0.0031308f
                ? 1.055f *
                  (float)Math.Pow(n, 1f / 2.4f)
                  - 0.055f
                : 12.92f * n;
        }

        int Clamp(int v)
        {
            if (v < 0) return 0;
            if (v > 255) return 255;
            return v;
        }
    }
}
