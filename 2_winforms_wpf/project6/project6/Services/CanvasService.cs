using System;
using System.Drawing;
using System.Linq;
using Project6.Models;

namespace Project6.Services
{
    public class CanvasService
    {
        private PictureModel _picture = new PictureModel();

        public PictureModel GetPicture()
        {
            return _picture;
        }

        public void SetPicture(PictureModel picture)
        {
            _picture = picture;
        }

        public void CreateNewPicture()
        {
            _picture = new PictureModel();
        }

        public void CreateRectangle(int x, int y, int width, int height)
        {
            var rectangle = new RectangleModel
            {
                X = x,
                Y = y,
                Width = width,
                Height = height,
                FillColor = Color.White
            };
            _picture.Rectangles.Add(rectangle);
        }

        public void DeleteRectangle(RectangleModel rectangle)
        {
            _picture.Rectangles.Remove(rectangle);
        }

        public void UpdateRectangle(RectangleModel rectangle, int x, int y, int width, int height)
        {
            rectangle.X = x;
            rectangle.Y = y;
            rectangle.Width = width;
            rectangle.Height = height;
        }

        public void ResizeRectangle(RectangleModel rectangle, string markerType, int dx, int dy)
        {
            if (markerType == "TopLeft")
            {
                rectangle.X += dx;
                rectangle.Y += dy;
                rectangle.Width -= dx;
                rectangle.Height -= dy;
            }
            else if (markerType == "TopRight")
            {
                rectangle.Y += dy;
                rectangle.Width += dx;
                rectangle.Height -= dy;
            }
            else if (markerType == "BottomLeft")
            {
                rectangle.X += dx;
                rectangle.Width -= dx;
                rectangle.Height += dy;
            }
            else if (markerType == "BottomRight")
            {
                rectangle.Width += dx;
                rectangle.Height += dy;
            }
        }

        public RectangleModel GetRectangleByLocation(int x, int y)
        {
            for (int i = _picture.Rectangles.Count - 1; i >= 0; i--)
            {
                var r = _picture.Rectangles[i];
                if (x >= r.X && x <= r.X + r.Width && y >= r.Y && y <= r.Y + r.Height)
                {
                    return r;
                }
            }
            return null;
        }

        public void SetFillColor(RectangleModel rectangle, byte a, byte r, byte g, byte b)
        {
            rectangle.FillColor = Color.FromArgb(a, r, g, b);
        }

        public void MoveForward(RectangleModel rectangle)
        {
            if (_picture.Rectangles.Remove(rectangle))
            {
                _picture.Rectangles.Add(rectangle);
            }
        }
    }
}

