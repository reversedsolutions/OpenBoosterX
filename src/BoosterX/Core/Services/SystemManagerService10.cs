using System;
using System.Drawing;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media.Imaging;
using PIManagerX;

namespace BoosterX.Core;

public sealed class SystemManagerService10
{
	private static Lazy<BitmapSource> _lazy;

	public static BitmapSource ResolveBitmapSource(string value)
	{
		Guid.TryParse(value, out var id);
		_lazy = new Lazy<BitmapSource>(delegate
		{
			if (!PManagerX.SetupDiLoadClassIcon(id, out var LargeIcon, IntPtr.Zero))
			{
				return null;
			}
			using Icon icon = Icon.FromHandle(LargeIcon);
			BitmapSource result = Imaging.CreateBitmapSourceFromHIcon(icon.Handle, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
			PManagerX.DestroyIcon(LargeIcon);
			return result;
		}, isThreadSafe: false);
		return _lazy.Value;
	}

	internal static int TryResolve(string value, out string text)
	{
		text = new string(value.ToCharArray());
		int result = PManagerX.PathParseIconLocation(text);
		int num = text.LastIndexOf('\0');
		if (num >= 0)
		{
			text = text.Substring(0, num);
		}
		return result;
	}

	internal static string FormatText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return value;
		}
		if (value.Contains("%"))
		{
			return Environment.ExpandEnvironmentVariables(value);
		}
		return value;
	}
}
