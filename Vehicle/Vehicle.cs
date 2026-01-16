using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Vehicle
{
    protected string brand;
    protected string model;
    protected int year;
    protected double price;

    public Vehicle(string brand, string model, int year, double price)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
        this.price = price;
    }

    public virtual double CalculateTax()
    {
        return price * 0.01;
    }

    public virtual int GetMaxSpeed()
    {
        return 100;
    }

    public virtual string GetInfo()
    {
        return $"{brand} {model} ({year}) | Ціна: {price} грн";
    }
}