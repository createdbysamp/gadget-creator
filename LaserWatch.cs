namespace InspectorGadget;

public class LaserWatch : ElectronicDevice, IRechargeable
{
    public int LaserStrength { get; set; }

    // constructor
    public LaserWatch(string name, int initialBatteryLevel, int laserStrength)
        : base(name, initialBatteryLevel)
    {
        LaserStrength = laserStrength;
    }

    public override void Use()
    {
        // check if IsOn == true && BatteryLevel > 10
        if (IsOn == true && BatteryLevel > 10)
        {
            Console.WriteLine($"{Name} zaps with a {LaserStrength} Watt laser!");
            BatteryLevel -= 10;
            // print confirmation
        }
        else
        {
            Console.WriteLine("Not enough battery!");
            // print error msg
        }
        // Console.WriteLine($"Using LaserWatch with strength {LaserStrength}!");
    }

    public void Recharge()
    {
        BatteryLevel = 100;
        Console.WriteLine($"{Name} is fully recharged.");
    }
}
