using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BatteryGUI;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private async void LoadCsv_Click(object sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Select Battery CSV",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType("CSV Files") { Patterns = new[] { "*.csv" } }
            }
        });

        if (files == null || files.Count == 0) return;
        var path = files[0].Path.LocalPath;
        LoadBatteryData(path);
    }

    private void LoadBatteryData(string path)
    {
        try
        {
            var lines = File.ReadAllLines(path).Skip(1).ToList();
            if (lines.Count == 0) return;

            var voltages = new List<double>();
            var temperatures = new List<double>();
            var socValues = new List<double>();
            var logItems = new List<string>();

            logItems.Add("Time[s]      Voltage[V]   Current[A]   Temp[C]      SOC[%]");
            logItems.Add(new string('-', 65));

            int rowIndex = 0;
            foreach (var line in lines)
            {
                var cols = line.Split(',');
                if (cols.Length < 5) continue;
                double t = double.Parse(cols[0]);
                double v = double.Parse(cols[1]);
                double i = double.Parse(cols[2]);
                double temp = double.Parse(cols[3]);
                double soc = double.Parse(cols[4]);
                voltages.Add(v);
                temperatures.Add(temp);
                socValues.Add(soc);
                if (rowIndex % 20 == 0)
                    logItems.Add($"{t,-12:F1} {v,-12:F3} {i,-12:F2} {temp,-12:F2} {soc,-10:F1}");
                rowIndex++;
            }

            double minV = voltages.Min();
            double maxV = voltages.Max();
            VoltageText.Text = $"{voltages.Last():F3} V";
            VoltageRange.Text = $"Range: {minV:F3} V to {maxV:F3} V";

            double maxTemp = temperatures.Max();
            TempText.Text = $"{maxTemp:F1} C";
            if (maxTemp > 60)
            {
                TempText.Foreground = Avalonia.Media.Brushes.Red;
                TempStatus.Text = "CRITICAL - Exceeds 60C!";
                ShowWarning($"Temperature reached {maxTemp:F1}C - thermal risk!");
            }
            else if (maxTemp > 45)
            {
                TempText.Foreground = Avalonia.Media.Brushes.Orange;
                TempStatus.Text = "Elevated - Monitor closely";
            }
            else
            {
                TempStatus.Text = "Normal operating range";
            }

            double currentSoc = socValues.Last();
            SocText.Text = $"{currentSoc:F1}%";
            SocBar.Value = currentSoc;

            double soh = Math.Min(100, (maxV / 4.2) * 100);
            SohText.Text = $"{soh:F1}%";
            SohBar.Value = soh;
            SohStatus.Text = soh < 80 ? "End of Life - Replace!" :
                             soh < 90 ? "Degrading - Monitor" : "Healthy";

            DataLog.ItemsSource = logItems;
            StatusBar.Text = $"Loaded {lines.Count} data points from {Path.GetFileName(path)}";
        }
        catch (Exception ex)
        {
            StatusBar.Text = $"Error: {ex.Message}";
        }
    }

    private void ShowWarning(string message)
    {
        WarningCard.IsVisible = true;
        WarningText.Text = message;
    }
}