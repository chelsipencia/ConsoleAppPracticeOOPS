//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ConsoleAppPracticeOOPS.OOPS;
//{
//    internal class Bike
//    {
//        private string color;
//        private int srno;
//        private static int srccounter = 0;
//        public static decimal price = 10000;

//        public Bike()//Default Constructor
//        {
//            srccounter++;
//            srno = srccounter;
//        }

//        public Bike(string color) //parametrize constructor
//        {
//            this.color = color;
//            srccounter++;
//            srno = srccounter;
//        }

//        public Bike(Bike bike)//Copy Constructor
//        {
//            this.color = bike.color;
//            srccounter++;
//            srno = srccounter;
//        }
//        public string bikeColor
//        {
//            get { return color; }
//            set { color = value; }
//        }

//        public static decimal HikePrice(decimal percentage)
//        {
//            price += price * percentage / 100;
//            return price;

//        }
//        public static decimal DownPrice(decimal percentage)
//        {
//            price -= price * percentage / 100;
//            return price;
//        }
//        public int Srno
//        {
//            get { return srno; }
//        }
//        public static decimal bikePrice
//        {
//            get { return price; }
//        }

//        public static int SrccounterValue
//        {
//            get { return srccounter; }
//        }
//    }

//}