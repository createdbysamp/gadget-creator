namespace InspectorGadget;

public class ShieldEmitter : ElectronicDevice, IRechargeable
{
    // public properties
    public double ShieldStrength { get; set; }

    // constructor
    public ShieldEmitter(string name, int initialBatteryLevel, double shieldStrength)
        : base(name, initialBatteryLevel)
    {
        ShieldStrength = shieldStrength;
    }

    public override void Use()
    {
        if (IsOn == true && BatteryLevel > 0)
        {
            Console.WriteLine($"{Name} @ {ShieldStrength}!");
            BatteryLevel -= 5;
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
        Console.WriteLine($"{Name} capacitors restored.");
    }
}
