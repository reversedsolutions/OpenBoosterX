using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;

namespace BoosterX.Modules.ParentalControl;

public sealed partial class ParentalControlPage : Page
{
	private readonly ParentalControlViewModel _parentalControlViewModel;




	private bool _isEnabled;

	public ParentalControlPage()
	{
		InitializeComponent();
		_parentalControlViewModel = new ParentalControlViewModel();
		base.DataContext = _parentalControlViewModel;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		_parentalControlViewModel.SetStatus(CoreUtility15.GetParentalControlOption());
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		_parentalControlViewModel.BackCommand.Execute(null);
	}

	private void FirstPinBox_PasswordChanged(object sender, RoutedEventArgs e)
	{
		if (base.DataContext is ParentalControlViewModel parentalControlViewModel)
		{
			parentalControlViewModel.FirstPin = ((PasswordBox)sender).Password;
		}
	}

	private void SecondPinBox_PasswordChanged(object sender, RoutedEventArgs e)
	{
		if (base.DataContext is ParentalControlViewModel parentalControlViewModel)
		{
			parentalControlViewModel.SecondPin = ((PasswordBox)sender).Password;
		}
	}

	private void FirstPinBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		string text = e.Text;
		int num = 0;
		while (true)
		{
			if (num < text.Length)
			{
				if (!char.IsDigit(text[num]))
				{
					break;
				}
				num++;
				continue;
			}
			return;
		}
		e.Handled = true;
	}

	private void OnExecutedRouted(object sender, ExecutedRoutedEventArgs e)
	{
		if (e.Command == ApplicationCommands.Paste)
		{
			e.Handled = true;
		}
	}

}
