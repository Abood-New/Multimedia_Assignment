using MyFirstApp.Points;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.ColorSpaces
{
    internal class YCbCrColorSpace: ColorSpaceBase
    {
        public override void Generate()
        {
            Points.Clear();

            for (float y = 0; y <= 255; y += 16)
            {
                for (float cb = 0; cb <= 255; cb += 16)
                {
                    for (float cr = 0; cr <= 255; cr += 16)
                    {
                        float r =
                            y +
                            1.402f * (cr - 128f);

                        float g =
                            y
                            - 0.344136f * (cb - 128f)
                            - 0.714136f * (cr - 128f);

                        float b =
                            y +
                            1.772f * (cb - 128f);

                        // VALIDATION

                        if (r < 0 || r > 255 ||
                            g < 0 || g > 255 ||
                            b < 0 || b > 255)
                        {
                            continue;
                        }

                        Color color =
                            Color.FromArgb(
                                (int)r,
                                (int)g,
                                (int)b);

                        // 3D MAPPING

                        float x =
                            (cr - 128f) / 128f;

                        float yy =
                            (y / 255f) * 2f - 1f;

                        float z =
                            (cb - 128f) / 128f;

                        Points.Add(
                            new YCbCrPoint(
                                x,
                                yy,
                                z,
                                y,
                                cb,
                                cr,
                                color));
                    }
                }
            }
        }
    }
}
