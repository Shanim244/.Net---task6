using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6Part1
{
    // Shani Maroz
    // 211579263
    internal class Item
    {
        public int ProductCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }


        public Item(string name, string description, int price)
        {
            Name = name;
            Description = description;
            Price = price;
        }

        public Item(int productCode, string name, string description, int price)
        {
            ProductCode = productCode;
            Name = name;
            Description = description;
            Price = price;
        }

        public override string ToString()
        {
            return $"{ProductCode} | {Name} {Description} | {Price}";   
        }
    }
}
