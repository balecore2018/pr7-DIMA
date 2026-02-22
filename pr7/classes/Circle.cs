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
    public class Circle : Shape
    {
        public double Radius { get; set; }
        public Circle(double x, double y, double radius) : base(x, y)
        {
            Radius = radius;
        }
        public override void Draw(Canvas canvas)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = Radius * 2,
                Height = Radius * 2,
                Stroke = Brushes.Blue,
                Fill = Brushes.LightBlue,
                StrokeThickness = 2
            };
            Canvas.SetLeft(ellipse, X - Radius);
            Canvas.SetTop(ellipse, Y - Radius);

            canvas.Children.Add(ellipse);
        }
    }
}
