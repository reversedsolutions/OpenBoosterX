using System.Windows;
using System.Windows.Controls;
using BoosterX.Modules.Common.UserControls.CustomProgressBar;

namespace BoosterX.UI.Controls;

public class ArcThickUserControl : UserControl
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("ArcThick", typeof(double), typeof(CircleUc), new UIPropertyMetadata(double.NaN));

	public double ArcThick
	{
		get
		{
			return (double)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}
}
