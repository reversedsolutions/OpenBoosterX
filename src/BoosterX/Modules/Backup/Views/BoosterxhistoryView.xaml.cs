using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.Backup.Views;

public sealed partial class BoosterxhistoryView : UserControl
{
	private int _count;










	private bool _isEnabled;

	public BoosterxhistoryView()
	{
		InitializeComponent();
	}

	internal void RunAction()
	{
		ProfileItems.Items.Refresh();
	}

	internal void RunAction2()
	{
		_count = 1;
		RunAction4();
	}

	internal void RunAction3()
	{
		if (_count == 2)
		{
			_count = 3;
			RunAction4();
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		_count = 2;
		RunAction4();
	}

	private void OnClick_2(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetDoNotShowBackUpFirstPage(true);
		_count = 0;
		RunAction5();
	}

	private void RunAction4()
	{
		RunAction6();
		BackUpLearnGrid.Visibility = Visibility.Visible;
		switch (_count)
		{
		case 1:
			ApplyUIElement(BackUpLearnOutlineSections);
			ApplyUIElement(BackUpTip1);
			break;
		case 2:
			ApplyUIElement(BackUpLearnOutlineSnapshot);
			ApplyUIElement(BackUpTip2);
			break;
		case 3:
			ApplyUIElement(BackUpLearnOutlineLocalList);
			ApplyUIElement(BackUpTip3);
			break;
		}
	}

	private void RunAction5()
	{
		RunAction6();
		BackUpLearnGrid.Visibility = Visibility.Collapsed;
	}

	private void RunAction6()
	{
		ApplyUIElement2(BackUpLearnOutlineSections);
		ApplyUIElement2(BackUpLearnOutlineSnapshot);
		ApplyUIElement2(BackUpLearnOutlineLocalList);
		ApplyUIElement2(BackUpTip1);
		ApplyUIElement2(BackUpTip2);
		ApplyUIElement2(BackUpTip3);
	}

	private static void ApplyUIElement(UIElement element)
	{
		element.Visibility = Visibility.Visible;
		element.Opacity = 1.0;
	}

	private static void ApplyUIElement2(UIElement element)
	{
		element.Opacity = 0.0;
		element.Visibility = Visibility.Collapsed;
	}

}
