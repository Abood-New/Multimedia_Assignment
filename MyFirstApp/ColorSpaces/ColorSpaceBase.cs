using MyFirstApp.Points;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp.ColorSpaces
{
    internal abstract class ColorSpaceBase
    {
        public List<BasePoint> Points =
        new List<BasePoint>();

        public abstract void Generate();
    }
}
