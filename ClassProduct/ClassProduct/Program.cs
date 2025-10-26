using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassProduct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product(1000, 20);
            product.Name = "Ноутбук";
            product.Show();

            Product product1 = new Product(1000, 10);
            product1.Name = "Ноутбук";
            product1.Show();
        }
    }
}
