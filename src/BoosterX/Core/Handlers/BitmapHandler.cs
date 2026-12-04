using System;
using System.Drawing;
using System.IO;
using System.Windows.Media.Imaging;

namespace BoosterX.Core;

internal sealed class BitmapHandler
{
	public static Bitmap ResolveBitmap(string value)
	{
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = new Uri(value, UriKind.RelativeOrAbsolute);
		bitmapImage.EndInit();
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapImage));
			pngBitmapEncoder.Save(memoryStream);
			return new Bitmap(memoryStream);
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	public static byte[] ResolveByte(string value)
	{
		BitmapImage bitmapImage = new BitmapImage();
		bitmapImage.BeginInit();
		bitmapImage.UriSource = new Uri(value, UriKind.RelativeOrAbsolute);
		bitmapImage.EndInit();
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapImage));
			pngBitmapEncoder.Save(memoryStream);
			return memoryStream.ToArray();
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private static (double, double, double) ResolveValueTuple(double value, double amount, double amount2)
	{
		value /= 255.0;
		amount /= 255.0;
		amount2 /= 255.0;
		double num = Math.Max(value, Math.Max(amount, amount2));
		double num2 = Math.Min(value, Math.Min(amount, amount2));
		double num3 = (num + num2) / 2.0;
		double item;
		double num4;
		if (num == num2)
		{
			item = 0.0;
			num4 = 0.0;
		}
		else
		{
			double num5 = num - num2;
			item = ((num3 > 0.5) ? (num5 / (2.0 - num - num2)) : (num5 / (num + num2)));
			num4 = ((num == value) ? ((amount - amount2) / num5 + (double)((amount < amount2) ? 6 : 0)) : ((num != amount) ? ((value - amount) / num5 + 4.0) : ((amount2 - value) / num5 + 2.0)));
			num4 /= 6.0;
		}
		return (num4 * 360.0, item, num3 * 255.0);
	}

	private static (byte, byte, byte) ResolveValueTupleDouble(double value, double amount, double amount2)
	{
		double num3;
		double num2;
		double num;
		if (amount == 0.0)
		{
			num3 = (num2 = (num = amount2));
		}
		else
		{
			Func<double, double, double, double> obj = delegate(double value3, double amount3P1, double amount23P2)
			{
				if (amount23P2 < 0.0)
				{
					amount23P2 += 1.0;
				}
				if (amount23P2 > 1.0)
				{
					amount23P2 -= 1.0;
				}
				if (amount23P2 < 1.0 / 6.0)
				{
					return value3 + (amount3P1 - value3) * 6.0 * amount23P2;
				}
				if (amount23P2 < 0.5)
				{
					return amount3P1;
				}
				return (amount23P2 < 2.0 / 3.0) ? (value3 + (amount3P1 - value3) * (2.0 / 3.0 - amount23P2) * 6.0) : value3;
			};
			double num4 = ((amount2 < 128.0) ? (amount2 * (1.0 + amount)) : (amount2 + amount - amount2 * amount));
			double arg = 2.0 * amount2 - num4;
			num3 = obj(arg, num4, value / 360.0 + 1.0 / 3.0);
			num2 = obj(arg, num4, value / 360.0);
			num = obj(arg, num4, value / 360.0 - 1.0 / 3.0);
		}
		return ((byte)(num3 * 255.0), (byte)(num2 * 255.0), (byte)(num * 255.0));
	}
}
