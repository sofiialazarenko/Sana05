using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Truck : Vehicle
{
    protected double loadCapacity;
    protected int numberOfAxles;

    public Truck(string b, string m, int y, double p, double capacity, int axles) : base(b, m, y, p)
    {
        loadCapacity = capacity;
        numberOfAxles = axles;
    }

    public override double CalculateTax()
    {
        return (price * 0.02) + (loadCapacity * 1000);
    }

    public override int GetMaxSpeed()
    {
        return 120;
    }

    public override string GetInfo()
    {
        return $"Вантажівка: {brand} {model} | Вантажопідйомність: {loadCapacity}т | Осей: {numberOfAxles}";
    }
}
