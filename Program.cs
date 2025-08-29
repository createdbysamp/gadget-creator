using System.Collections.Generic;
using InspectorGadget;

class Program
{
    static void Main()
    {
        // inspector's gadgets 👀
        var laserWatch = new LaserWatch("Inspector's Watch", 50, 100);
        var jetBoots = new JetBoots("Inspector's Boots", 40, 75.5);
        var shieldEmitter = new ShieldEmitter("Inspector's Shield", 30, 80);

        laserWatch.PowerOn();
        laserWatch.Use();
        laserWatch.Use();
        laserWatch.PowerOff();
        laserWatch.Recharge();
        laserWatch.PowerOn();
        laserWatch.Use();

        jetBoots.PowerOn();
        jetBoots.Use();
        jetBoots.Use();
        jetBoots.PowerOff();
        jetBoots.Recharge();
        jetBoots.PowerOn();
        jetBoots.Use();

        shieldEmitter.PowerOn();
        shieldEmitter.Use();
        shieldEmitter.Use();
        shieldEmitter.PowerOff();
        shieldEmitter.Recharge();
        shieldEmitter.PowerOn();
        shieldEmitter.Use();

        // polymorphism with abstract class
        var devices = new List<ElectronicDevice> { laserWatch, jetBoots, shieldEmitter };
        foreach (var device in devices)
        {
            device.PowerOn();
            device.Use();
        }

        // polymorphism with interface
        var rechargeables = new List<IRechargeable> { laserWatch, jetBoots, shieldEmitter };
        foreach (var item in rechargeables)
        {
            item.Recharge();
        }
    }
}
