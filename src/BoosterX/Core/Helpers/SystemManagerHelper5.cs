using System;
using System.Collections.Concurrent;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using BoosterX.UI;
using PIManagerX;

namespace BoosterX.Core;

internal static class SystemManagerHelper5
{
	private static readonly ConcurrentDictionary<string, BitmapSource> _cache = new ConcurrentDictionary<string, BitmapSource>(StringComparer.OrdinalIgnoreCase);

	private static readonly ConcurrentDictionary<string, BitmapSource> _cache2 = new ConcurrentDictionary<string, BitmapSource>(StringComparer.OrdinalIgnoreCase);

	private static readonly System.Windows.Media.Brush _brush = CreateBrush();

	public static BitmapSource ResolveBitmapSource(string value, ShellVerbMode shellVerbMode)
	{
		return ResolveBitmapSourceString(value, string.Empty, shellVerbMode);
	}

	public static BitmapSource ResolveBitmapSourceString(string value, string text, ShellVerbMode shellVerbMode)
	{
		string key = $"{shellVerbMode}|{value ?? string.Empty}|{text ?? string.Empty}";
		return _cache.GetOrAdd(key, (string value2) => ResolveBitmapSource2(value, text, shellVerbMode));
	}

	public static string FormatText(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return "fluent:" + value.Trim();
		}
		return string.Empty;
	}

	public static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return "material:" + value.Trim();
		}
		return string.Empty;
	}

	public static string FormatTextIntPtr(IntPtr handle)
	{
		if (!(handle == IntPtr.Zero) && !(handle == new IntPtr(-1)))
		{
			try
			{
				BitmapSource bitmapSource = Imaging.CreateBitmapSourceFromHBitmap(handle, IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
				bitmapSource.Freeze();
				string text = "native-menu:" + Guid.NewGuid().ToString("N");
				_cache2[text] = bitmapSource;
				return text;
			}
			catch (ArgumentException)
			{
				return string.Empty;
			}
			catch (InvalidOperationException)
			{
				return string.Empty;
			}
			catch (COMException)
			{
				return string.Empty;
			}
		}
		return string.Empty;
	}

	private static BitmapSource ResolveBitmapSource2(string value, string text, ShellVerbMode shellVerbMode)
	{
		if (TryGetValue(value, out var bitmapSource))
		{
			return bitmapSource;
		}
		if (TryGetValue(text, out bitmapSource))
		{
			return bitmapSource;
		}
		return ResolveBitmapSourceShellVerbMode(shellVerbMode);
	}

	private static bool TryGetValue(string value, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		if (value.StartsWith("fluent:", StringComparison.OrdinalIgnoreCase))
		{
			return TryGetValueString(value.Substring(7), out bitmapSource);
		}
		if (value.StartsWith("material:", StringComparison.OrdinalIgnoreCase))
		{
			return TryGetValue2(value.Substring(9), out bitmapSource);
		}
		if (value.StartsWith("filetype:", StringComparison.OrdinalIgnoreCase))
		{
			return TryGetValue6(value.Substring(9), out bitmapSource);
		}
		if (value.Equals("stock:shield", StringComparison.OrdinalIgnoreCase))
		{
			return TryGetValueUInt32(77u, out bitmapSource);
		}
		if (value.StartsWith("native-menu:", StringComparison.OrdinalIgnoreCase) && _cache2.TryGetValue(value, out bitmapSource))
		{
			return true;
		}
		if (TryGetValue3(value, out bitmapSource))
		{
			return true;
		}
		if (!TryGetValue7(value, out var text, out var count))
		{
			return false;
		}
		if (!File.Exists(text))
		{
			return false;
		}
		string extension = Path.GetExtension(text);
		if (!extension.Equals(".ico", StringComparison.OrdinalIgnoreCase) && !extension.Equals(".icon", StringComparison.OrdinalIgnoreCase))
		{
			if (TryGetValue4(text, count, out bitmapSource))
			{
				return true;
			}
			return TryGetValue5(text, out bitmapSource);
		}
		return TryGetValue3(text, out bitmapSource);
	}

	private static bool TryGetValueString(string value, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		if (int.TryParse(value?.Trim(), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result) && result >= 0 && result <= 1114111 && (result < 55296 || result > 57343))
		{
			try
			{
				Typeface typeface = new Typeface(new System.Windows.Media.FontFamily("Segoe Fluent Icons"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal);
				FormattedText formattedText = new FormattedText(char.ConvertFromUtf32(result), CultureInfo.InvariantCulture, FlowDirection.LeftToRight, typeface, 20.0, _brush, 1.0);
				DrawingVisual drawingVisual = new DrawingVisual();
				using (DrawingContext drawingContext = drawingVisual.RenderOpen())
				{
					double x = Math.Max(0.0, (20.0 - formattedText.WidthIncludingTrailingWhitespace) / 2.0);
					double y = Math.Max(0.0, (20.0 - formattedText.Height) / 2.0);
					drawingContext.DrawText(formattedText, new System.Windows.Point(x, y));
				}
				RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(20, 20, 96.0, 96.0, PixelFormats.Pbgra32);
				renderTargetBitmap.Render(drawingVisual);
				renderTargetBitmap.Freeze();
				bitmapSource = renderTargetBitmap;
				return true;
			}
			catch (ArgumentException)
			{
				bitmapSource = null;
				return false;
			}
			catch (InvalidOperationException)
			{
				bitmapSource = null;
				return false;
			}
		}
		return false;
	}

	private static bool TryGetValue2(string value, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		try
		{
			bitmapSource = MicrosoftXboxService.ResolveBitmapSourceString(value.Trim());
			BitmapSource obj = bitmapSource;
			if (obj != null && obj.CanFreeze)
			{
				bitmapSource.Freeze();
			}
			return bitmapSource != null;
		}
		catch (ArgumentException)
		{
			bitmapSource = null;
			return false;
		}
		catch (FormatException)
		{
			bitmapSource = null;
			return false;
		}
		catch (InvalidOperationException)
		{
			bitmapSource = null;
			return false;
		}
	}

	private static bool TryGetValue3(string value, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		string text = (value ?? string.Empty).Trim().Trim('"');
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		try
		{
			if (!Uri.TryCreate(text, UriKind.Absolute, out var result))
			{
				result = new Uri(Path.GetFullPath(text), UriKind.Absolute);
			}
			BitmapImage bitmapImage = new BitmapImage();
			bitmapImage.BeginInit();
			bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
			bitmapImage.UriSource = result;
			bitmapImage.EndInit();
			bitmapImage.Freeze();
			bitmapSource = bitmapImage;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool TryGetValue4(string value, int count, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		IntPtr[] array = new IntPtr[1];
		IntPtr[] array2 = new IntPtr[1];
		try
		{
			if (PManagerX.ExtractIconEx(value, count, array, array2, 1u) == 0)
			{
				return false;
			}
			IntPtr intPtr = ((array[0] != IntPtr.Zero) ? array[0] : array2[0]);
			if (intPtr == IntPtr.Zero)
			{
				return false;
			}
			BitmapSource bitmapSource2 = Imaging.CreateBitmapSourceFromHIcon(intPtr, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(18, 18));
			bitmapSource2.Freeze();
			bitmapSource = bitmapSource2;
			return true;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (array[0] != IntPtr.Zero)
			{
				PManagerX.DestroyIcon(array[0]);
			}
			if (array2[0] != IntPtr.Zero && array2[0] != array[0])
			{
				PManagerX.DestroyIcon(array2[0]);
			}
		}
	}

	private static bool TryGetValue5(string value, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		try
		{
			using Icon icon = Icon.ExtractAssociatedIcon(value);
			if (icon == null)
			{
				return false;
			}
			BitmapSource bitmapSource2 = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(18, 18));
			bitmapSource2.Freeze();
			bitmapSource = bitmapSource2;
			return true;
		}
		catch
		{
			return false;
		}
	}

	private static bool TryGetValue6(string value, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim();
		if (!text.StartsWith(".", StringComparison.Ordinal))
		{
			text = "." + text;
		}
		PManagerX.ShellFileInfo psfi = default(PManagerX.ShellFileInfo);
		try
		{
			if (!(PManagerX.SHGetFileInfo(text, 128u, out psfi, (uint)Marshal.SizeOf(typeof(PManagerX.ShellFileInfo)), 273u) == IntPtr.Zero) && !(psfi.Icon == IntPtr.Zero))
			{
				BitmapSource bitmapSource2 = Imaging.CreateBitmapSourceFromHIcon(psfi.Icon, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(18, 18));
				bitmapSource2.Freeze();
				bitmapSource = bitmapSource2;
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (psfi.Icon != IntPtr.Zero)
			{
				PManagerX.DestroyIcon(psfi.Icon);
			}
		}
	}

	private static bool TryGetValueUInt32(uint value, out BitmapSource bitmapSource)
	{
		bitmapSource = null;
		IntPtr icon = IntPtr.Zero;
		try
		{
			if (PManagerX.GetStockIconHandle(value, 257u, out icon) == 0 && !(icon == IntPtr.Zero))
			{
				BitmapSource bitmapSource2 = Imaging.CreateBitmapSourceFromHIcon(icon, Int32Rect.Empty, BitmapSizeOptions.FromWidthAndHeight(18, 18));
				bitmapSource2.Freeze();
				bitmapSource = bitmapSource2;
				return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
		finally
		{
			if (icon != IntPtr.Zero)
			{
				PManagerX.DestroyIcon(icon);
			}
		}
	}

	private static bool TryGetValue7(string value, out string text, out int count2)
	{
		count2 = 0;
		text = Environment.ExpandEnvironmentVariables((value ?? string.Empty).Trim());
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		if (text.StartsWith("@", StringComparison.Ordinal))
		{
			text = text.Substring(1);
		}
		if (text.StartsWith("\"", StringComparison.Ordinal))
		{
			int num = text.IndexOf('"', 1);
			if (num > 0)
			{
				string text2 = text.Substring(num + 1).Trim();
				if (text2.StartsWith(",", StringComparison.Ordinal))
				{
					int.TryParse(text2.Substring(1).Trim(), out count2);
				}
				text = text.Substring(1, num - 1);
				return !string.IsNullOrWhiteSpace(text);
			}
		}
		int num2 = text.LastIndexOf(',');
		if (num2 > 1 && int.TryParse(text.Substring(num2 + 1).Trim(), out var result))
		{
			count2 = result;
			text = text.Substring(0, num2);
		}
		text = text.Trim().Trim('"');
		return !string.IsNullOrWhiteSpace(text);
	}

	private static BitmapSource ResolveBitmapSourceShellVerbMode(ShellVerbMode shellVerbMode)
	{
		BitmapSource bitmapSource = MicrosoftXboxService.ResolveBitmapSourceString(shellVerbMode switch
		{
			ShellVerbMode.NewMenuGroup => "FileDocument", 
			ShellVerbMode.NewMenuEntry => "FileDocument", 
			ShellVerbMode.Separator => "Minus", 
			ShellVerbMode.ShellExtensionHandler => "MicrosoftWindows", 
			_ => "ApplicationCog", 
		});
		bitmapSource.Freeze();
		return bitmapSource;
	}

	private static System.Windows.Media.Brush CreateBrush()
	{
		SolidColorBrush solidColorBrush = new SolidColorBrush(Colors.White);
		solidColorBrush.Freeze();
		return solidColorBrush;
	}
}
