using System.Windows;
using System.Windows.Controls;

namespace BoosterX.UI.Controls;

public class OnlyPCoresPage : Page
{
	public static readonly DependencyProperty DependencyProperty = DependencyProperty.Register("OnlyPCores", typeof(bool), typeof(OnlyPCoresPage), new UIPropertyMetadata(false));

	public static readonly DependencyProperty DependencyProperty2 = DependencyProperty.Register("DisableCore0", typeof(bool), typeof(OnlyPCoresPage), new UIPropertyMetadata(false));

	public static readonly DependencyProperty DependencyProperty3 = DependencyProperty.Register("DisableHyperThreading", typeof(bool), typeof(OnlyPCoresPage), new UIPropertyMetadata(false));

	public static readonly DependencyProperty DependencyProperty4 = DependencyProperty.Register("CustomChoose", typeof(bool), typeof(OnlyPCoresPage), new UIPropertyMetadata(false));

	public bool OnlyPCores
	{
		get
		{
			return (bool)GetValue(DependencyProperty);
		}
		set
		{
			SetValue(DependencyProperty, value);
		}
	}

	public bool DisableCore0
	{
		get
		{
			return (bool)GetValue(DependencyProperty2);
		}
		set
		{
			SetValue(DependencyProperty2, value);
		}
	}

	public bool DisableHyperThreading
	{
		get
		{
			return (bool)GetValue(DependencyProperty3);
		}
		set
		{
			SetValue(DependencyProperty3, value);
		}
	}

	public bool CustomChoose
	{
		get
		{
			return (bool)GetValue(DependencyProperty4);
		}
		set
		{
			SetValue(DependencyProperty4, value);
		}
	}
}
