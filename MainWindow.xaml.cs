using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using VectorGraphicViewer.Models;
using VectorGraphicViewer.Readers;
using VectorGraphicViewer.ViewModel;

namespace VectorGraphicViewer
{
    public partial class MainWindow : Window
    {
        private List<IShape> shapes = new List<IShape>();
        private IDataReader dataReader = new JsonDataReader();
        private MainViewModel viewModel;
        private double zoomLevel = 1.0;
        private const double ZoomStep = 0.1;
        private double baseCanvasWidth = 0;
        private double baseCanvasHeight = 0;

        public MainWindow()
        {
            InitializeComponent();
            viewModel = new MainViewModel();
            DataContext = viewModel;
            ScrollViewer.SizeChanged += ScrollViewer_SizeChanged;
        }

        private void ScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (shapes.Any())
            {
                RenderShapes();
            }
        }

        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
                Title = "Open Vector Graphics File"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    shapes = dataReader.ReadShapes(openFileDialog.FileName).ToList();
                    zoomLevel = 1.0;
                    RenderShapes();
                    viewModel.StatusText = $"Loaded {shapes.Count} shapes from {System.IO.Path.GetFileName(openFileDialog.FileName)}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading file: {ex.Message}", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    viewModel.StatusText = "Error loading file";
                }
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void ZoomIn_Click(object sender, RoutedEventArgs e)
        {
            zoomLevel += ZoomStep;
            RenderShapes();
            viewModel.StatusText = $"Zoom: {zoomLevel:P0}";
        }

        private void ZoomOut_Click(object sender, RoutedEventArgs e)
        {
            zoomLevel = Math.Max(0.1, zoomLevel - ZoomStep);
            RenderShapes();
            viewModel.StatusText = $"Zoom: {zoomLevel:P0}";
        }

        private void ResetZoom_Click(object sender, RoutedEventArgs e)
        {
            zoomLevel = 1.0;
            RenderShapes();
            viewModel.StatusText = "Zoom reset to 100%";
        }

        private void Canvas_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            // Calculate zoom delta based on scroll direction
            double delta = e.Delta > 0 ? ZoomStep : -ZoomStep;
            
            // Apply zoom with minimum limit
            double newZoomLevel = Math.Max(0.1, zoomLevel + delta);
            
            // Limit maximum zoom to prevent excessive zooming
            newZoomLevel = Math.Min(10.0, newZoomLevel);
            
            if (newZoomLevel != zoomLevel)
            {
                zoomLevel = newZoomLevel;
                RenderShapes();
                viewModel.StatusText = $"Zoom: {zoomLevel:P0}";
            }
            
            e.Handled = true;
        }

        private void RenderShapes()
        {
            if (!shapes.Any() || ScrollViewer.ActualWidth == 0 || ScrollViewer.ActualHeight == 0)
                return;

            // Get viewport size
            double viewportWidth = ScrollViewer.ViewportWidth;
            double viewportHeight = ScrollViewer.ViewportHeight;
            
            if (viewportWidth == 0 || viewportHeight == 0)
            {
                viewportWidth = ScrollViewer.ActualWidth;
                viewportHeight = ScrollViewer.ActualHeight;
            }

            var visual = new DrawingVisual();
            using (var drawingContext = visual.RenderOpen())
            {
                // Calculate bounds of all shapes
                var bounds = GetCombinedBounds();
                
                if (bounds.Width == 0 || bounds.Height == 0)
                {
                    bounds = new Rect(bounds.X, bounds.Y, 1, 1);
                }

                // Calculate scale to fit the viewport at 100% zoom
                double scaleX = viewportWidth / bounds.Width;
                double scaleY = viewportHeight / bounds.Height;
                double autoScale = Math.Min(scaleX, scaleY) * 0.9; // 90% to add padding
                
                double finalScale = autoScale * zoomLevel;

                // Calculate canvas size based on zoom
                baseCanvasWidth = bounds.Width * autoScale;
                baseCanvasHeight = bounds.Height * autoScale;
                
                double canvasWidth = baseCanvasWidth * zoomLevel;
                double canvasHeight = baseCanvasHeight * zoomLevel;
                
                // Set canvas size - scrollbars will appear when this exceeds viewport
                DrawingCanvas.Width = Math.Max(canvasWidth, viewportWidth);
                DrawingCanvas.Height = Math.Max(canvasHeight, viewportHeight);

                // Calculate offset to center the content
                double offsetX = (DrawingCanvas.Width - bounds.Width * finalScale) / 2 - bounds.Left * finalScale;
                double offsetY = (DrawingCanvas.Height + bounds.Height * finalScale) / 2 + bounds.Top * finalScale;

                // Apply coordinate transformation for each shape
                foreach (var shape in shapes)
                {
                    // Create a transformed drawing context
                    drawingContext.PushTransform(new ScaleTransform(1, -1, 0, offsetY));
                    
                    shape.Draw(drawingContext, finalScale, new Point(offsetX, 0));
                    
                    drawingContext.Pop();
                }
            }

            // Clear previous drawings and add new one
            DrawingCanvas.Children.Clear();
            var image = new System.Windows.Controls.Image
            {
                Source = new DrawingImage(visual.Drawing)
            };
            DrawingCanvas.Children.Add(image);
        }

        private Rect GetCombinedBounds()
        {
            if (!shapes.Any())
                return new Rect(0, 0, 100, 100);

            var firstBounds = shapes[0].GetBounds();
            double minX = firstBounds.Left;
            double minY = firstBounds.Top;
            double maxX = firstBounds.Right;
            double maxY = firstBounds.Bottom;

            foreach (var shape in shapes.Skip(1))
            {
                var bounds = shape.GetBounds();
                minX = Math.Min(minX, bounds.Left);
                minY = Math.Min(minY, bounds.Top);
                maxX = Math.Max(maxX, bounds.Right);
                maxY = Math.Max(maxY, bounds.Bottom);
            }

            return new Rect(minX, minY, maxX - minX, maxY - minY);
        }
    }
}
