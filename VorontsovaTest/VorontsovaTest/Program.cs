using System;
using System.Collections.Generic;
using LibraryLib;

namespace VorontsovaTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Тестирование библиотеки LibraryLib ===\n");

            // Создаём объект класса LibraryFunctions
            LibraryFunctions lib = new LibraryFunctions();

            //  Тест 1: GetLibraryName() 
            Console.WriteLine(" Тест 1: GetLibraryName() ");
            string name = lib.GetLibraryName();
            Console.WriteLine($"Название библиотеки: {name}");
            Console.WriteLine();

            //Тест 2: GetChiefLibrarian()
            Console.WriteLine(" Тест 2: GetChiefLibrarian() ");
            string chief = lib.GetChiefLibrarian();
            Console.WriteLine($"Главный библиотекарь: {chief}");
            Console.WriteLine();

            //  Тест 3: GetStaff() 
            Console.WriteLine("Тест 3: GetStaff() ");
            List<string> staff = lib.GetStaff();
            Console.WriteLine("Список сотрудников:");
            foreach (string person in staff)
            {
                Console.WriteLine("  - " + person);
            }
            Console.WriteLine();

            // Тест 4: AddStaff() 
            Console.WriteLine(" Тест 4: AddStaff() ");
            lib.AddStaff("Смирнов А.А.");
            Console.WriteLine("Добавлен новый сотрудник: Смирнов А.А.");
            staff = lib.GetStaff();
            Console.WriteLine("Обновлённый список сотрудников:");
            foreach (string person in staff)
            {
                Console.WriteLine("  - " + person);
            }
            Console.WriteLine();

            // Тест 5: SetChiefLibrarian() с существующим сотрудником 
            Console.WriteLine(" Тест 5: SetChiefLibrarian() - успешная замена ");
            bool result1 = lib.SetChiefLibrarian("Петров П.С.");
            Console.WriteLine($"Замена главного библиотекаря на 'Петров П.С.': {result1}");
            Console.WriteLine($"Новый главный библиотекарь: {lib.GetChiefLibrarian()}");
            Console.WriteLine();

            // Тест 6: SetChiefLibrarian() с несуществующим сотрудником 
            Console.WriteLine(" Тест 6: SetChiefLibrarian() - неудачная замена ");
            bool result2 = lib.SetChiefLibrarian("Несуществующий И.О.");
            Console.WriteLine($"Замена на 'Несуществующий И.О.': {result2} (false, т.к. нет в списке)");
            Console.WriteLine($"Главный библиотекарь остался: {lib.GetChiefLibrarian()}");
            Console.WriteLine();

            //  Тест 7: GenerateBookCode()
            Console.WriteLine(" Тест 7: GenerateBookCode() ");
            string code1 = lib.GenerateBookCode("FIC", 1);
            string code2 = lib.GenerateBookCode("SCI", 2);
            string code3 = lib.GenerateBookCode("HIS", 3);
            Console.WriteLine($"Код книги (FIC): {code1}");
            Console.WriteLine($"Код книги (SCI): {code2}");
            Console.WriteLine($"Код книги (HIS): {code3}");

            Console.WriteLine("\nВсе тесты завершены ");
            Console.ReadKey();
        }
    }
}