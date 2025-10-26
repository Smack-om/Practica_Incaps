using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassBook
{
    internal class Book
    {
        private string title;

        public string Title
        {
            get { return title; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                { title = value; }
                else
                {
                    Console.WriteLine("Название не может быть пустым!");
                    title = "Без названия";
                }
            }
        }
        public int Pages { get; set; } = 1;
        public bool IsLong => Pages > 300;

        public Book(string title)
        {
            Title = title;
        }
        public void Info()
        {
            Console.WriteLine($"Книга: {title}, страниц: {Pages}, длинная: {(IsLong ? "да" : "нет")}.");
        }
    }
}
