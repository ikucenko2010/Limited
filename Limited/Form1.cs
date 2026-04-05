using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ThreadLimiting
{
    class Program
    {
        static string sharedResult = string.Empty;
        static readonly object lockObj = new object();

        static void Main()
        {
            Console.Write("Enter num: ");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Invalid input");
                return;
            }

            Console.WriteLine("\n=== ВАРИАНТ А: SemaphoreSlim (макс. 3 потоки) ===");
            RunWithSemaphore(count);

            sharedResult = string.Empty;
            Console.WriteLine("\n=== ВАРИАНТ Б: ThreadPool ===");
            RunWithThreadPool(count);

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        static void ProcessLetter(int index)
        {
            Thread.Sleep(new Random().Next(50, 200));
            char letter = (char)('a' + index);

            lock (lockObj)
            {
                sharedResult += letter;
                Console.WriteLine($"Processing letter {index} ({letter}): {sharedResult}");
            }
        }

        static void RunWithSemaphore(int count)
        {
            sharedResult = string.Empty;
            SemaphoreSlim semaphore = new SemaphoreSlim(3);
            List<Thread> threads = new List<Thread>();

            for (int i = 0; i < count; i++)
            {
                int index = i;
                semaphore.Wait();

                Thread t = new Thread(() =>
                {
                    try
                    {
                        ProcessLetter(index);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });
                threads.Add(t);
                t.Start();
            }

            foreach (var t in threads)
                t.Join();

            Console.WriteLine($"Result: {sharedResult}");
        }

        static void RunWithThreadPool(int count)
        {
            sharedResult = string.Empty;
            ManualResetEvent[] events = new ManualResetEvent[count];
            ParallelOptions options = new ParallelOptions { MaxDegreeOfParallelism = 3 };

            Parallel.For(0, count, options, (i) =>
            {
                ProcessLetter(i);
            });

            Console.WriteLine($"Result: {sharedResult}");
        }
    }
}