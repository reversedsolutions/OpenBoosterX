using System;
using System.Windows;

namespace BoosterX.Core;

internal static class ThicknessExtensions
{
	public static Size CreateSize(this Thickness thickness)
	{
		return new Size(thickness.Left + thickness.Right, thickness.Top + thickness.Bottom);
	}

	public static Rect ResolveRect(this Rect rect, Thickness thickness)
	{
		return new Rect(rect.Left + thickness.Left, rect.Top + thickness.Top, Math.Max(0.0, rect.Width - thickness.Left - thickness.Right), Math.Max(0.0, rect.Height - thickness.Top - thickness.Bottom));
	}
}
