using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_16
{
    internal class Weight : Physical
    {
        public Weight(double value) : base(value) { }

        public override double Convert(int option)
        {
            switch (option)
            {
                case 3: Unit = "г"; return Value * 1000;      // кг в г
                case 4: Unit = "кг"; return Value / 1000;    // г в кг
                default: throw new ArgumentException("Некорректная операция для Length");
            }
        }
    }
}

