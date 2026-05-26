//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleAppPracticeOOPS.OOPS;
//{
//    internal class BikeProgram
//    {
//        static void Main(string[] args)
//        {
//            Bike bike1 = new Bike();
//            bike1.bikeColor = "Red";
//            Console.WriteLine("Bike 1 color: " + bike1.bikeColor);
//            Console.WriteLine("Bike 1 serial number: " + bike1.Srno);
//            Console.WriteLine("Bike price: " + Bike.bikePrice);
//            Bike bike2 = new Bike("Blue");
//            Console.WriteLine("Bike 2 color: " + bike2.bikeColor);
//            Console.WriteLine("Bike 2 serial number: " + bike2.Srno);
//            Console.WriteLine("Bike price: " + Bike.bikePrice);
//            Bike bike3 = new Bike(bike1);
//            Console.WriteLine("Bike 3 color: " + bike3.bikeColor);
//            Console.WriteLine("Bike 3 serial number: " + bike3.Srno);
//            Console.WriteLine("Bike price: " + Bike.bikePrice);
//            Console.WriteLine("Hiking price by 10%...");
//            Bike.HikePrice(10);
//            Console.WriteLine("New Bike price: " + Bike.bikePrice);
//            Console.WriteLine("Downing price by 5%...");
//            Bike.DownPrice(5);
//            Console.WriteLine("New Bike price: " + Bike.bikePrice);
//        }
//    }

//}