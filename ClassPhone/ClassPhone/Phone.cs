using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassPhone
{
    internal class Phone
    {
        private int battery;
        public int Battery
        {
            get { return battery; }
            set
            {
                if (value >= 0 && value <= 100)
                { battery = value; }
                else
                {
                    Console.WriteLine("Заряд не может превышать 100!");
                    battery = 0;
                }
            }
        }
        public string Brand { get; init; }

        public Phone(int battery, string brand)
        {
            Battery = battery;
            Brand = brand;
        }
        public void Use()
        {
            if (battery > 0)
            {
                battery -= 10;
            }
            Console.WriteLine($"{Brand}: заряд {battery}%.");
        }
    }
}
