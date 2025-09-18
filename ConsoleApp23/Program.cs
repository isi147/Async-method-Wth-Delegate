

////.net frameworkden ferqli olaraq .net core methodu asinxron etmek ucun async ve await keywordlerinden istifade olunur

//using System;
//using System.Threading;
//using System.Threading.Tasks;

//namespace AsyncThreadPoolExample
//{
//    class Program
//    {
//        static async Task Main(string[] args)
//        {
//            Console.WriteLine("Main started");
//            Console.WriteLine($"Main Thread ID: {Thread.CurrentThread.ManagedThreadId}");
//            Console.WriteLine($"Main is ThreadPool thread: {Thread.CurrentThread.IsThreadPoolThread}");
//            Console.WriteLine();

//            await DoWorkAsync();

//            Console.WriteLine("Main finished");
//        }

//        static async Task DoWorkAsync()
//        {
//            Console.WriteLine("DoWorkAsync started");
//            Console.WriteLine($"Before await - Thread ID: {Thread.CurrentThread.ManagedThreadId}");
//            Console.WriteLine($"Before await - Is ThreadPool thread: {Thread.CurrentThread.IsThreadPoolThread}");
//            Console.WriteLine();

//            // Gerçek async çalışma – ThreadPool'dan alınır
//            await Task.Run(() =>
//            {
//                Console.WriteLine("Inside Task.Run");
//                Console.WriteLine($"Inside Task.Run - Thread ID: {Thread.CurrentThread.ManagedThreadId}");
//                Console.WriteLine($"Inside Task.Run - Is ThreadPool thread: {Thread.CurrentThread.IsThreadPoolThread}");
//                Thread.Sleep(2000); // İş simülasyonu
//            });

//            Console.WriteLine();
//            Console.WriteLine("After await");
//            Console.WriteLine($"After await - Thread ID: {Thread.CurrentThread.ManagedThreadId}");
//            Console.WriteLine($"After await - Is ThreadPool thread: {Thread.CurrentThread.IsThreadPoolThread}");
//        }
//    }
//}



//Cancelation Token
//Bezen uzun sureli isleyen asinxron methodlari cancel etmek isteyirik. Bunun ucun CancelationToken istifade olunur

//Example:

