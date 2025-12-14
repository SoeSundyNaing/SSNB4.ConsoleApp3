//namespace SSNB4.ConsoleApp3
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Console.WriteLine("Hello, World!");
//        }
//    }
//}

using SSNB4.ConsoleApp3;

AdoDotNetSample sample = new AdoDotNetSample();
sample.Create();
sample.Read();
sample.Create();
sample.Edit();
sample.Delete();

Console.ReadLine();
