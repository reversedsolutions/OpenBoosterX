using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media.Animation;
using BoosterX.Core;

namespace BoosterX.Modules.MainPage.UserControls.Suggestedfixes;

public sealed partial class SuggestedfixesUc : UserControl
{
	private readonly SuggestedFixesService2 _suggestedFixesService2 = new SuggestedFixesService2();

	private int _number;

	private bool _isEnabled;

	public SuggestedfixesUc()
	{
		InitializeComponent();
		base.DataContext = _suggestedFixesService2;
		base.Loaded += OnRoutedEvent;
		base.Unloaded += OnRoutedEvent2;
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		SuggestedFixesHelper.Unsubscribe(UpdateUi);
		SuggestedFixesHelper.Subscribe(UpdateUi);
		RunAction();
	}

	private void OnRoutedEvent2(object sender, RoutedEventArgs e)
	{
		SuggestedFixesHelper.Unsubscribe(UpdateUi);
	}

	private void UpdateUi(object sender, EventArgs e)
	{
		if (!base.Dispatcher.CheckAccess())
		{
			base.Dispatcher.Invoke(RunAction);
		}
		else
		{
			RunAction();
		}
	}

	private void RunAction()
	{
		IssuesRecord issuesRecord = SuggestedFixesHelper.GetIssuesRecord();
		_suggestedFixesService2.ResetState(issuesRecord);
		if (!issuesRecord.GetFlag())
		{
			BeginAnimation(UIElement.OpacityProperty, null);
			base.Opacity = 1.0;
			return;
		}
		int number = issuesRecord.GetNumber();
		if (_number != number)
		{
			_number = number;
			AnimateLayoutAsync(number).ApplyTask(flag: false);
		}
	}

	private async Task AnimateLayoutAsync(int value)
	{
		BeginAnimation(UIElement.OpacityProperty, null);
		base.Opacity = 1.0;
		await Task.Delay(1200);
		IssuesRecord issuesRecord = SuggestedFixesHelper.GetIssuesRecord();
		if (issuesRecord.GetFlag() && issuesRecord.GetNumber() == value)
		{
			BeginAnimation(UIElement.OpacityProperty, new DoubleAnimation
			{
				To = 0.0,
				Duration = TimeSpan.FromMilliseconds(350.0)
			});
		}
	}

}
