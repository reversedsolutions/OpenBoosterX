using System;
using System.Windows;
using System.Windows.Controls;

namespace BoosterX.UI.Controls;

public sealed class CustomCanvas : Canvas
{
	protected override Size MeasureOverride(Size size)
	{
		double num = 0.0;
		double num2 = 0.0;
		foreach (object child in base.Children)
		{
			if (child is FrameworkElement frameworkElement)
			{
				frameworkElement.Measure(size);
				double num3 = Canvas.GetTop(frameworkElement) + frameworkElement.DesiredSize.Height;
				if (!double.IsInfinity(num3) && !double.IsNaN(num3))
				{
					num = Math.Max(num, num3);
				}
				num3 = Canvas.GetLeft(frameworkElement) + frameworkElement.DesiredSize.Width;
				if (!double.IsInfinity(num3) && !double.IsNaN(num3))
				{
					num2 = Math.Max(num2, num3);
				}
			}
		}
		return new Size(num2, num);
	}
}
