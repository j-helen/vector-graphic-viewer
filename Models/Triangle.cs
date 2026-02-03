using System;
using System.Windows;
using System.Windows.Media;

namespace VectorGraphicViewer.Models
{
    /// <summary>
    /// Represents a triangle shape
    /// </summary>
    public class Triangle : IShape
    {
        public Point PointA { get; set; }
        public Point PointB { get; set; }
        public Point PointC { get; set; }
        public bool Filled { get; set; }
        public Color ShapeColor { get; set; }

        public void Draw(DrawingContext drawingContext, double scale, Point offset)
        {
            var pen = new Pen(new SolidColorBrush(ShapeColor), 1 * scale);
            pen.Freeze();

            var brush = Filled ? new SolidColorBrush(ShapeColor) : null;
            brush?.Freeze();

            var figure = new PathFigure
            {
                StartPoint = new Point(PointA.X * scale + offset.X, PointA.Y * scale + offset.Y),
                IsClosed = true
            };

            figure.Segments.Add(new LineSegment(
                new Point(PointB.X * scale + offset.X, PointB.Y * scale + offset.Y), true));
            figure.Segments.Add(new LineSegment(
                new Point(PointC.X * scale + offset.X, PointC.Y * scale + offset.Y), true));

            var geometry = new PathGeometry();
            geometry.Figures.Add(figure);
            geometry.Freeze();

            drawingContext.DrawGeometry(brush, pen, geometry);
        }

        public Rect GetBounds()
        {
            double minX = Math.Min(Math.Min(PointA.X, PointB.X), PointC.X);
            double maxX = Math.Max(Math.Max(PointA.X, PointB.X), PointC.X);
            double minY = Math.Min(Math.Min(PointA.Y, PointB.Y), PointC.Y);
            double maxY = Math.Max(Math.Max(PointA.Y, PointB.Y), PointC.Y);

            return new Rect(minX, minY, maxX - minX, maxY - minY);
        }
    }
}
