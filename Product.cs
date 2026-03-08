using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParallelLoadData
{
    internal class Product
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal Price {  get; private set; }
        public string Category { get; private set; }

        public Product(int id, string name, decimal price, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Category = category;
        }

        
    }
}
