using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class BatteryDashboard
{
    static void Main(string[] args)
    {
        string csvPath = "/home/farzam/Desktop/ATC_REMANE/battery_data.csv";
        string sohPath = "/home/farzam/Desktop/ATC_REMANE/soh_data.csv";

        Console.WriteLine("==============================================");
        Console.WriteLine("   ATC Reman - NMC Battery Health Dashboard  ");
        Console.WriteLine("==============================================\n");

        // Read battery data CSV
        var lines = File.ReadAllLines(csvPath).Skip(1).ToList();
        var voltages = new List<double>();
        var temperatures = new List<double>();
        var socValues = new List<double>();

        foreach (var line in lines)
        {
            var cols = line.Split(',');
            voltages.Add(double.Parse(cols[1]));
            temperatures.Add(double.Parse(cols[3]));
            socValues.Add(double.Parse(cols[4]));
        }

        // Battery stats
        Console.WriteLine("📊 BATTERY DATA SUMMARY");
        Console.WriteLine($"   Total data points  : {lines.Count}");
        Console.WriteLine($"   Min Voltage        : {voltages.Min():F3} V");
        Console.WriteLine($"   Max Voltage        : {voltages.Max():F3} V");
        Console.WriteLine($"   Min Temperature    : {temperatures.Min():F2} °C");
        Console.WriteLine($"   Max Temperature    : {temperatures.Max():F2} °C");
        Console.WriteLine($"   Current SOC        : {socValues.Last():F1} %");

        // Thermal warning
        double maxTemp = temperatures.Max();
        Console.WriteLine();
        if (maxTemp > 60)
            Console.WriteLine($"⚠️  THERMAL WARNING: Max temp {maxTemp:F1}°C exceeds 60°C threshold!");
        else
            Console.WriteLine($"✅ Temperature normal: Max {maxTemp:F1}°C");

        // Read SOH data
        Console.WriteLine();
        Console.WriteLine("🏥 STATE OF HEALTH (SOH)");
        var sohLines = File.ReadAllLines(sohPath).Skip(1).ToList();
        var sohValues = sohLines
            .Select(l => double.Parse(l.Split(',')[2]))
            .ToList();

        double currentSOH = sohValues.Last();
        Console.WriteLine($"   Cycles analysed    : {sohValues.Count}");
        Console.WriteLine($"   Current SOH        : {currentSOH:F2}%");

        if (currentSOH < 80)
            Console.WriteLine("⚠️  BATTERY END OF LIFE - Replace recommended!");
        else if (currentSOH < 90)
            Console.WriteLine("⚠️  Battery degrading - Monitor closely");
        else
            Console.WriteLine("✅ Battery in good health");

        Console.WriteLine();
        Console.WriteLine("==============================================");
        Console.WriteLine("   ATC Reman Diagnostic Complete             ");
        Console.WriteLine("==============================================");
    }
}
