using System;
using System.Threading.Tasks; // Required for Task and async programming

namespace AsyncOrderProcessing
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("===== Online Order Processing =====");

            // Step 1: Ask the user for an order name
            Console.Write("Enter the name of your order: ");
            string orderName = Console.ReadLine();

            // Step 2: Display that the order is being processed
            Console.WriteLine("\nProcessing order...");

            // Step 3: Wait asynchronously for 3 seconds to simulate processing
            await ProcessOrderAsync(orderName);

            // Step 4: Display that the order is ready
            Console.WriteLine($"Order for {orderName} is ready!");
        }

        // Async method to simulate order processing
        static async Task ProcessOrderAsync(string order)
        {
            // Task.Delay simulates an asynchronous wait (non-blocking)
            await Task.Delay(3000); // 3 seconds delay
        }
    }
}
