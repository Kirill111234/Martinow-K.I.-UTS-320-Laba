using Lab2;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Laba_16
{
    internal class Converter
    {
        private double _value;
        public static Physical GetConverter(int choice, double value)
        {
            switch (choice)
            {
                case 1: return new Length(value);
                case 2: return new Length(value);
                case 3: return new Weight(value);
                case 4: return new Weight(value);
                case 5: return new Temp(value);
                case 6: return new Temp(value);
                case 7: return new Volume(value);
                case 8: return new Volume(value);
                case 9: return new Time(value);
                case 10: return new Time(value);
                default: throw new ArgumentException("Такой величины нет");
            }
        }
    }
}

