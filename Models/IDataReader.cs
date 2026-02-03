using System.Collections.Generic;

namespace VectorGraphicViewer.Models
{
    /// <summary>
    /// Interface for data readers. Extensible for new formats (XML, CSV, etc.)
    /// </summary>
    public interface IDataReader
    {
        /// <summary>
        /// Reads shapes from the specified file path
        /// </summary>
        IEnumerable<IShape> ReadShapes(string filePath);
    }
}
