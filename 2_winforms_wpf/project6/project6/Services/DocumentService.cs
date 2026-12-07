using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using Project6.Models;

namespace Project6.Services
{
    public class DocumentService
    {
        public PictureModel Open(string fileName)
        {
            var picture = new PictureModel();
            if (!File.Exists(fileName)) return picture;

            var lines = File.ReadAllLines(fileName);
            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (parts.Length < 8) continue;

                var rectangle = new RectangleModel
                {
                    X = int.Parse(parts[0]),
                    Y = int.Parse(parts[1]),
                    Width = int.Parse(parts[2]),
                    Height = int.Parse(parts[3]),
                    FillColor = Color.FromArgb(
                        byte.Parse(parts[4]),
                        byte.Parse(parts[5]),
                        byte.Parse(parts[6]),
                        byte.Parse(parts[7]))
                };
                picture.Rectangles.Add(rectangle);
            }
            return picture;
        }

        public void Save(PictureModel picture, string fileName)
        {
            var sb = new StringBuilder();
            foreach (var r in picture.Rectangles)
            {
                sb.AppendLine($"{r.X};{r.Y};{r.Width};{r.Height};{r.FillColor.A};{r.FillColor.R};{r.FillColor.G};{r.FillColor.B}");
            }
            File.WriteAllText(fileName, sb.ToString());
        }

        public void Export(PictureModel picture, string fileName, int width, int height, byte a, byte r, byte g, byte b)
        {
            using (var bitmap = new Bitmap(width, height))
            {
                using (var graphics = Graphics.FromImage(bitmap))
                {
                    graphics.Clear(Color.FromArgb(a, r, g, b));
                    foreach (var rect in picture.Rectangles)
                    {
                        using (var brush = new SolidBrush(rect.FillColor))
                        {
                            graphics.FillRectangle(brush, rect.X, rect.Y, rect.Width, rect.Height);
                        }
                        using (var pen = new Pen(Color.Black))
                        {
                            graphics.DrawRectangle(pen, rect.X, rect.Y, rect.Width, rect.Height);
                        }
                    }
                }
                bitmap.Save(fileName);
            }
        }
    }
}

