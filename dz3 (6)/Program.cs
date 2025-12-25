using System;
using System.Threading;

class Program
{
    static Semaphore semaphore = new Semaphore(3, 3, "MyUniqueConsoleAppSemaphore_2025");

    static void Main()
    {
        bool canEnter = semaphore.WaitOne(0);

        if (!canEnter)
        {
            Console.WriteLine("Максимальна кількість копій додатку (3) вже запущена.");
            return; 
        }

        try
        {
            Console.WriteLine("Додаток запущено. Натисніть Enter для виходу.");
            Console.ReadLine();
        }
        finally
        {
            semaphore.Release();
        }
    }
}
