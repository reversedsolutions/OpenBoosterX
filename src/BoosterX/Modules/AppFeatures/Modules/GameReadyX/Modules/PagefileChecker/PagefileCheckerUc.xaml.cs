using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.GameReadyX.Modules.PagefileChecker;

public sealed partial class PagefileCheckerUc : UserControl, IBoosterXService2
{
	private bool _flag;

	private bool _isEnabled;

	public PagefileCheckerUc()
	{
		InitializeComponent();
		base.Loaded += OnRoutedEvent;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Validate()
	{
		return _flag;
	}

	bool IBoosterXService2.Validate()
	{

		return this.Validate();
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	private async void RunAction()
	{
		if (!(base.DataContext is CurrentPFModel currentPFModel2))
		{
			CurrentPFModel currentPFModel = new CurrentPFModel(this);
			base.DataContext = currentPFModel;
			SetFlag(currentPFModel.HasProblem);
			INotifyPropertyChanged notifyPropertyChanged = currentPFModel;
			if (notifyPropertyChanged != null)
			{
				notifyPropertyChanged.PropertyChanged += delegate(object value2, PropertyChangedEventArgs e2P1)
				{
					if (e2P1.PropertyName == "HasProblem")
					{
						SetFlag(currentPFModel.HasProblem);
					}
				};
			}
			await currentPFModel.RefreshAsync();
		}
		else
		{
			await currentPFModel2.RefreshAsync();
		}
	}

	private void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		RunAction();
	}
}
