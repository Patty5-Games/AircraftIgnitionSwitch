using System;
namespace Patty5.AircraftIgnition
{
    public static class Tests
    {
        static int count;
        static void Check(bool result, string name)
        {
            if (!result) throw new Exception(name);
            Console.WriteLine("PASS " + name);
            count++;
        }
        static void Main()
        {
            Check(SwitchPolicy.CanToggle(true,true,true,0),"Regression: landed, gear extended, stationary; shutdown permitted");
            Check(!SwitchPolicy.CanToggle(true,false,true,0),"Not landed, block shutdown");
            Check(!SwitchPolicy.CanToggle(true,true,false,0),"Gear not extended, block shutdown");
            Check(!SwitchPolicy.CanToggle(true,true,true,6.26f),"Rolling too fast, block shutdown");
            Check(SwitchPolicy.CanToggle(true,true,true,6.25f),"Boundary ground speed");
            Check(!SwitchPolicy.CanToggle(true,false,false,300),"Airborne, block shutdown");
            Check(!SwitchPolicy.CanToggle(true,true,true,float.PositiveInfinity),"Missing rigidbody, block shutdown");
            Check(!SwitchPolicy.CanToggle(true,true,true,float.NaN),"Invalid speed, block shutdown");
            Check(SwitchPolicy.CanToggle(false,true,true,0),"Parked restart permitted");
            Check(SwitchPolicy.CanToggle(false,false,false,300),"Airborne restart permitted");
            Console.WriteLine(count+" checks passed.");
        }
    }
}
