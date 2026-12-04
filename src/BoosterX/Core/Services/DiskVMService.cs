using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class DiskVMService
{
	public sealed class DiskNameItem
	{
		private string _text;

		private double _amount;

		private double _amount2;

		private double _amount3;

		public string DiskName { get; set; }

		public DiskNameItem(string value, string text, double amount2, double amount3, double amount4)
		{
			DiskName = value;
			SetText(text);
			SetAmount(amount2);
			SetAmountDouble(amount3);
			SetAmount2(amount4);
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public double GetAmount()
		{
			return _amount;
		}

		public void SetAmount(double value)
		{
			_amount = value;
		}

		public double GetAmount2()
		{
			return _amount2;
		}

		public void SetAmountDouble(double value)
		{
			_amount2 = value;
		}

		public double GetAmount3()
		{
			return _amount3;
		}

		public void SetAmount2(double value)
		{
			_amount3 = value;
		}
	}

	public static List<DiskNameItem> List = new List<DiskNameItem>();

	private static double CalculateValue()
	{
		try
		{
			double num = 0.0;
			string[] entries = CoreItem8.Entries;
			foreach (string value in entries)
			{
				num += ProcessUtilsHelper.CalculateValue2(value);
			}
			return num;
		}
		catch
		{
			return 0.0;
		}
	}

	public static Task UpdateAsync()
	{
		return Task.Run(delegate
		{
			List<DiskNameItem> list = new List<DiskNameItem>();
			try
			{
				DriveInfo[] drives = DriveInfo.GetDrives();
				foreach (DriveInfo driveInfo in drives)
				{
					if (driveInfo.IsReady)
					{
						list.Add(new DiskNameItem(driveInfo.Name.Remove(driveInfo.Name.Length - 2), driveInfo.DriveType.ToString(), (double)driveInfo.TotalSize / 1073741824.0, (double)driveInfo.AvailableFreeSpace / 1073741824.0, driveInfo.Name.Remove(driveInfo.Name.Length - 2).Contains("C") ? CalculateValue() : 0.0));
					}
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[DiskVM] Failed to update disk space and trash size information", exception);
			}
			List = list;
		});
	}

	public static Task UpdateAsyncInt32(int value)
	{
		return Task.Run(delegate
		{
			DriveInfo[] drives = DriveInfo.GetDrives();
			try
			{
				List[value].SetAmountDouble(drives[value].AvailableFreeSpace / 1073741824L);
				List[value].SetAmount2(drives[value].Name.Remove(drives[value].Name.Length - 2).Contains("C") ? CalculateValue() : 0.0);
			}
			catch (Exception exception)
			{
				AppLogger.WarnString($"Failed to update disk info for index {value}", exception);
			}
		});
	}
}
