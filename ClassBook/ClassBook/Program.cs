using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassBook
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("Война и мир");
            book.Pages = 1200;
            book.Info();

            Book book1 = new Book("");
            book1.Info();
        }
    }
}
