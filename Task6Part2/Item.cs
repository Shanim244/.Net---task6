using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task6Part2
{
    // Shani Maroz
    // 211579263
    internal class Item
    { 
        // Properties
        public int ProductCode { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Price { get; set; }
       
        // Constractor 
        public Item(string name, string description, int price)
        {
            Name = name;
            Description = description;
            Price = price;
        }
         // Constractor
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
