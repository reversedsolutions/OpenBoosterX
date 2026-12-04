using System;
using System.Windows.Media;
using BoosterX.Modules.Common.Utils.UI;
using LibreHardwareMonitor.Hardware;
using Material.Icons;

namespace BoosterX.Modules.Tweaking.Modules.Nvidia;

internal static class EmbeddedControllerHelper
{
	internal static int CalculateValue(string value)
	{
		switch (value)
		{
		case "Cpu":
			return 0;
		case "Memory":
			return 3;
		case "Storage":
			return 4;
		case "GpuAmd":
		case "GpuIntel":
		case "GpuNvidia":
			return 1;
		case "EmbeddedController":
		case "SuperIO":
		case "Motherboard":
			return 2;
		default:
			return 5;
		}
	}

	internal static string FormatText(string value)
	{
		switch (value)
		{
		case "EmbeddedController":
			return "EC";
		case "Psu":
			return "PSU";
		case "Cpu":
			return "CPU";
		case "Memory":
			return "RAM";
		case "Cooler":
			return "FAN";
		case "Network":
			return "NET";
		case "Battery":
			return "BAT";
		case "SuperIO":
			return "SIO";
		case "Storage":
			return "DRV";
		case "GpuAmd":
		case "GpuIntel":
		case "GpuNvidia":
			return "GPU";
		case "Motherboard":
			return "MBR";
		case "PowerMonitor":
			return "PWR";
		default:
			return "HW";
		}
	}

	internal static MaterialIconKind ResolveMaterialIconKind(SensorType sensorType)
	{
		return sensorType switch
		{
			SensorType.Voltage => MaterialIconKind.Flash, 
			SensorType.Current => MaterialIconKind.CurrentDc, 
			SensorType.Power => MaterialIconKind.LightningBolt, 
			SensorType.Clock => MaterialIconKind.ClockOutline, 
			SensorType.Temperature => MaterialIconKind.Thermometer, 
			SensorType.Load => MaterialIconKind.Gauge, 
			SensorType.Frequency => MaterialIconKind.SineWave, 
			SensorType.Fan => MaterialIconKind.Fan, 
			SensorType.Flow => MaterialIconKind.Water, 
			SensorType.Control => MaterialIconKind.Tune, 
			SensorType.Level => MaterialIconKind.Percent, 
			SensorType.Factor => MaterialIconKind.Scale, 
			SensorType.Data => MaterialIconKind.Database, 
			SensorType.SmallData => MaterialIconKind.DatabaseOutline, 
			SensorType.Throughput => MaterialIconKind.Speedometer, 
			SensorType.TimeSpan => MaterialIconKind.TimerOutline, 
			SensorType.Timing => MaterialIconKind.Timer, 
			SensorType.Energy => MaterialIconKind.BatteryCharging, 
			SensorType.Noise => MaterialIconKind.VolumeHigh, 
			SensorType.Conductivity => MaterialIconKind.LightningBoltOutline, 
			SensorType.Humidity => MaterialIconKind.WaterPercent, 
			_ => MaterialIconKind.ChartLine, 
		};
	}

	internal static Brush ResolveBrush(string value)
	{
		if (value.IndexOf("Gpu", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return VisualUtils.greenColor2;
		}
		if (value.IndexOf("Storage", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return VisualUtils.whiteComboColor;
		}
		if (value.IndexOf("Network", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return VisualUtils.CreateSolidColorBrush(Color.FromRgb(45, byte.MaxValue, 70));
		}
		if (value.IndexOf("Motherboard", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return VisualUtils.orangeColor;
		}
		if (!(value == "Memory"))
		{
			if (!(value == "SuperIO"))
			{
				return VisualUtils.mainColor2;
			}
			return VisualUtils.whiteComboColor;
		}
		return VisualUtils.yellowColor;
	}

	internal static int CalculateValueSensorType(SensorType sensorType, bool flag)
	{
		return sensorType switch
		{
			SensorType.Voltage => flag ? 5 : 6, 
			SensorType.Power => 3, 
			SensorType.Clock => 1, 
			SensorType.Temperature => 0, 
			SensorType.Load => 2, 
			SensorType.Fan => flag ? 6 : 7, 
			SensorType.Control => flag ? 7 : 5, 
			SensorType.Level => 10, 
			SensorType.Factor => 4, 
			SensorType.Data => 9, 
			SensorType.SmallData => 8, 
			SensorType.Throughput => 11, 
			SensorType.Timing => 12, 
			_ => (int)(13 + sensorType), 
		};
	}

	internal static Brush ResolveBrushSensorType(SensorType sensorType)
	{
		switch (sensorType)
		{
		default:
			return VisualUtils.mainColor3;
		case SensorType.Voltage:
		case SensorType.Current:
		case SensorType.Power:
			return VisualUtils.yellowColor;
		case SensorType.Clock:
			return VisualUtils.mainColor;
		case SensorType.Temperature:
			return VisualUtils.redColor;
		case SensorType.Load:
			return VisualUtils.mainColor2;
		case SensorType.Frequency:
			return VisualUtils.purpleColor;
		case SensorType.Fan:
		case SensorType.Flow:
			return VisualUtils.greenColor2;
		}
	}
}
