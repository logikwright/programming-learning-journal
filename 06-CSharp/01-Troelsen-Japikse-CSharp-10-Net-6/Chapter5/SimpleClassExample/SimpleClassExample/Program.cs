using System;
using SimpleClassExample;

namespace SimpleClassExample
{
    internal class Program
    {
        public static void Main()
        {
            // Allocate and configure a Car object.
            Car myCar = new Car();
            myCar.petName = "Baleno";
            myCar.currSpeed = 10;

            Console.WriteLine("");
            Console.WriteLine("*****Hello! from Car.cs*****");

            // Speed up the car a few times and print out the 
            // new state.
            for (int i = 0; i <= 10; i++)
            {
                myCar.SpeedUp(5);
                myCar.PrintState();
            }
            
            MotorcycleV1 mcOne = new MotorcycleV1();
            
            Console.WriteLine("");
            Console.WriteLine("*****Hello! from MotorcycleV1.cs*****");

            mcOne.PopAWheely();

            MotorcycleV2 mcTwo = new MotorcycleV2();
            MotorcycleV2 mcThree = new MotorcycleV2(3);
            
            Console.WriteLine("");
            Console.WriteLine("*****Hello! from MotorcycleV2.cs*****");

            mcTwo.PopAWheely();

            Console.WriteLine("");
            Console.WriteLine("*****Hello! from MotorcycleV2.cs*****");

            mcThree.PopAWheely();

            Console.WriteLine("");
            Console.WriteLine("*****Hello! from MotorcycleV3.cs*****");
            
            MotorcycleV3 mcThree = new MotorcycleV3();
            mcThree.S

            Console.ReadLine();
        }
    }
}
