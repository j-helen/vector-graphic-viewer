using System.Windows;
using System.Windows.Media;

namespace VectorGraphicViewer.Models
{
    /// <summary>
    /// Base interface for all drawable shapes. Extensible for new shape types.
    /// </summary>
    public interface IShape
    {
        /// <summary>
        /// Gets the color of the shape
        /// </summary>
        Color ShapeColor { get; }

        /// <summary>
        /// Renders the shape on the given DrawingContext with specified transform
        /// </summary>
        void Draw(DrawingContext drawingContext, double scale, Point offset);

        /// <summary>
        /// Gets the bounding box of the shape for auto-scaling calculations
        /// </summary>
        Rect GetBounds();
    }
}
