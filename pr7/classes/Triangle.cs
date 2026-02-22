using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace pr7.classes
{
    public class Triangle : Shape
    {
        public double SideLength { get; set; }
        public Triangle(double x, double y, double sideLength) : base(x, y)
        {
            SideLength = sideLength;
        }
        public override void Draw(Canvas canvas)
        {
            double height = SideLength * Math.Sqrt(3) / 2;
            Polygon polygon = new Polygon
            {
                Points = new PointCollection
                {
                    new Point(X, Y - height * 2 / 3),
                    new Point(X - SideLength / 2, Y + height / 3),
                    new Point(X + SideLength / 2, Y + height / 3)
                },
                Stroke = Brushes.Green,
                Fill = Brushes.LightGreen,
                StrokeThickness = 2
            };

            canvas.Children.Add(polygon);
        }
    }
}
