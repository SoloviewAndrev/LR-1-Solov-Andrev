using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LR__1_Solov_Andrev
{
    internal class Program
    {
        private static void Main(string[] args);
    }


namespace ComputerClassLab
    {
        // Класс Computer (вычислительная машина)
        public class Computer
        {
            // Открытые поля (как указано в задании)
            public int InventoryNumber;    // Инвентарный номер
            public double ProcessorFrequency; // Частота процессора в ГГц
            public int HardDiskCapacity;   // Объем жесткого диска в ГБ

            // Метод для отображения данных о компьютере
            public void ShowComputerData()
            {
                Console.WriteLine("=== Данные о компьютере ===");
                Console.WriteLine($"Инвентарный номер: {InventoryNumber}");
                Console.WriteLine($"Частота процессора: {ProcessorFrequency} ГГц");
                Console.WriteLine($"Объем жесткого диска: {HardDiskCapacity} ГБ");
                Console.WriteLine("===========================");
            }

            // Метод расчета стоимости внешней памяти
            public double CalculateMemoryCost(double pricePerGB)
            {
                return HardDiskCapacity * pricePerGB;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                // 1. Создание объекта Computer
                Console.WriteLine("1. Создание объекта Computer...");
                Computer myComputer = new Computer();

                // 2. Задание свойств объекта
                Console.WriteLine("2. Задание значений свойств объекта...");
                myComputer.InventoryNumber = 123345;
                myComputer.ProcessorFrequency = 1.5;
                myComputer.HardDiskCapacity = 400;

                // 3. Вывод на экран значений свойств объекта
                Console.WriteLine("3. Вывод данных о компьютере:");
                myComputer.ShowComputerData();

                // 4. Расчет и вывод стоимости внешней памяти
                Console.WriteLine("4. Расчет стоимости внешней памяти:");
                double pricePerGB = 100; // стоимость одного гигабайта
                double totalCost = myComputer.CalculateMemoryCost(pricePerGB);
                Console.WriteLine($"Стоимость одного гигабайта: {pricePerGB} руб.");
                Console.WriteLine($"Общая стоимость внешней памяти: {totalCost} руб.");

                // Завершение программы
                Console.WriteLine("\nНажмите любую клавишу для выхода...");
                Console.ReadKey();
            }
        }
    }

}
    

