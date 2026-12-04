using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using BoosterX.Core;

namespace BoosterX.Modules.Backup.Views;

public sealed partial class ComparehistoryView : UserControl
{
	private HistoryService2 _historyService2;







	private bool _isEnabled;

	public ComparehistoryView()
	{
		InitializeComponent();
		base.DataContextChanged += OnDependencyPropertyChanged;
		base.SizeChanged += OnSizeChanged;
	}

	private void OnDependencyPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (_historyService2 != null)
		{
			_historyService2.UnsubscribeEventHandler(UpdateUi);
		}
		_historyService2 = e.NewValue as HistoryService2;
		if (_historyService2 != null)
		{
			_historyService2.SubscribeEventHandler(UpdateUi);
		}
		RunAction();
	}

	private void UpdateUi(object sender, EventArgs e)
	{
		base.Dispatcher.Invoke(RunAction2);
	}

	private void RunAction()
	{
		int num = Math.Max(_historyService2?.ComparisonHeaders.Count ?? 0, 3);
		ComparisonSurface.MinWidth = 255.0 + (double)num * 190.0;
	}

	private void NameTB_GotFocus(object sender, RoutedEventArgs e)
	{
		(sender as TextBox)?.SelectAll();
	}

	private void NameTB_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		if (sender is TextBox && !FileUtilsService.MatchPattern(e.Text))
		{
			e.Handled = true;
		}
	}

	private void OnSizeChanged(object sender, SizeChangedEventArgs e)
	{
		RunAction();
	}

	private void RunAction2()
	{
		RunAction();
		ComparisonResultPanel.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(180.0)));
	}
}
