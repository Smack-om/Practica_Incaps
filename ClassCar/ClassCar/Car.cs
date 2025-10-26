using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassCar
{
    internal class Car
    {
        private int speed;

        public int Speed
        {
            get { return speed; }
            set
            {
                if (value >= 0 && value <= 300)
                { speed = value; }
                else
                {
                    Console.WriteLine("Скорость не может превышать 300!");
                    speed = 0;
                }
            }
        }
        public string Model { get; set; } = "Unknown";

        public Car(int speed, string model)
        {
            Speed = speed;
            Model = model;
        }
        public void Drive()
        {
            Console.WriteLine($"{Model} едет со скоростью {Speed} км/ч.");
        }
    }
}
