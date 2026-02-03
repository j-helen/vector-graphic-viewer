using System;
using System.Windows;
using System.Windows.Media;

namespace VectorGraphicViewer.Models
{
    /// <summary>
    /// Represents a line shape
    /// </summary>
    public class Line : IShape
    {
        public Point PointA { get; set; }
        public Point PointB { get; set; }
        public Color ShapeColor { get; set; }

        public void Draw(DrawingContext drawingContext, double scale, Point offset)
        {
            var pen = new Pen(new SolidColorBrush(ShapeColor), 1 * scale);
            pen.Freeze();

            var startPoint = new Point(
                PointA.X * scale + offset.X,
                PointA.Y * scale + offset.Y
            );

            var endPoint = new Point(
                PointB.X * scale + offset.X,
                PointB.Y * scale + offset.Y
            );

            drawingContext.DrawLine(pen, startPoint, endPoint);
        }

        public Rect GetBounds()
        {
            double minX = Math.Min(PointA.X, PointB.X);
            double maxX = Math.Max(PointA.X, PointB.X);
            double minY = Math.Min(PointA.Y, PointB.Y);
            double maxY = Math.Max(PointA.Y, PointB.Y);

            return new Rect(minX, minY, maxX - minX, maxY - minY);
        }
    }
}
