using System;

namespace Dron_Lab6 
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.Unicode;
            Console.OutputEncoding = System.Text.Encoding.Unicode;

            Console.WriteLine("ЛАБОРАТОРНА РОБОТА №20");

            try
            {
                Console.Write("Введіть години: ");
                string? hInput = Console.ReadLine(); 
                int hours = int.Parse(hInput ?? "0"); 

                Console.Write("Введіть хвилини: ");
                string? mInput = Console.ReadLine();
                int minutes = int.Parse(mInput ?? "0");

                if (hours < 0 || minutes < 0)
                    throw new ArgumentException("Час не може бути від'ємним!");

                long totalSeconds = (long)hours * 3600 + (long)minutes * 60;
                Console.WriteLine($"\nРЕЗУЛЬТАТ: {totalSeconds} секунд.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Помилка: Введено не число!");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Логічна помилка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("\nНатисніть Enter для завершення...");
                Console.ReadLine();
            }
        }
    }
}