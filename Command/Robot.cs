using System;
using System.Collections.Generic;
using System.Text;

namespace Command
{
    public class Robot
    {
        public int X { get; private set; }
        public int Y { get; private set; }

        public void MoveUp()
        {
            Y++;
            Console.WriteLine($"Yukarı -> ({X}, {Y})");
        }

        public void MoveDown()
        {
            Y--;
            Console.WriteLine($"Aşağı -> ({X}, {Y})");
        }

        public void MoveLeft()
        {
            X--;
            Console.WriteLine($"Sola -> ({X}, {Y})");
        }

        public void MoveRight()
        {
            X++;
            Console.WriteLine($"Sağa -> ({X}, {Y})");
        }
    }
}
