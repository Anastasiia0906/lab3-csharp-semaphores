using System;
using System.Collections.Generic;
using System.Threading;

class Program
{
    static Queue<int> storage = new Queue<int>();

    static SemaphoreSlim emptySlots;
    static SemaphoreSlim fullSlots;
    static SemaphoreSlim mutex = new SemaphoreSlim(1, 1);

    static int productCounter = 0;

    static void Producer(object? obj)
    {
        int amount = (int)obj!;

        for (int i = 0; i < amount; i++)
        {
            emptySlots.Wait();

            mutex.Wait();

            productCounter++;
            storage.Enqueue(productCounter);

            Console.WriteLine(
                $"Виробник {Thread.CurrentThread.ManagedThreadId} -> " +
                $"додав {productCounter}");

            mutex.Release();

            fullSlots.Release();

            Thread.Sleep(50);
        }
    }

    static void Consumer(object? obj)
    {
        int amount = (int)obj!;

        for (int i = 0; i < amount; i++)
        {
            fullSlots.Wait();

            mutex.Wait();

            int item = storage.Dequeue();

            Console.WriteLine(
                $"Споживач {Thread.CurrentThread.ManagedThreadId} <- " +
                $"отримав {item}");

            mutex.Release();

            emptySlots.Release();

            Thread.Sleep(100);
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.Write("Кількість виробників: ");
        int producers = int.Parse(Console.ReadLine()!);

        Console.Write("Кількість споживачів: ");
        int consumers = int.Parse(Console.ReadLine()!);

        Console.Write("Місткість сховища: ");
        int capacity = int.Parse(Console.ReadLine()!);

        Console.Write("Загальна кількість продукції: ");
        int totalProducts = int.Parse(Console.ReadLine()!);

        emptySlots = new SemaphoreSlim(capacity, capacity);
        fullSlots = new SemaphoreSlim(0, capacity);

        Thread[] producerThreads = new Thread[producers];
        Thread[] consumerThreads = new Thread[consumers];

        int perProducer = totalProducts / producers;
        int perConsumer = totalProducts / consumers;

        for (int i = 0; i < producers; i++)
        {
            producerThreads[i] = new Thread(Producer);
            producerThreads[i].Start(perProducer);
        }

        for (int i = 0; i < consumers; i++)
        {
            consumerThreads[i] = new Thread(Consumer);
            consumerThreads[i].Start(perConsumer);
        }

        foreach (var t in producerThreads)
            t.Join();

        foreach (var t in consumerThreads)
            t.Join();

        Console.WriteLine();
        Console.WriteLine("Усі виробники та споживачі завершили роботу.");
    }
}