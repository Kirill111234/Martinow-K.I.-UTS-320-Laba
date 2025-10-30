using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba_16
{
    abstract class Physical
    {
        public double Value { get; set; }
        public string Unit { get; protected set; }

        public Physical(double value)
        {
            Value = value;
        }

        public abstract double Convert(int option);
    }
}

