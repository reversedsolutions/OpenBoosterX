using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Modules.Common.JsonTweak.UserControls;

public sealed partial class MaintweakUc : UserControl
{












	private bool _isEnabled;

	public MaintweakUc()
	{
		InitializeComponent();
	}

	private void OnPreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !Regex.IsMatch(e.Text, "\\A\\b[0-9a-fA-F]{1,8}\\b\\Z");
	}

	private async void ApplyButton_Click(object sender, RoutedEventArgs e)
	{
		StatusText.Visibility = Visibility.Visible;
		VisualUtils.TextChange(StatusText, LocalizationService.GetString("Applying"), VisualUtils.mainColor2);
		BackEndService.IsEnabled24 = true;
		BackEndService.RunAction7();
		while (BackEndService.Text != "FINISHED")
		{
			await Task.Delay(10);
		}
		BackEndService.IsEnabled24 = false;
		BackEndService.Text = string.Empty;
		await Task.Delay(1000);
		VisualUtils.TextChange(StatusText, LocalizationService.GetString("Done"), VisualUtils.mainColor);
		await Task.Delay(1000);
		VisualUtils.TextChange(StatusText, string.Empty, VisualUtils.mainColor);
		StatusText.Visibility = Visibility.Collapsed;
		await ((sender as Button).DataContext as NameBModel).UpdateAsyncBoolean(enabled: false);
	}

	private async void AddButton_Click(object sender, RoutedEventArgs e)
	{
		AddButton.IsEnabled = false;
		StatusText2.Visibility = Visibility.Visible;
		VisualUtils.TextChange(StatusText2, LocalizationService.GetString("Adding"), VisualUtils.mainColor2);
		string text = await MyTweaksControllerService.FormatTextAsync(((sender as Button).DataContext as NameBModel).GetIsEditableDto());
		VisualUtils.TextChange(StatusText2, text, (text == LocalizationService.GetString("success")) ? VisualUtils.mainColor : VisualUtils.redColor);
		await Task.Delay(1000);
		VisualUtils.TextChange(StatusText2, string.Empty, VisualUtils.mainColor);
		StatusText2.Visibility = Visibility.Collapsed;
		AddButton.IsEnabled = true;
	}

	private async void SaveButton_Click(object sender, RoutedEventArgs e)
	{
		if (sender is Button button)
		{
			button.IsEnabled = false;
			VisualUtils.TextChange(StatusText, LocalizationService.GetString("Saving"), VisualUtils.mainColor2);
			NameBModel nameBModel = button.DataContext as NameBModel;
			nameBModel.ResetState();
			string text = await MyTweaksControllerService.FormatTextAsyncIsEditableDto(nameBModel.GetIsEditableDto());
			VisualUtils.TextChange(StatusText, text, (text == LocalizationService.GetString("success")) ? VisualUtils.mainColor : VisualUtils.redColor);
			await Task.Delay(1000);
			nameBModel.OnEdit = false;
			VisualUtils.TextChange(StatusText, string.Empty, VisualUtils.mainColor);
			button.IsEnabled = true;
		}
	}

	private async void DeleteButton_Click(object sender, RoutedEventArgs e)
	{
		DeleteButton.IsEnabled = false;
		VisualUtils.TextChange(DeleteStatusText, LocalizationService.GetString("Deleting"), VisualUtils.mainColor2);
		await MyTweaksControllerService.DeletePathAsync(((sender as Button).DataContext as NameBModel).GetIsEditableDto());
		DeleteButton.IsEnabled = true;
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		NameBModel obj = (sender as Button).DataContext as NameBModel;
		obj.ShowChildList = !obj.ShowChildList;
		e.Handled = true;
	}

}
