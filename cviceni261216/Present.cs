using System;
using System.Collections.Generic;
using System.Text;

namespace cviceni261216
{
    internal class Present
    {
        private string name;
        private int price;

        public int Price { get => price; set => price = value; }

        public string Name { get => name; set => name = value; }

        public Present(string name, int price)
        {
            Name = name;
            Price = price;
        }
    }
}
