using Laba_16;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    internal class Volume : Physical
    {
        public Volume(double value) : base(value) { }

        public override double Convert(int option)
        {
            switch (option)
            {
                case 7: Unit = "мл"; return Value * 1000;     // л в мл
                case 8: Unit = "л"; return Value / 1000;     // мл в л
                default: throw new ArgumentException("Некорректная операция для Length");
            }
        }
    }
}
