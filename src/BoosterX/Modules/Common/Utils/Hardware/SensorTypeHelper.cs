using System;
using System.Globalization;
using LibreHardwareMonitor.Hardware;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal static class SensorTypeHelper
{
	internal static string FormatText(SensorType sensorType, string text, float? amount2)
	{
		if (!amount2.HasValue)
		{
			return "-";
		}
		string text2;
		switch (sensorType)
		{
		case SensorType.Throughput:
			return FormatTextString(text, amount2.Value);
		case SensorType.TimeSpan:
			return TimeSpan.FromSeconds(amount2.Value).ToString("g", CultureInfo.CurrentCulture);
		case SensorType.Voltage:
			text2 = "0.000 'V'";
			break;
		case SensorType.Current:
			text2 = "0.000 'A'";
			break;
		case SensorType.Power:
			text2 = "0.0 'W'";
			break;
		case SensorType.Clock:
			text2 = "0.0 'MHz'";
			break;
		case SensorType.Temperature:
			text2 = "0.0 '°C'";
			break;
		case SensorType.Frequency:
			text2 = "0.0 'Hz'";
			break;
		case SensorType.Fan:
			text2 = "0 'RPM'";
			break;
		case SensorType.Flow:
			text2 = "0.0 'L/h'";
			break;
		case SensorType.Load:
		case SensorType.Control:
		case SensorType.Level:
			text2 = "0.0 '%'";
			break;
		case SensorType.Factor:
			text2 = "0.000";
			break;
		case SensorType.Data:
			text2 = "0.0 'GB'";
			break;
		case SensorType.SmallData:
			text2 = "0.0 'MB'";
			break;
		default:
			text2 = "0.###";
			break;
		case SensorType.Timing:
			text2 = "0.000 'ns'";
			break;
		case SensorType.Energy:
			text2 = "0 'mWh'";
			break;
		case SensorType.Noise:
			text2 = "0 'dBA'";
			break;
		case SensorType.Conductivity:
			text2 = "0.0 'µS/cm'";
			break;
		case SensorType.Humidity:
			text2 = "0 '%'";
			break;
		}
		string text3 = text2;
		return amount2.Value.ToString(text3, CultureInfo.CurrentCulture);
	}

	private static string FormatTextString(string value, float amount)
	{
		if (value == "Connection Speed")
		{
			if (amount < 1024f)
			{
				return $"{amount:F0} bps";
			}
			if (amount < 1048576f)
			{
				return $"{amount / 1024f:F1} Kbps";
			}
			if (amount < 1.0737418E+09f)
			{
				return $"{amount / 1048576f:F1} Mbps";
			}
			return $"{amount / 1.0737418E+09f:F1} Gbps";
		}
		if (!(amount < 1048576f))
		{
			return $"{amount / 1048576f:F1} MB/s";
		}
		return $"{amount / 1024f:F1} KB/s";
	}
}
