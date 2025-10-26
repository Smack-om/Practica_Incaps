using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}

namespace ClassPlayer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player("Alex", 42, 100);
            player.TakeDamage(30);
            player.TakeDamage(30);
            player.TakeDamage(40);
        }
    }
}