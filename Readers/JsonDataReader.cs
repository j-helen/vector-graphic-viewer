using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using VectorGraphicViewer.Models;

namespace VectorGraphicViewer.Readers
{
    /// <summary>
    /// JSON implementation of IDataReader. Extensible - new readers can be added (XmlReader, CsvReader, etc.)
    /// </summary>
    public class JsonDataReader : IDataReader
    {
        public IEnumerable<IShape> ReadShapes(string filePath)
        {
            var shapes = new List<IShape>();
            var json = File.ReadAllText(filePath);
            var jArray = JArray.Parse(json);

            foreach (var item in jArray)
            {
                var type = item["type"]?.ToString();
                IShape? shape = type switch
                {
                    "line" => ParseLine(item),
                    "circle" => ParseCircle(item),
                    "triangle" => ParseTriangle(item),
                    _ => null // Extensible: new shape types can be added here
                };

                if (shape != null)
                {
                    shapes.Add(shape);
                }
            }

            return shapes;
        }

        private Line ParseLine(JToken item)
        {
            return new Line
            {
                PointA = ParsePoint(item["a"]?.ToString() ?? "0;0"),
                PointB = ParsePoint(item["b"]?.ToString() ?? "0;0"),
                ShapeColor = ParseColor(item["color"]?.ToString() ?? "255;0;0;0")
            };
        }

        private Circle ParseCircle(JToken item)
        {
            return new Circle
            {
                Center = ParsePoint(item["center"]?.ToString() ?? "0;0"),
                Radius = item["radius"]?.ToObject<double>() ?? 0,
                Filled = item["filled"]?.ToObject<bool>() ?? false,
                ShapeColor = ParseColor(item["color"]?.ToString() ?? "255;0;0;0")
            };
        }

        private Triangle ParseTriangle(JToken item)
        {
            return new Triangle
            {
                PointA = ParsePoint(item["a"]?.ToString() ?? "0;0"),
                PointB = ParsePoint(item["b"]?.ToString() ?? "0;0"),
                PointC = ParsePoint(item["c"]?.ToString() ?? "0;0"),
                Filled = item["filled"]?.ToObject<bool>() ?? false,
                ShapeColor = ParseColor(item["color"]?.ToString() ?? "255;0;0;0")
            };
        }

        private Point ParsePoint(string pointStr)
        {
            // Handle both ";" and "," as separators within coordinates
            // Format can be "x; y" or "x,y; z" (ignore extra values)
            var parts = pointStr.Split(';');
            
            if (parts.Length < 2)
            {
                return new Point(0, 0);
            }

            // Take first value for X (might contain comma)
            var xStr = parts[0].Trim().Replace(',', '.');
            // Take second value for Y (might contain comma)
            var yStr = parts[1].Trim().Replace(',', '.');

            double x = double.Parse(xStr, CultureInfo.InvariantCulture);
            double y = double.Parse(yStr, CultureInfo.InvariantCulture);

            return new Point(x, y);
        }

        private Color ParseColor(string colorStr)
        {
            var parts = colorStr.Split(';');
            
            if (parts.Length < 4)
            {
                return Colors.Black;
            }

            byte a = byte.Parse(parts[0].Trim());
            byte r = byte.Parse(parts[1].Trim());
            byte g = byte.Parse(parts[2].Trim());
            byte b = byte.Parse(parts[3].Trim());

            return Color.FromArgb(a, r, g, b);
        }
    }
}
