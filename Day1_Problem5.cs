using System;
using System.Diagnostics;
using System.IO;

class Program
{
    static void Main(string[] args)
    {
        // Configure Trace Listener (log file)
        Trace.Listeners.Clear();
        Trace.Listeners.Add(new TextWriterTraceListener("OrderTraceLog.txt"));
        Trace.AutoFlush = true;

        Console.WriteLine("Order Processing Started...\n");

        try
        {
            ProcessOrder();
            Console.WriteLine("Order Processed Successfully!");
        }
        catch (Exception ex)
        {
            Trace.WriteLine("ERROR: " + ex.Message);
            Console.WriteLine("Order Processing Failed!");
        }

        Console.WriteLine("\nCheck 'OrderTraceLog.txt' for detailed trace logs.");
    }

    static void ProcessOrder()
    {
        ValidateOrder();
        ProcessPayment();
        UpdateInventory();
        GenerateInvoice();
    }

    static void ValidateOrder()
    {
        Trace.TraceInformation("Step 1: Validating Order...");
        Console.WriteLine("Validating Order...");
    }

    static void ProcessPayment()
    {
        Trace.TraceInformation("Step 2: Processing Payment...");
        Console.WriteLine("Processing Payment...");

        // Simulate error (for debugging)
        bool paymentSuccess = true;

        if (!paymentSuccess)
        {
            Trace.WriteLine("Payment Failed!");
            throw new Exception("Payment processing error");
        }
    }

    static void UpdateInventory()
    {
        Trace.TraceInformation("Step 3: Updating Inventory...");
        Console.WriteLine("Updating Inventory...");
    }

    static void GenerateInvoice()
    {
        Trace.TraceInformation("Step 4: Generating Invoice...");
        Console.WriteLine("Generating Invoice...");
    }
}