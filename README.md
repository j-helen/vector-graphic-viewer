# Vector Graphic Viewer

A WPF desktop application for viewing vector graphics defined in JSON files.

## Features

- **Load and Display**: Opens JSON files containing vector graphic definitions (lines, circles, triangles)
- **Auto-Scaling**: Automatically scales graphics to fit the window while maintaining aspect ratio
- **Zoom Controls**: Zoom in/out functionality to view graphics at different scales
- **Cartesian Coordinates**: Properly handles Y-axis pointing upward as in mathematical notation
- **Filled/Unfilled Shapes**: Supports both filled and outline-only rendering
- **ARGB Color Support**: Full alpha channel support for transparent shapes

## How to Run

1. Open the project in Visual Studio 2022 or later
2. Restore NuGet packages (Newtonsoft.Json)
3. Build and run the application
4. Use **File > Open** to load a JSON file (sample files included)

## Sample Files

- `sample-shapes.json` - Example from the specification
- `sample-complex.json` - More complex demonstration with multiple shapes

## Architecture & Extensibility

The application is designed with extensibility in mind:

### Adding New Shape Types - 30 minutes

1. Create a new class implementing `IShape` interface
2. Add rendering logic in the `Draw` method
3. Update `JsonDataReader.ReadShapes()` to parse the new shape type

Example:
```csharp
public class Rectangle : IShape
{
    public Point TopLeft { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public bool Filled { get; set; }
    public Color ShapeColor { get; set; }
    
    public void Draw(DrawingContext dc, double scale, Point offset) { /* ... */ }
    public Rect GetBounds() { /* ... */ }
}
```

### Adding New File Formats - 120 minutes

1. Create a new class implementing `IDataReader` interface
2. Implement the `ReadShapes` method to parse your format
3. Update `MainWindow` to use the new reader

Example:
```csharp
public class XmlDataReader : IDataReader
{
    public IEnumerable<IShape> ReadShapes(string filePath)
    {
        // Parse XML and return shapes
    }
}
```

### Adding Selection Functionality - 360 minutes

The architecture supports adding selection features:

1. Add a `Selected` property to shapes
2. Implement mouse click handling in `MainWindow`
3. Add hit-testing logic to determine which shape was clicked
4. Re-render with selection highlighting

## JSON Format

```json
[
  {
    "type": "line",
    "a": "x1; y1",
    "b": "x2; y2",
    "color": "alpha; red; green; blue"
  },
  {
    "type": "circle",
    "center": "x; y",
    "radius": 15.0,
    "filled": false,
    "color": "alpha; red; green; blue"
  },
  {
    "type": "triangle",
    "a": "x1; y1",
    "b": "x2; y2",
    "c": "x3; y3",
    "filled": true,
    "color": "alpha; red; green; blue"
  }
]
```

## Technical Details

- **Framework**: .NET 8.0 with WPF
- **Coordinate System**: Cartesian (Y-axis points up)
- **Units**: Virtual units (1 unit = 1 pixel at 100% zoom)
- **Colors**: ARGB format (Alpha, Red, Green, Blue)
- **Border Width**: 1 unit for all shapes

## Requirements

- .NET 8.0 SDK or later
- Windows operating system
- Visual Studio 2022 (recommended) or VS Code with C# extension
