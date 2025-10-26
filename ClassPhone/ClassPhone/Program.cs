using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

namespace ClassPhone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Phone phone = new Phone(80, "Vivo");
            phone.Use();
            phone.Use();
            phone.Use();
            Phone phone2 = new Phone(150, "Vivo");
            phone2.Use();
        }
    }
}
