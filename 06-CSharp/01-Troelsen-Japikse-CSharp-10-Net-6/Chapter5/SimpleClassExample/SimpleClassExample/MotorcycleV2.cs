using System;

namespace SimpleClassExample;

class MotorcycleV2
{
    public int driverIntensity;

    public void PopAWheely()
    {
        for (int i = 0; i <= driverIntensity; i++)
        {
            Console.WriteLine("Yeeeee Haaaeeww!");
        }
    }

    // Put back the default constructor, which will
    // set all data members to default values.
    public MotorcycleV2() {}

    // Our custom constructor.
    public MotorcycleV2(int intensity)
    {
        driverIntensity = intensity;
    }
}
