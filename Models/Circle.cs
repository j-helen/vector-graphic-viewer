using System;
using System.Windows;
using System.Windows.Media;

namespace VectorGraphicViewer.Models
{
    /// <summary>
    /// Represents a circle shape
    /// </summary>
    public class Circle : IShape
    {
        public Point Center { get; set; }
        public double Radius { get; set; }
        public bool Filled { get; set; }
        public Color ShapeColor { get; set; }

        public void Draw(DrawingContext drawingContext, double scale, Point offset)
        {
            var pen = new Pen(new SolidColorBrush(ShapeColor), 1 * scale);
            pen.Freeze();

            var brush = Filled ? new SolidColorBrush(ShapeColor) : null;
            brush?.Freeze();

            var center = new Point(
                Center.X * scale + offset.X,
                Center.Y * scale + offset.Y
            );

            drawingContext.DrawEllipse(brush, pen, center, Radius * scale, Radius * scale);
        }

        public Rect GetBounds()
        {
            return new Rect(
                Center.X - Radius,
                Center.Y - Radius,
                Radius * 2,
                Radius * 2
            );
        }
    }
}
