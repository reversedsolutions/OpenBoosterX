using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using BoosterX.Core;

namespace BoosterX.Modules.Common.UserControls.Loading;

public sealed partial class LoadingUc : UserControl
{



	private bool _isEnabled;

	public LoadingUc()
	{
		InitializeComponent();
		RandomWidth.Width = DoubleExtensions.CalculateValueInt32(150, 350);
	}

	private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (base.IsVisible)
		{
			ApplyUIElement(Circle, 0);
			ApplyUIElement(RandomWidth, 90);
			ApplyUIElement(Long, 180);
		}
		else
		{
			ApplyUIElement2(Circle);
			ApplyUIElement2(RandomWidth);
			ApplyUIElement2(Long);
		}
	}

	private static void ApplyUIElement(UIElement element, int count)
	{
		element.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.35, 1.0, TimeSpan.FromMilliseconds(450.0))
		{
			BeginTime = TimeSpan.FromMilliseconds(count),
			AutoReverse = true,
			RepeatBehavior = RepeatBehavior.Forever
		});
	}

	private static void ApplyUIElement2(UIElement element)
	{
		element.BeginAnimation(UIElement.OpacityProperty, null);
		element.Opacity = 1.0;
	}

}
