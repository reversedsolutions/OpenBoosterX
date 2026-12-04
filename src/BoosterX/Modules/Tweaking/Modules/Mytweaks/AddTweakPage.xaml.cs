using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainWindow;
using Microsoft.Win32;

namespace BoosterX.Modules.Tweaking.Modules.Mytweaks;

public sealed partial class AddTweakPage : Page
{
	private ChatSessionService _chatSessionService;

	private string _text = string.Empty;
















	private bool _isEnabled;

	public AddTweakPage()
	{
		InitializeComponent();
		FinalTweak.Opacity = 0.0;
		Animation.Opacity = 0.0;
		AIError.Opacity = 0.0;
		AI.Opacity = 0.0;
		FirstPage.Opacity = 0.0;
		FinalTweak.Visibility = Visibility.Collapsed;
		Animation.Visibility = Visibility.Collapsed;
		AIError.Visibility = Visibility.Collapsed;
		AI.Visibility = Visibility.Collapsed;
		FirstPage.Visibility = Visibility.Collapsed;
		UpdateUi(FirstPage);
	}

	public void UpdateUi(UIElement element)
	{
		base.Dispatcher.Invoke(async delegate
		{
			await VisualUtils.GoDarkCollapsed(FinalTweak);
			await VisualUtils.GoDarkCollapsed(AI);
			await VisualUtils.GoDarkCollapsed(AIError);
			await VisualUtils.GoDarkCollapsed(Animation);
			await VisualUtils.GoDarkCollapsed(FirstPage);
			if (element == AIError)
			{
				VisualUtils.GoVisibleVisNoWait(AI);
				VisualUtils.GoVisibleVisNoWait(AIError);
			}
			else if (element == Animation)
			{
				VisualUtils.GoVisibleVisNoWait(AI);
				VisualUtils.GoVisibleVisNoWait(Animation);
			}
			else
			{
				VisualUtils.GoVisibleVisNoWait(element);
			}
		});
	}

