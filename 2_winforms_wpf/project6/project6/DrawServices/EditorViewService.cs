using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Project6.Models;
using Project6.Services;

namespace Project6.DrawServices
{
    public class EditorViewService
    {
        private readonly CanvasService _canvasService = new CanvasService();
        private readonly DocumentService _documentService = new DocumentService();

        private RectangleModel _selectedRectangle;
        private Point _mouseDownLocation;
        private PointModel _rectangleOnMouseDownLocation;

        public bool CreateMode { get; private set; }
        public string FileName { get; private set; }
        public bool CanDelete => _selectedRectangle != null;

        public void Paint(Graphics graphics)
        {
            var picture = _canvasService.GetPicture();
            var painter = new CanvasPainter(graphics);
            painter.Paint(picture, _selectedRectangle);
        }

        public void MouseDown(Point location)
        {
            if (CreateMode)
            {
                _canvasService.CreateRectangle(location.X, location.Y, 0, 0);
                _selectedRectangle = _canvasService.GetPicture().Rectangles.Last();
                _rectangleOnMouseDownLocation = new PointModel
                {
                    X = _selectedRectangle.X,
                    Y = _selectedRectangle.Y
                };
                _mouseDownLocation = location;
                return;
            }

            _selectedRectangle = _canvasService.GetRectangleByLocation(location.X, location.Y);
            if (_selectedRectangle != null)
            {
                _rectangleOnMouseDownLocation = new PointModel
                {
                    X = _selectedRectangle.X,
                    Y = _selectedRectangle.Y
                };
                _mouseDownLocation = location;
            }
        }

        public void MouseUp()
        {
            if (_selectedRectangle != null &&
                _selectedRectangle.Width == 0 &&
                _selectedRectangle.Height == 0)
            {
                _canvasService.DeleteRectangle(_selectedRectangle);
                _selectedRectangle = null;
            }
            CreateMode = false;
        }

        public void MouseMove(Point location)
        {
            if (_selectedRectangle == null) return;

            var dx = location.X - _mouseDownLocation.X;
            var dy = location.Y - _mouseDownLocation.Y;

            if (CreateMode)
            {
                var x = _rectangleOnMouseDownLocation.X;
                var y = _rectangleOnMouseDownLocation.Y;

                if (dx < 0) { x += dx; dx = -dx; }
                if (dy < 0) { y += dy; dy = -dy; }

                _canvasService.UpdateRectangle(_selectedRectangle, x, y, dx, dy);
                return;
            }

            _canvasService.UpdateRectangle(
                _selectedRectangle,
                _rectangleOnMouseDownLocation.X + dx,
                _rectangleOnMouseDownLocation.Y + dy,
                _selectedRectangle.Width,
                _selectedRectangle.Height);
        }

        public Cursor GetCursor(Point location)
        {
            if (CreateMode) return Cursors.Cross;

            var rectangle = _canvasService.GetRectangleByLocation(location.X, location.Y);
            if (rectangle != null) return Cursors.SizeAll;

            return Cursors.Default;
        }

        public void CreateButtonClicked()
        {
            CreateMode = !CreateMode;
            _selectedRectangle = null;
        }

        public void DeleteButtonClicked()
        {
            if (_selectedRectangle == null) return;
            _canvasService.DeleteRectangle(_selectedRectangle);
            _selectedRectangle = null;
        }

        public Color GetCurrentFillColor()
        {
            if (_selectedRectangle == null) return Color.White;
            return _selectedRectangle.FillColor;
        }

        public void SetFillColor(Color color)
        {
            if (_selectedRectangle == null) return;
            _canvasService.SetFillColor(_selectedRectangle, color.A, color.R, color.G, color.B);
        }

        public void MoveForward()
        {
            if (_selectedRectangle == null) return;
            _canvasService.MoveForward(_selectedRectangle);
        }

        public void CreateNewPicture()
        {
            _canvasService.CreateNewPicture();
            _selectedRectangle = null;
            FileName = null;
        }

        public void Open(string fileName)
        {
            var picture = _documentService.Open(fileName);
            _canvasService.SetPicture(picture);
            _selectedRectangle = null;
            FileName = fileName;
        }

        public void Save()
        {
            Save(FileName);
        }

        public void Save(string fileName)
        {
            var picture = _canvasService.GetPicture();
            _documentService.Save(picture, fileName);
            FileName = fileName;
        }

        public void Export(string fileName, Rectangle clientRectangle, Color backColor)
        {
            var picture = _canvasService.GetPicture();
            _documentService.Export(
                picture,
                fileName,
                clientRectangle.Width,
                clientRectangle.Height,
                backColor.A,
                backColor.R,
                backColor.G,
                backColor.B);
        }
    }
}

