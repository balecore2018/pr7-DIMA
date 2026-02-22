using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace pr7.classes
{
    public abstract class Shape
    {
        public double X { get; set; }
        public double Y { get; set; }
        public Shape(double x, double y)
        {
            X = x;
            Y = y;
        }
        public abstract void Draw(Canvas canvas);
    }
}