	private void OnDrop(object sender, DragEventArgs e)
	{
		if (!LicenseStateStore.IsProActive())
		{
			VisualUtils.TextChange(StatusForDrop, LocalizationService.GetString("prorequired"), VisualUtils.redColor);
		}
		else if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
			RunAction(File.ReadAllText(array[0]));
		}
	}

	private void OnMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (!LicenseStateStore.IsProActive())
		{
			VisualUtils.TextChange(StatusForDrop, LocalizationService.GetString("prorequired"), VisualUtils.redColor);
			return;
		}
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "All files (*.*)|*.*",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
			Title = LocalizationService.GetString("ChooseFile")
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			RunAction(File.ReadAllText(openFileDialog.FileName));
		}
	}

	private void RunAction(string value)
	{
		UpdateStatusTextAsync(value).ApplyTask(flag: false);
	}

	private async Task UpdateStatusTextAsync(string value)
	{
		try
		{
			if (value.IsNullOrEmptyOrLiteralNull() || value.Length < 5)
			{
				VisualUtils.TextChange(StatusForDrop, LocalizationService.GetString("EmptyFile"), VisualUtils.redColor);
				await Task.Delay(1500);
				VisualUtils.TextChange(StatusForDrop, string.Empty);
				return;
			}
			UpdateUi(Animation);
			if (!(await DeserializeJsonAsync(value)))
			{
				VisualUtils.TextChange(AIErrorText, LocalizationService.GetString("CannotGenerateTweakTryAgain"), VisualUtils.redColor);
				UpdateUi(AIError);
			}
			else
			{
				UpdateUi(FinalTweak);
			}
		}
		catch
		{
			VisualUtils.TextChange(AIErrorText, LocalizationService.GetString("CannotGenerateTweakTryAgain"), VisualUtils.redColor);
			UpdateUi(AIError);
		}
	}

	private void OnClick(object sender, RoutedEventArgs e)
	{
		AppSettings.Stored.SetIsAIonGEN(true);
		((BoosterX.Modules.MainWindow.MainWindow)Window.GetWindow(this)).AIHelper.IsChecked = true;
	}

	private async void GenerateTweakButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			if (!LicenseStateStore.IsProActive())
			{
				VisualUtils.TextChange(StatusForDrop, LocalizationService.GetString("prorequired"), VisualUtils.redColor);
			}
			else if (!GenerateTweakTB.Text.IsNullOrEmptyOrLiteralNull())
			{
				GenerateTweakButton.IsEnabled = false;
				UpdateUi(Animation);
				if (!(await DeserializeJsonAsync(GenerateTweakTB.Text)))
				{
					VisualUtils.TextChange(AIErrorText, LocalizationService.GetString("CannotGenerateTweakTryAgain"), VisualUtils.redColor);
					UpdateUi(AIError);
				}
				else
				{
					UpdateUi(FinalTweak);
					GenerateTweakButton.IsEnabled = true;
				}
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[AddTweakPage] GenerateTweakButton_Click failed during tweak generation", exception);
		}
	}

	private async Task<bool> DeserializeJsonAsync(string value)
	{
		_text = value;
		_chatSessionService = null;
		_chatSessionService = await ChatSessionServiceHelper.CreateChatSessionServiceAsync2();
		string @string = LocalizationService.GetString("JsonGenPromt1");
		@string += LocalizationService.GetString("JsonGenPromt2");
		@string += LocalizationService.GetString("JsonGenPromt3");
		@string += LocalizationService.GetString("JsonGenPromt4");
		@string += LocalizationService.GetString("JsonGenPromt5");
		_chatSessionService.AddEntry(@string);
		_chatSessionService.RunActionString(value, Array.Empty<ByteEntry>());
		string text = string.Empty;
		List<IsEditableDto> list = null;
		bool flag = false;
		int num = 0;
		do
		{
			if (!flag)
			{
				try
				{
					text = await _chatSessionService.FormatTextAsync(default(CancellationToken));
					if (text.IsNullOrEmptyOrLiteralNull())
					{
						return false;
					}
					string value2 = CoreController21.IsWhitespace(FormatText(text));
					list = JsonConvert.DeserializeObject<List<IsEditableDto>>(value2);
					flag = true;
				}
				catch
				{
					if (list == null)
					{
						_chatSessionService.RunActionString("Fix this json without saying anything\n" + text, Array.Empty<ByteEntry>());
					}
				}
				if (list != null && list.Any((IsEditableDto isEditableDto15) => !isEditableDto15.Validate2()) && list.Any((IsEditableDto isEditableDto16) => !isEditableDto16.Validate()))
				{
					flag = false;
					_chatSessionService.RunActionString(LocalizationService.GetString("AskAIForAddArgs"), Array.Empty<ByteEntry>());
				}
				continue;
			}
			foreach (IsEditableDto item in list)
			{
				NameBModel nameBModel = new NameBModel(item, null, flag2: true)
				{
					ShowDescription = true,
					ShowTweaks = true,
					IsEditable = true,
					ApplyVisibility = Visibility.Visible,
					AddVisibility = Visibility.Visible
				};
				base.Dispatcher.Invoke(delegate
				{
					Tweaks.Items.Clear();
					Tweaks.Items.Add(nameBModel);
					Tweaks.Items.Refresh();
				});
			}
			return base.Dispatcher.Invoke((Func<bool>)Validate);
		}
		while (num++ <= 6);
		return false;
	}

	private async void TryAgainButton_Click(object sender, RoutedEventArgs e)
	{
		try
		{
			TryAgainButton.IsEnabled = false;
			UpdateUi(Animation);
			if (!(await DeserializeJsonAsync(_text)))
			{
				VisualUtils.TextChange(AIErrorText, LocalizationService.GetString("CannotGenerateTweakTryAgain"), VisualUtils.redColor);
				UpdateUi(AIError);
				TryAgainButton.IsEnabled = true;
			}
			else
			{
				UpdateUi(FinalTweak);
				TryAgainButton.IsEnabled = true;
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[AddTweakPage] TryAgainButton_Click failed during custom tweak retry operation", exception);
		}
	}

	private void BackButton_Click(object sender, RoutedEventArgs e)
	{
		UpdateUi(FirstPage);
	}

	private string FormatText(string value)
	{
		string text = value;
		string[] array = value.Split(new string[1] { "```" }, StringSplitOptions.None);
		if (array.Length >= 2)
		{
			text = array[1].Trim();
		}
		int num = text.IndexOf('[');
		if (num != -1)
		{
			text = text.Substring(num);
		}
		return text;
	}

	private void GenerateTweakTB_GotFocus(object sender, RoutedEventArgs e)
	{
		if (GenerateTweakTB.Text == LocalizationService.GetString("EnterTweakFileForAIDesc"))
		{
			GenerateTweakTB.Text = string.Empty;
		}
	}

	private void GenerateTweakTB_LostFocus(object sender, RoutedEventArgs e)
	{
		if (GenerateTweakTB.Text.IsNullOrEmptyOrLiteralNull())
		{
			GenerateTweakTB.Text = LocalizationService.GetString("EnterTweakFileForAIDesc");
		}
	}

	private void ManualAddTweakButton_Click(object sender, RoutedEventArgs e)
	{
		if (!LicenseStateStore.IsProActive())
		{
			VisualUtils.TextChange(ManualAddStatus, LocalizationService.GetString("prorequired"), VisualUtils.redColor);
			return;
		}
		UpdateUi(FinalTweak);
		IsEditableDto isEditableDto = new IsEditableDto
		{
			IsEditable = true,
			Name = LocalizationService.GetString("EnterName"),
			Description = LocalizationService.GetString("EnterDesc"),
			IconPath = "EmoticonCool",
			Arguments = new List<string> { "VISIBLETWEAKS" },
			Type = "DOUBLE",
			Tweaks = new List<TweakTypeDto>
			{
				new TweakTypeDto
				{
					TweakType = "REG",
					Path = LocalizationService.GetString("EnterRegPath"),
					Key = LocalizationService.GetString("EnterRegKey"),
					Values = new List<ValueTypesDto>
					{
						new ValueTypesDto
						{
							ValueTypes = new List<string> { "DEFAULT" },
							Value = LocalizationService.GetString("EnterDefaultRegValue")
						},
						new ValueTypesDto
						{
							ValueTypes = new List<string> { "BEST" },
							Value = LocalizationService.GetString("EnterBestRegValue")
						}
					}
				}
			}
		};
		NameBModel nameBModel = new NameBModel(isEditableDto, null, flag2: true)
		{
			ShowDescription = true,
			ShowTweaks = true,
			IsEditable = true,
			ApplyVisibility = Visibility.Visible,
			AddVisibility = Visibility.Visible
		};
		base.Dispatcher.Invoke(delegate
		{
			Tweaks.Items.Clear();
			Tweaks.Items.Add(nameBModel);
			Tweaks.Items.Refresh();
			nameBModel.OnEdit = true;
			nameBModel.RunAction2();
		});
	}

	private bool Validate()
	{
		if (Tweaks.Items.Count > 0)
		{
			return true;
		}
		return false;
	}
}
