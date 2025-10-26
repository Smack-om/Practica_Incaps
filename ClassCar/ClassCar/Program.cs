using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassCar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car(150, "BMW");
            car1.Drive();

            Car car2 = new Car(420, "BMW");
            car2.Drive();
        }
    }
}
