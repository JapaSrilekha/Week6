using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Application Started...\n");

        // Call async logging multiple times
        Task log1 = WriteLogAsync("User logged in");
        Task log2 = WriteLogAsync("File uploaded");
        Task log3 = WriteLogAsync("Data processed");

        Console.WriteLine("Logging in progress...\n");

        // Wait for all logs to complete
        await Task.WhenAll(log1, log2, log3);

        Console.WriteLine("\nAll logs written successfully!");
    }

    // Asynchronous method
    public static async Task WriteLogAsync(string message)
    {
        Console.WriteLine($"Start writing log: {message}");

        // Simulate file writing delay
        await Task.Delay(2000);

        Console.WriteLine($"Finished writing log: {message}");
    }
}