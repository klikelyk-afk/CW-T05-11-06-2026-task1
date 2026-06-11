using System;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Створення кредитної картки...");
                Card myCard = new Card("1234567812345678", "Yelisey", 921, "12/29");

                myCard.ShowInfo();
            }

            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"\nПомилка дiапазону: {ex.Message}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка аргументу: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Загальна помилка: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Програма завершила перевiрку створення картки.");
            }

            Console.ReadKey();
        }
    }
}