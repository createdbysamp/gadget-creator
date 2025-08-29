namespace InspectorGadget;

public abstract class ElectronicDevice
{
    // private properties

    private int _batteryLevel = 0;

    // public properties
    public string Name { get; set; }

    // stores name of device 'laser boots'

    public int BatteryLevel
    {
        get { return _batteryLevel; }
        protected set
        {
            // validation (checks)
            if (value < 0 || value > 100)
            {
                Console.WriteLine("Battery Level needs to be between 0 and 100. Resetting.");
                _batteryLevel = 0;
            }
            // case when it is validated
            else
                _batteryLevel = value;
        }
    }

    public bool IsOn { get; private set; }

    // only settable by the ElectronicDevice class itself

    // constructors
    public ElectronicDevice(string name, int initialBatteryLevel)
    {
        Name = name;
        BatteryLevel = initialBatteryLevel;
        IsOn = false;
    }

    // concrete methods
    public void PowerOn()
    {
        if (_batteryLevel == 0)
        {
            Console.WriteLine($"Battery is empty... {Name} is still off.");
        }
        else
        {
            IsOn = true;
            Console.WriteLine($"{Name} is now ON.");
        }
    }

    public void PowerOff()
    {
        if (!IsOn)
            Console.WriteLine($"{Name} did nothing ... It might be outta juice.");
        else
        {
            IsOn = true;
            Console.WriteLine($"Powering off the {Name}");
        }
    }

    // abstract methods (classes that inherit from ED must provide their own implementation of this class)
    public abstract void Use();
}
