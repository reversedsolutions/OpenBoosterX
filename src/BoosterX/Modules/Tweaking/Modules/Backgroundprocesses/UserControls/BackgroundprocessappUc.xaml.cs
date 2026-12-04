using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace BoosterX.Modules.Tweaking.Modules.Backgroundprocesses.UserControls;

public sealed partial class BackgroundprocessappUc : UserControl
{
	private string _text;


	private bool _isEnabled;

	public BackgroundprocessappUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
		base.DataContextChanged += OnDependencyPropertyChanged;
	}

	private void RunAction()
	{
		if (base.DataContext is TweakingStateViewModel tweakingStateViewModel)
		{
			tweakingStateViewModel.RunAction2();
		}
	}

	private void AppCheckBox_Checked(object sender, RoutedEventArgs e)
	{
		RunAction2();
	}

	private void OnTargetUpdated(object sender, DataTransferEventArgs e)
	{
		TextBlock textBlock = (TextBlock)sender;
		bool num = Matches(_text, textBlock.Text);
		_text = textBlock.Text;
		textBlock.BeginAnimation(UIElement.OpacityProperty, null);
		textBlock.Opacity = 1.0;
		if (num)
		{
			textBlock.BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(200.0)));
		}
	}

	internal static bool Matches(string value, string text)
	{
		if (value != null)
		{
			return !string.Equals(value, text, StringComparison.Ordinal);
		}
		return false;
	}

	private void RunAction2()
	{
		if (base.DataContext is TweakingStateViewModel tweakingStateViewModel)
		{
			tweakingStateViewModel.RunAction3();
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		base.Dispatcher.BeginInvoke(new Action(RunAction), DispatcherPriority.ContextIdle);
	}

	private void OnDependencyPropertyChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		_text = null;
		if (base.IsLoaded)
		{
			base.Dispatcher.BeginInvoke(new Action(RunAction), DispatcherPriority.ContextIdle);
			CheckBox appCheckBox = AppCheckBox;
			if (appCheckBox != null && appCheckBox.IsChecked.GetValueOrDefault())
			{
				RunAction2();
			}
		}
	}
}
