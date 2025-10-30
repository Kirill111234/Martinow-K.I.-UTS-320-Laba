using Laba_16;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Temp : Physical
    {
        public Temp(double value) : base(value) { }

        public override double Convert(int option)
        {
            switch (option)
            {
                case 5: Unit = "F"; return Value * 9 / 5 + 32;  // Цельсий в Фаренгейт
                case 6: Unit = "C"; return (Value - 32) * 5 / 9;  // Фаренгейт в Цельсий
                default: throw new ArgumentException("Некорректная операция для Length");
            }
        }
    }
}