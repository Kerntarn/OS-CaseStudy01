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
    static decimal result = 0;
    static int threads = 8; // Get the number of available processor cores

    static decimal[] results = new decimal[threads+4];
    static decimal[] running = new decimal[threads+4];
    static decimal[] co_res = new decimal[threads + 4];
    
    static int offset = 10000000 / threads;

    private static void ThreadWork(int start)
    {
        CalClass CF = new CalClass();
        int i = 0;
        decimal t_result = 0;
        int threadId = Thread.CurrentThread.ManagedThreadId;
        int lastThreadId = threadId == 4 ? 11 : threadId - 1;
        // decimal c = 0;
        Console.WriteLine($"Thread {threadId}, Last is {lastThreadId}.");
        while (i < 30)
        {
            t_result = 0;
            int index = start;
            while (index < start + offset)
            {
                // decimal y = CF.Calculate1(ref data, ref index) - c;
                // decimal t = t_result + y;
                // c = (t - t_result) - y; // Handle precision issues
                // t_result = t;
                t_result += CF.Calculate1(ref data, ref index);
            }
            while (running[lastThreadId] == 0 || co_res[threadId] != 0) { }
            Console.WriteLine($"Thread {threadId} finished iteration {i}");
            co_res[threadId] = co_res[lastThreadId] + t_result;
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

        running[11] = 1;
        for (int i = 0; i < threads; i++)
        {
            Th[i].Start();
        }
        for (int i = 0; i < threads; i++)
        {
            Th[i].Join(); // Wait for each thread to finish
        }
        foreach (var res in results)
        {
            result += res; // Aggregate results from all threads
        }

        _st.Stop();
        Console.WriteLine($"Calculation finished in {_st.ElapsedMilliseconds} ms. Co_result: {co_res[11].ToString("F25")}");
    }
}