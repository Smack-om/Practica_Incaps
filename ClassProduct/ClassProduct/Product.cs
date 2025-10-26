using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassProduct
{
    internal class Product
    {
        private int price;
        private int discount;

        public int Price
        {
            get { return price; }
            set
            {
                if (value >= 0)
                { price = value; }
                else
                {
                    Console.WriteLine("Цена не может быть отрицательной!");
                    price = 0;
                }
            }
        }
        public int Discount
        {
            get { return discount; }
            set
            {
                if (discount >= 0 && discount <= 100)
                { discount = value; }
                else
                {
                    Console.WriteLine("Скидка должна быть от 0!");
                    discount = 0;
                }
            }
        }

        public string Name { get; set; } = "Без названия";

        public double FinalPrice => Price * (1 - Discount / 100.0);

        public Product(int price, int discount)
        {
            Price = price;
            Discount = discount;
        }
        public void Show()
        {
            Console.WriteLine($"{Name}: {FinalPrice} (скидка {Discount}%).");
        }
    }
}
