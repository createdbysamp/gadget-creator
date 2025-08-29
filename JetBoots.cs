namespace InspectorGadget;

public class JetBoots : ElectronicDevice, IRechargeable
{
    // public properties
    public double ThrustPower { get; set; }

    // constructor
    public JetBoots(string name, int initialBatteryLevel, double thrustPower)
        : base(name, initialBatteryLevel)
    {
        ThrustPower = thrustPower;
    }

    public override void Use()
    {
        if (IsOn == true && BatteryLevel > 0)
        {
            Console.WriteLine($"{Name} blasts off with {ThrustPower} thrust power!");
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
        Console.WriteLine($"{Name} fuel cells are topped off. Nice.");
    }
}
