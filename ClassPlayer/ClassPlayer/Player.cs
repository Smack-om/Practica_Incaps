using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassPlayer
{
    internal class Player
    {
        private int level;
        private int health;
        public int Level
        {
            get { return level; }
            set
            {
                if (value >= 1 && value <= 100)
                { level = value; }
                else
                {
                    Console.WriteLine("Уровень должен быть от 1 до 100!");
                    level = 1;
                }
            }
        }
        public int Health
        {
            get { return health; }
            set
            {
                if (value >= 0 && value <= 100)
                { health = value; }
                else
                {
                    Console.WriteLine("Здоровье должно быть от 1 до 100!");
                    health = 100;
                }
            }
        }
        public string Name { get; init; }

        public bool IsAlive => Health > 0;

        public Player(string name, int level, int health)
        {
            Name = name;
            Level = level;
            Health = health;
        }
        public void TakeDamage(int damage)
        {
            if (health > 0)
            {
                Health -= damage;
            }
            Console.WriteLine($"Игрок: {Name}, уровень: {Level}, здоровье: {Health}, жив: {(IsAlive ? "да" : "нет")}");
        }
    }
}
