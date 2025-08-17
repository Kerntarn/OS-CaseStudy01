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
    static int offset = 10000000 / threads;

    private static void ThreadWork(int start)
    {
        CalClass CF = new CalClass();
        int i = 0;
        decimal t_result = 0;
        // decimal c = 0;
        while (i < 30)
        {
            int index = start;
            while (index < start + offset)
            {
                // decimal y = CF.Calculate1(ref data, ref index) - c;
                // decimal t = t_result + y;
                // c = (t - t_result) - y; // Handle precision issues
                // t_result = t;
                t_result += CF.Calculate1(ref data, ref index); 
            }
            i++;
        }
        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} finished with partial result: {t_result.ToString("F25")}");   
        // result += t_result;
        results[Thread.CurrentThread.ManagedThreadId] = t_result; // Store the result for each thread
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
        Console.WriteLine($"Calculation finished in {_st.ElapsedMilliseconds} ms. Result: {result.ToString("F25")}");
    }
}