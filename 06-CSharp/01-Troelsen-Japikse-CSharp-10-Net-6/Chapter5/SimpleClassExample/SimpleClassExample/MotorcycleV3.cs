using System;

namespace SimpleClassExample;

class MotorcycleV3
{
    public int driverIntensity;

    // New members to represent the name of the driver.
    public string name;
    
    /*
    public void SetDriverName(string name) =>
        name = name;

    The above code will compile but the C# compiler will show an warning message
    informing you that you have assigned a variable back to itself. To resolve this
    we use 'this' keyword.
     */

    public void SetDriverName(string name) =>
        this.name = name;

    public void PopAWheely()
    {
        for (int i = 0; i <= driverIntensity; i++)
        {
            Console.WriteLine($"Yeeeee Haaaeeewww! {i}x.");
        }
    }

    public MotorcycleV3() {}

    public MotorcycleV3(int intensity)
    {
        driverIntensity = intensity;
    }
}

