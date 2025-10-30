using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_16
{
    internal class Length : Physical
    {
        public Length(double value) : base(value) { }

        public override double Convert(int option)
        {
            switch (option)
            {
                case 1: Unit = "км"; return Value / 1000; // метры в километры
                case 2: Unit = "м"; return Value * 1000; // километры в метры
                default: throw new ArgumentException("Некорректная операция для Length");
            }
        }
    }
}

