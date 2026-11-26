using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTNC_TruongTanDat_2451052053
{
    public class Stock
    {
        public string Name { get; set; }
        public double Price { get; set; }
        public Color Color { get; set; }

        public Stock(string name, double price, Color color)
        {
            Name = name;
            Price = price;
            Color = color;
        }
    }
}
