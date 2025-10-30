using Laba_16;
using System;

namespace Lab_116
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Тип конвертации:");
            Console.WriteLine("1-Метры в километры");
            Console.WriteLine("2-Километры в метры");
            Console.WriteLine("3-Килограммы в граммы");
            Console.WriteLine("4-Граммы в килограммы");
            Console.WriteLine("5-Цельсий в Фаренгейт");
            Console.WriteLine("6-Фаренгейт в Цельсий");
            Console.WriteLine("7-Литры в миллилитры");
            Console.WriteLine("8-Миллилитры в литры");
            Console.WriteLine("9-Часы в минуты");
            Console.WriteLine("10-Минуты в часы");
            Console.WriteLine("Какую величину вам надо конвертировать?");
            int choise = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите значение:");
            double value = double.Parse(Console.ReadLine());

            try
            {
                Physical converter = Converter.GetConverter(choise, value);
                double result = converter.Convert(choise);

                Console.WriteLine("Результат:" + result + converter.Unit);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Ошибка: " + ex);
            }
        }

    }
}

