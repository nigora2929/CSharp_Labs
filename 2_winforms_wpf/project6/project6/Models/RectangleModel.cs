using System;
using System.Drawing;

namespace Project6.Models
{
    public class RectangleModel
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public int X { get; set; }
        public int Y { get; set; }

        public int Width { get; set; }
        public int Height { get; set; }
 
        public Color FillColor { get; set; } = Color.White;
    }
}

