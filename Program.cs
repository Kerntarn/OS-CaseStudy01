// Case Study 01 - Multithreading 
// Updated: 2025-06-25
using System;
using System.IO;
using CalculatingFunctions;
using System.Threading;
using System;
using System.Text.Json;
using System.Diagnostics;

class Program
{
    static decimal[] data = new decimal[11000001];
    static int threads = 8; // Get the number of available processor cores
    static int thread_last = 3 + threads; // Start at 3 to avoid conflicts with main thread
    static decimal[] running = new decimal[threads + 4];
    static decimal[] co_res = new decimal[threads + 4];
    
    static int offset = 10000000 / threads;

    private static void ThreadWork(int start)
    {
        CalClass CF = new CalClass();
        int i = 0;
        decimal[] t_result = new decimal[offset];
        int threadId = Thread.CurrentThread.ManagedThreadId;
        int lastThreadId = threadId == 4 ? thread_last : threadId - 1;      /////
        Console.WriteLine($"Thread {threadId}, Last is {lastThreadId}.");
        while (i < 30)
        {
            int index = start;
            while (index < start + offset)
            {
                t_result[index - start] = CF.Calculate1(ref data, ref index);
            }
            while (running[lastThreadId] == 0 || co_res[threadId] != 0) {}
            Console.WriteLine($"Thread {threadId} finished iteration {i}");
            co_res[threadId] = co_res[lastThreadId];
            for (int j = 0; j < offset; j++)
            {
                co_res[threadId] += t_result[j]; // Aggregate results for this thread
                t_result[j] = 0; // Reset for next iteration
            }
            co_res[lastThreadId] = 0;
            running[lastThreadId] = 0;
            running[threadId] = 1;
            i++;
        }

    }

    private static void LoadData()
    {
        Console.WriteLine("Loading data...");
        FileStream fs = new FileStream("data.bin", FileMode.Open);
        BinaryReader br = new BinaryReader(fs);
        for (int i = 0; i < data.Length; i++)
        {
            Single f = br.ReadSingle();
            data[i] = (decimal)(f * 36);
        }
        Console.WriteLine("Data loaded successfully.\n\n");
    }

    private static void Main(string[] args)
    {
        LoadData();
        Console.WriteLine("Calculation start ...");
        Thread[] Th = new Thread[threads];
        for (int i = 0; i < threads; i++)
        {
            int st = i * offset;
            Th[i] = new Thread(() => ThreadWork(st));
        }

        Stopwatch _st = new Stopwatch();
        _st.Start();

        running[thread_last] = 1;
        for (int i = 0; i < threads; i++)
        {
            Th[i].Start();
        }
        for (int i = 0; i < threads; i++)
        {
            Th[i].Join(); // Wait for each thread to finish
        }

        _st.Stop();
        Console.WriteLine($"Calculation finished in {_st.ElapsedMilliseconds} ms. Co_result: {co_res[thread_last].ToString("F25")}");
    }
}