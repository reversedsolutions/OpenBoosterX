using System.Windows;
using System.Windows.Media;

namespace BoosterX.Core;

internal sealed class PointHandler
{
	public static Point ResolvePoint(UIElement element, Point point)
	{
		if (element != null)
		{
			Visual visual = ResolveVisual(element);
			if (visual != null)
			{
				return visual.PointToScreen(point);
			}
		}
		return default(Point);
	}

	private static Visual ResolveVisual(UIElement element)
	{
		DependencyObject parent = VisualTreeHelper.GetParent(element);
		Visual visual = element;
		while (parent != null && visual == null)
		{
			visual = parent as Visual;
			parent = VisualTreeHelper.GetParent(parent);
		}
		return visual;
	}
}
