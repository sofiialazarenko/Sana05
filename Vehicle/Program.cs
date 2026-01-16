using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8; 

        List<Vehicle> fleet = new List<Vehicle>();
        fleet.Add(new Car("Toyota", "Camry", 2022, 850000, 4, "Бензин"));
        fleet.Add(new Truck("MAN", "TGX", 2021, 2500000, 20, 3));
        fleet.Add(new Motorcycle("Honda", "CBR 1000RR", 2023, 600000, 1000, true));

        double totalTax = 0;
        Vehicle fastest = fleet[0];

        Console.WriteLine("=== ІНФОРМАЦІЯ ПРО ТРАНСПОРТ ===\n");

        foreach (Vehicle v in fleet)
        {
            Console.WriteLine(v.GetInfo()); 
            Console.WriteLine($"Максимальна швидкість: {v.GetMaxSpeed()} км/год");

            double tax = v.CalculateTax();
            Console.WriteLine($"Транспортний податок: {tax:F2} грн");
            Console.WriteLine(new string('-', 40));

            totalTax += tax;
            if (v.GetMaxSpeed() > fastest.GetMaxSpeed()) fastest = v;
        }

        Console.WriteLine($"Загальна сума податків: {totalTax:F2} грн");
        Console.WriteLine($"Найшвидший транспорт: {fastest.GetInfo()}");

     
    }
}