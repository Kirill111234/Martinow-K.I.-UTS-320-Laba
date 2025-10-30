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

            double result = 0;
            string unit = "";

            switch (choise)
            {
                case 1: result = value / 1000; unit = "км"; break;                    //метры в километры
                case 2: result = value * 1000; unit = "м"; break;                    //киллометры в метры 
                case 3: result = value * 1000; unit = "гр."; break;                    //Килограммы в граммы
                case 4: result = value / 1000; unit = "кг"; break;                    //Граммы в киллограмы 
                case 5: result = value * 9 / 5 + 32; unit = "F"; break;              //Цельсия в Фаренгейт
                case 6: result = (value - 32) * 5 / 9; unit = "C"; break;            //Фаренгейт в цельсия
                case 7: result = value * 1000; unit = "мл"; break;                    //Литры в миллилитры
                case 8: result = value / 1000; unit = "л"; break;                    //Миллилитры в литры
                case 9: result = value * 60; unit = "мин."; break;                      //Часы в минуты
                case 10: result = value / 60; unit = "ч"; break;                     //Минуты в часы
                default: Console.WriteLine("Такой велечины нету"); return;
            }
            Console.WriteLine("Результат:" + result + unit);



        }

    }
}