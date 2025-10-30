using Laba_16;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Time : Physical
    {
        public Time(double value) : base(value) { }

        public override double Convert(int option)
        {
            switch (option)
            {
                case 9: Unit = "мин."; return Value * 60;    // ч в мин
                case 10: Unit = "ч"; return Value / 60;     // мин в ч
                default: throw new ArgumentException("Некорректная операция для Length");
            }
        }
    }
}