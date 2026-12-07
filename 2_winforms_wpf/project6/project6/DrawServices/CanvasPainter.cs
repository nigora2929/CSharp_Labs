using System.Drawing;
using Project6.Models;

namespace Project6.DrawServices
{
    public class CanvasPainter
    {
        private readonly Graphics _graphics;

        public CanvasPainter(Graphics graphics)
        {
            _graphics = graphics;
        }

        public void Paint(PictureModel picture, RectangleModel selectedRectangle)
        {
            foreach (var r in picture.Rectangles)
            {
                using (var brush = new SolidBrush(r.FillColor))
                {
                    _graphics.FillRectangle(brush, r.X, r.Y, r.Width, r.Height);
                }

                using (var pen = new Pen(Color.Black))
                {
                    _graphics.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
                }
            }

            if (selectedRectangle != null)
            {
                using (var pen = new Pen(Color.Red, 2))
                {
                    pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                    _graphics.DrawRectangle(
                        pen,
                        selectedRectangle.X - 2,
                        selectedRectangle.Y - 2,
                        selectedRectangle.Width + 4,
                        selectedRectangle.Height + 4);
                }
            }
        }
    }
}

