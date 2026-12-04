using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.Ifeo;

public sealed partial class IfeoPage : Page
{
	private readonly IfeoViewModel _ifeoViewModel;

	private bool _isEnabled;



	private bool _isEnabled2;

	public IfeoPage()
	{
		InitializeComponent();
		IReadOnlyListProviderManager2 readOnlyListProvider = new IReadOnlyListProviderManager2(new ReadOnlyListHandler());
		base.DataContext = (_ifeoViewModel = new IfeoViewModel(readOnlyListProvider));
	}

	private async void OnLoaded(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!_isEnabled)
			{
				_isEnabled = true;
				await _ifeoViewModel.UpdateAsync3();
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[IFEOPage] Page_Loaded failed during initialization", exception);
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		if (AppSettings.Stored.GetDoNotShowIFEOFirstPage().GetValueOrDefault())
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<IFEOFirstPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
		else
		{
			BoosterX.Core.NavigationService.GetInstance().Navigate<AppfeaturesPage>(BoosterX.Core.NavigationService.GetInstance().GetFrame(), flag: false);
		}
	}

}
