using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Car : Vehicle
{
    protected int numberOfDoors;
    protected string fuelType;

    public Car(string b, string m, int y, double p, int d, string f) : base(b, m, y, p)
    {
        numberOfDoors = d;
        fuelType = f;
    }

    public override double CalculateTax()
    {
        if (fuelType.ToLower() == "електро") return price * 0.005;
        return price * 0.015;
    }

    public override int GetMaxSpeed()
    {
        return 180;
    }

    public override string GetInfo()
    {
        return $"Легковий автомобіль: {brand} {model} | Дверей: {numberOfDoors} | Паливо: {fuelType}";
    }
}