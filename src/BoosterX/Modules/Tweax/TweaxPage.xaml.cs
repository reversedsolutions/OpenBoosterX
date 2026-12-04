using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Threading;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.MainWindow;
using BoosterX.Modules.Tweax.Windows;
using Microsoft.Win32;

namespace BoosterX.Modules.Tweax;

public sealed partial class TweaxPage : Page
{
	internal sealed class DisplayNameItem
	{
		public string Id { get; set; }

		public string DisplayName { get; set; }
	}

	internal enum Kind
	{

	}

	public new bool IsEnabled;

	private ObservableCollection<ModulesModel> _items = new ObservableCollection<ModulesModel>();

	private readonly ObservableCollection<ConversationIdModel> _chatHistoryItems = new ObservableCollection<ConversationIdModel>();

	private readonly TweaXHistoryService _tweaXHistoryService = new TweaXHistoryService();

	private IReadOnlyList<DisplayNameModel11> _list = Array.Empty<DisplayNameModel11>();

	private ChatSessionServiceManager _chatSessionServiceManager;

	private VersionModel14 _versionModel14 = new VersionModel14();

	private TitleModel2 _titleModel2;

	private bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private string _text = string.Empty;

	private ByteEntry _byteEntry;

	private CancellationTokenSource _cts;

	private readonly StringBuilder _builder = new StringBuilder();

	private readonly DispatcherTimer _timer;

	private ModulesModel _modulesModel;

	private bool _isEnabled4;

	private bool _isEnabled5;

	public ObservableCollection<ConversationIdModel> ChatHistoryItems => _chatHistoryItems;

	public TweaxPage()
	{
		InitializeComponent();
		_timer = new DispatcherTimer(DispatcherPriority.Send, base.Dispatcher)
		{
			Interval = TimeSpan.FromMilliseconds(48.0)
		};
		_timer.Tick += OnTick;
		ChatItems.ItemsSource = _items;
		base.Loaded += OnRoutedEvent;
	}

	private void RunAction()
	{
		_isEnabled3 = true;
		try
		{
			_isEnabled = AppSettings.Stored.GetIsAIonGEN().GetValueOrDefault();
			ModeCB.SelectedIndex = (_isEnabled ? 1 : 0);
			bool flag = ValidateString(AppSettings.Stored.GetTweaXModelId(), Convert.ToInt32(AppSettings.Stored.GetTweaXModel().GetValueOrDefault()));
			DisplayNameModel11 displayNameModel = ResolveDisplayNameModel11(AppSettings.Stored.GetTweaXModelId(), Convert.ToInt32(AppSettings.Stored.GetTweaXModel().GetValueOrDefault()));
			ApplyDisplayNameModel11(displayNameModel);
			RunActionString(flag ? "low" : AppSettings.Stored.GetTweaXReasoningEffort());
			ApplyDisplayNameModel112(displayNameModel);
		}
		finally
		{
			_isEnabled3 = false;
		}
	}

	private async void OnRoutedEvent(object sender, RoutedEventArgs e)
	{
		await UpdateAsync3();
		if (!_isEnabled2)
		{
			RunAction();
		}
		RunAction2();
		if (_isEnabled2)
		{
			return;
		}
		_isEnabled2 = true;
		try
		{
			_versionModel14 = await _tweaXHistoryService.RunSynchronizedAsync(default(CancellationToken));
			VersionModel14 versionModel = _versionModel14;
			if (versionModel.Conversations == null)
			{
				versionModel.Conversations = new List<TitleModel2>();
			}
			bool flag = TweaXHistoryService.Matches(_versionModel14, LocalizationService.GetString);
			foreach (TitleModel2 conversation in _versionModel14.Conversations)
			{
				if (!_list.Any((DisplayNameModel11 displayNameMod33) => displayNameMod33.Id == "elite"))
				{
					flag |= TitleModelHelper.IsValidTitleModel2(conversation);
				}
			}
			if (flag)
			{
				await _tweaXHistoryService.RunSynchronizedAsyncVersionModel14(_versionModel14, default(CancellationToken));
			}
			TitleModel2 titleModel = (_versionModel14.SelectedConversationId.HasValue ? _versionModel14.Conversations.FirstOrDefault(IsValidTitleModel2) : null);
			if (titleModel == null)
			{
				titleModel = _versionModel14.Conversations.OrderByDescending(ResolveDateTime).FirstOrDefault();
			}
			if (titleModel != null)
			{
				await ResetStateAsyncTitleModel2(titleModel, flag: false);
			}
			else
			{
				await ResetStateAsync2();
			}
		}
		catch (Exception exception)
		{
			AppLogger.LogException(exception, flag: false);
			await ResetStateAsync2();
		}
	}

	private void RunAction2()
	{
		Window window = Window.GetWindow(this);
		Window window2 = BoosterX.Core.NavigationService.GetInstance().UpdateUi(typeof(CustomWindow));
		if (window?.GetType() == typeof(BoosterX.Modules.MainWindow.MainWindow) && window2 != null)
		{
			IsEnabled = false;
			window2.Close();
		}
		OpenInNewWindowButton.Visibility = (IsEnabled ? Visibility.Collapsed : Visibility.Visible);
	}

	private void lll_GotFocus(object sender, RoutedEventArgs e)
	{
		lll.Text = string.Empty;
		lll.Foreground = VisualUtils.lilWhiteColor;
	}

	private void lll_LostFocus(object sender, RoutedEventArgs e)
	{
		if (string.IsNullOrEmpty(lll.Text))
		{
			lll.Text = Application.Current.FindResource("AskSomething") as string;
			lll.Foreground = VisualUtils.mainColor3;
		}
	}

	private void lll_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		if (sender is TextBox textBox)
		{
			textBox.SelectAll();
		}
	}

	private ModulesModel ResolveModulesModel(bool enabled)
	{
		string text = (enabled ? (LocalizationService.GetString("TweaXHasBeenReloaded") + "\n\n") : string.Empty);
		text += (_isEnabled ? LocalizationService.GetString("AiGenFirstWords") : LocalizationService.GetString("AiAssistantFirstWords"));
		return new ModulesModel
		{
			IsUser = false,
			Message = text,
			IsSystemMessage = true
		};
	}

	private async void SendButton_Click(object sender, RoutedEventArgs e)
	{
		if (_chatSessionServiceManager == null || _titleModel2 == null)
		{
			return;
		}
		DisplayNameModel11 displayNameModel = GetDisplayNameModel11();
		if (displayNameModel == null || !displayNameModel.Enabled)
		{
			_items.Add(new ModulesModel
			{
				IsUser = false,
				IsSystemMessage = true,
				Message = LocalizationService.GetString("TweaXModelUnavailable")
			});
			ScrollViewerMain.ScrollToEnd();
		}
		else if (Validate())
		{
			AddEntry();
			await UpdateAsyncBoolean(enabled: true);
		}
		else
		{
			if (!TryGetValue(out var value))
			{
				return;
			}
			CancellationToken cancellationToken = CancelOperation();
			SendButton.IsEnabled = false;
			AddEntryString(value);
			ModulesModel modulesModel = GetModulesModel();
			Guid id = _titleModel2.Id;
			ScrollViewerMain.ScrollToEnd();
			Kind kind = ((!_isEnabled) ? (await ResolveKindAsync(value, modulesModel, cancellationToken)) : (await DeserializeJsonAsync(value, modulesModel, cancellationToken)));
			Kind kind2 = kind;
			if (_titleModel2 != null && !(_titleModel2.Id != id))
			{
				switch (kind2)
				{
				case (Kind)0:
					await ApplyModulesModelAsync(modulesModel, flag: true, flag2: true);
					break;
				case (Kind)1:
					await ApplyModulesModelAsync(modulesModel, flag: false, flag2: false);
					break;
				case (Kind)2:
					await ApplyModulesModelAsyncModulesModel(modulesModel);
					break;
				}
			}
		}
	}

	private bool Validate()
	{
		if (!LicenseStateStore.IsProActive())
		{
			if (ModeCB.SelectedIndex != 1)
			{
				return (ModelCB.SelectedItem as DisplayNameModel11)?.RequiresPro ?? false;
			}
			return true;
		}
		return false;
	}

	private void AddEntry()
	{
		_items.Add(new ModulesModel
		{
			IsUser = false,
			Message = LocalizationService.GetString("EliteAndGenOnlyPro2"),
			IsSystemMessage = true
		});
		lll.Text = string.Empty;
		RunAction3();
		ScrollViewerMain.ScrollToEnd();
	}

	private bool TryGetValue(out string value)
	{
		string @string = LocalizationService.GetString("AskSomething");
		value = lll.Text;
		bool flag = TempImage.Source != null;
		if (value == @string && !flag)
		{
			value = string.Empty;
			return false;
		}
		if ((value == @string || string.IsNullOrWhiteSpace(value)) && flag)
		{
			value = LocalizationService.GetString("Image");
		}
		if (string.IsNullOrEmpty(_text))
		{
			_text = value;
			lll.Text = string.Empty;
		}
		if (string.IsNullOrEmpty(_text) && !flag)
		{
			value = string.Empty;
			return false;
		}
		value = _text;
		return true;
	}

	private CancellationToken CancelOperation()
	{
		_cts?.Cancel();
		_cts = new CancellationTokenSource();
		return _cts.Token;
	}

	private void AddEntryString(string value)
	{
		ModulesModel modulesModel = new ModulesModel
		{
			IsUser = true,
			Message = value
		};
		if (TempImage.Source is BitmapImage messageImage)
		{
			modulesModel.MessageImage = messageImage;
			modulesModel.HasMessageImage = Visibility.Visible;
			RunAction3();
		}
		_items.Add(modulesModel);
		ScrollViewerMain.ScrollToEnd();
	}

	private ModulesModel GetModulesModel()
	{
		ModulesModel modulesModel = new ModulesModel();
		modulesModel.IsUser = false;
		modulesModel.Message = string.Empty;
		modulesModel.IsAwaitingResponse = true;
		modulesModel.SetAction(CancelOperation2);
		ModulesModel modulesModel2 = modulesModel;
		if (_items.LastOrDefault()?.Message != string.Empty)
		{
			_items.Add(modulesModel2);
		}
		else if (_items.Count > 0)
		{
			modulesModel2 = _items.Last();
		}
		else
		{
			_items.Add(modulesModel2);
		}
		return modulesModel2;
	}

	private void ApplyModulesModel(ModulesModel modulesModel)
	{
		ResetState();
		_modulesModel = modulesModel;
	}

	private void BuildText(ModulesModel modulesModel, string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			if (_modulesModel != modulesModel)
			{
				ApplyModulesModel(modulesModel);
			}
			_builder.Append(text);
			if (!_timer.IsEnabled)
			{
				_timer.Start();
			}
		}
	}

	private void ApplyModulesModel2(ModulesModel modulesModel, string text)
	{
		if (!string.IsNullOrEmpty(text))
		{
			modulesModel.Reasoning += text;
			modulesModel.IsAwaitingResponse = false;
			modulesModel.IsReasoningActive = true;
			modulesModel.IsReasoningExpanded = true;
			ScrollViewerMain.ScrollToEnd();
		}
	}

	private void OnTick(object sender, EventArgs e)
	{
		ResetState();
	}

	private void ResetState()
	{
		_timer?.Stop();
		if (_modulesModel != null && _builder.Length != 0)
		{
			_modulesModel.Message += _builder.ToString();
			_builder.Clear();
			ScrollViewerMain.ScrollToEnd();
		}
	}

	private async Task<Kind> DeserializeJsonAsync(string value, ModulesModel modulesModel, CancellationToken cancellationToken)
	{
		StringBuilder builder = new StringBuilder();
		StringBuilder builder2 = new StringBuilder();
		bool isEnabled = false;
		try
		{
			_chatSessionServiceManager.RunAction6(value, null);
			await UpdateAsyncBoolean(enabled: true);
			if (!(await _chatSessionServiceManager.IsValidTypeItemAsync(delegate(CancellationTokenHandler.TypeItem typeItem20)
			{
				UpdateUi(delegate
				{
					if (!cancellationToken.IsCancellationRequested)
					{
						if (typeItem20.IsReasoning)
						{
							ApplyModulesModel2(modulesModel, typeItem20.Content);
						}
						else if (typeItem20.IsContent)
						{
							modulesModel.IsReasoningActive = false;
							modulesModel.IsReasoningExpanded = false;
							BuildTextModulesModel(modulesModel, typeItem20.Content, ref isEnabled, builder, builder2);
						}
					}
				});
			}, cancellationToken)))
			{
				string text = _chatSessionServiceManager.GetText4();
				modulesModel.Message = (string.IsNullOrWhiteSpace(text) ? LocalizationService.GetString("AIHelperError") : text);
				return (Kind)1;
			}
			if (!isEnabled && builder2.Length > 0)
			{
				modulesModel.Message += builder2.ToString();
				builder2.Clear();
			}
		}
		catch (OperationCanceledException)
		{
			ResetState();
			return (Kind)2;
		}
		catch
		{
			ResetState();
			modulesModel.Message = LocalizationService.GetString("AIHelperError") + "\nhttps://status.boosterx.org";
			return (Kind)1;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return (Kind)2;
		}
		_text = string.Empty;
		string value2 = CoreController21.IsWhitespace(FormatText(builder.ToString()));
		List<IsEditableDto> list;
		try
		{
			list = JsonConvert.DeserializeObject<List<IsEditableDto>>(value2);
		}
		catch
		{
			return (Kind)0;
		}
		if (list != null)
		{
			if (list.Any((IsEditableDto isEditableDto34) => !isEditableDto34.Validate2()) && list.Any((IsEditableDto isEditableDto35) => !isEditableDto35.Validate()))
			{
				string value3 = await FormatTextAsync(cancellationToken);
				if (!string.IsNullOrEmpty(value3))
				{
					value2 = CoreController21.IsWhitespace(FormatText(value3));
					try
					{
						list = JsonConvert.DeserializeObject<List<IsEditableDto>>(value2);
					}
					catch
					{
						list = null;
					}
				}
			}
			if (list != null)
			{
				AddEntryModulesModel(modulesModel, list);
			}
		}
		return (Kind)0;
	}

	private void BuildTextModulesModel(ModulesModel modulesModel, string text, ref bool flag2, StringBuilder builder, StringBuilder builder2)
	{
		builder.Append(text);
		if (flag2)
		{
			return;
		}
		builder2.Append(text);
		string text2 = builder2.ToString();
		int num = CalculateValue(text2);
		if (num >= 0)
		{
			if (num > 0)
			{
				modulesModel.Message += text2.Substring(0, num);
			}
			flag2 = true;
			modulesModel.IsGenerating = true;
			builder2.Clear();
		}
		else
		{
			int num2 = builder2.Length - 2;
			if (num2 > 0)
			{
				modulesModel.Message += builder2.ToString(0, num2);
				builder2.Remove(0, num2);
			}
		}
	}

	private static int CalculateValue(string value)
	{
		int num = value.IndexOf("|||", StringComparison.Ordinal);
		int num2 = value.IndexOf("```", StringComparison.Ordinal);
		if (num < 0)
		{
			return num2;
		}
		if (num2 < 0)
		{
			return num;
		}
		return Math.Min(num, num2);
	}

	private async Task<string> FormatTextAsync(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return string.Empty;
		}
		string @string = LocalizationService.GetString("AskAIForAddArgs");
		try
		{
			_chatSessionServiceManager.RunAction6(@string, null);
			return await _chatSessionServiceManager.FormatTextAsync(cancellationToken);
		}
		catch
		{
			return string.Empty;
		}
	}

	private void AddEntryModulesModel(ModulesModel modulesModel, IEnumerable<IsEditableDto> items)
	{
		bool flag = false;
		using (IEnumerator<IsEditableDto> enumerator = items.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				NameBModel item = new NameBModel(enumerator.Current, null, flag2: true)
				{
					ShowDescription = true,
					ShowTweaks = true,
					IsEditable = true,
					ApplyVisibility = Visibility.Visible,
					AddVisibility = Visibility.Visible
				};
				modulesModel.Tweaks.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			modulesModel.HasTweak = Visibility.Visible;
		}
	}

	private async Task<Kind> ResolveKindAsync(string value, ModulesModel modulesModel, CancellationToken cancellationToken)
	{
		var target = new
		{
			text = value
		};
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("VectorSearch", target);
		string value2 = (successModel.Success ? ("#" + successModel.Message + "#") : null);
		if (!successModel.Success)
		{
			value2 = "RAG DB Info:\n#" + await ListHandler.FormatTextAsync(value) + "#";
		}
		_chatSessionServiceManager.RunAction4(value2);
		ScrollViewerMain.ScrollToEnd();
		_chatSessionServiceManager.RunAction6("USER MESSAGE:\n" + value, _byteEntry);
		await UpdateAsyncBoolean(enabled: true);
		try
		{
			ApplyModulesModel(modulesModel);
			bool num = await _chatSessionServiceManager.IsValidTypeItemAsync(delegate(CancellationTokenHandler.TypeItem typeItem48)
			{
				UpdateUi(delegate
				{
					if (!cancellationToken.IsCancellationRequested)
					{
						if (typeItem48.IsReasoning)
						{
							ApplyModulesModel2(modulesModel, typeItem48.Content);
						}
						else if (typeItem48.IsContent)
						{
							modulesModel.IsReasoningActive = false;
							modulesModel.IsReasoningExpanded = false;
							BuildText(modulesModel, typeItem48.Content);
						}
					}
				});
			}, cancellationToken);
			ResetState();
			if (!num)
			{
				string text = _chatSessionServiceManager.GetText4();
				modulesModel.Message = (string.IsNullOrWhiteSpace(text) ? LocalizationService.GetString("AIHelperError") : text);
				return (Kind)1;
			}
		}
		catch (OperationCanceledException)
		{
			ResetState();
			return (Kind)2;
		}
		catch
		{
			ResetState();
			modulesModel.Message = LocalizationService.GetString("AIHelperError") + "\nhttps://status.boosterx.org";
			return (Kind)1;
		}
		if (cancellationToken.IsCancellationRequested)
		{
			return (Kind)2;
		}
		_text = string.Empty;
		return (Kind)0;
	}

	private async Task ApplyModulesModelAsync(ModulesModel modulesModel, bool flag, bool flag2)
	{
		ResetState();
		if (flag)
		{
			_text = string.Empty;
		}
		if (flag2)
		{
			_byteEntry = null;
		}
		modulesModel.IsGenerating = false;
		modulesModel.IsReasoningActive = false;
		modulesModel.IsMessageOnWrite = false;
		ScrollViewerMain.ScrollToEnd();
		SendButton.IsEnabled = true;
		await UpdateAsyncBoolean(enabled: true);
	}

	private async Task ApplyModulesModelAsyncModulesModel(ModulesModel modulesModel)
	{
		ResetState();
		modulesModel.IsMessageOnWrite = false;
		modulesModel.IsGenerating = false;
		modulesModel.IsReasoningActive = false;
		ScrollViewerMain.ScrollToEnd();
		SendButton.IsEnabled = true;
		await UpdateAsyncBoolean(enabled: false);
	}

	private void UpdateUi(Action callback)
	{
		if (base.Dispatcher.CheckAccess())
		{
			callback();
		}
		else
		{
			base.Dispatcher.Invoke(callback);
		}
	}

	private async Task UpdateAsync()
	{
		_chatSessionServiceManager = null;
		_chatSessionServiceManager = await ChatSessionServiceManager.GetChatSessionServiceManagerAsync();
		_chatSessionServiceManager.RunActionString(_titleModel2?.ModelId ?? GetDisplayNameModel11()?.Id ?? string.Empty);
		_chatSessionServiceManager.RunAction(_titleModel2?.ModelIndex ?? CalculateValueString(GetDisplayNameModel11()?.Id));
		_chatSessionServiceManager.RunAction3(_titleModel2?.ReasoningEffort ?? GetText2());
		_chatSessionServiceManager.RunAction2((_titleModel2?.IsCreationMode ?? false) ? "creation" : "assistant");
		_chatSessionServiceManager.ApplyRoleModel2(GetRoleModel());
	}

	private string GetText()
	{
		return LocalizationService.GetString("TweaXGenerationPromtNew") + LocalizationService.GetString("TweaXGenerationPromtNew2") + LocalizationService.GetString("TweaXGenerationPromtNew3");
	}

	private List<RoleModel> GetRoleModel()
	{
		List<RoleModel> list = new List<RoleModel>();
		TitleModel2 titleModel = _titleModel2;
		if (titleModel != null && titleModel.IsCreationMode)
		{
			list.Add(new RoleModel
			{
				Role = "system",
				Content = GetText()
			});
		}
		else
		{
			list.Add(new RoleModel
			{
				Role = "system",
				Content = LocalizationService.GetString("ChatGPTBase")
			});
			for (int i = 1; i <= 4; i++)
			{
				list.Add(new RoleModel
				{
					Role = "user",
					Content = LocalizationService.GetString($"AppendUserInput{i}")
				});
				list.Add(new RoleModel
				{
					Role = "assistant",
					Content = LocalizationService.GetString($"ExampleChatbotOutput{i}")
				});
			}
		}
		return list;
	}

	private async Task UpdateAsync2()
	{
		await UpdateAsync();
		_chatSessionServiceManager.ApplyRoleModel(_titleModel2.Transcript);
	}

	private async void NewChatButton_Click(object sender, RoutedEventArgs e)
	{
		CancelOperation2();
		await UpdateAsyncBoolean(enabled: false);
		await ResetStateAsync2();
	}

	private void OpenInNewWindowButton_Click(object sender, RoutedEventArgs e)
	{
		IsEnabled = true;
		((BoosterX.Modules.MainWindow.MainWindow)Window.GetWindow(this)).HomeButton.IsChecked = true;
		BoosterX.Core.NavigationService.GetInstance().RunAction3();
	}

	private void lll_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (e.Key == Key.Return && Keyboard.Modifiers == ModifierKeys.Shift)
		{
			if (sender is TextBox textBox)
			{
				int caretIndex = textBox.CaretIndex;
				textBox.Text = textBox.Text.Insert(caretIndex, Environment.NewLine);
				textBox.CaretIndex = caretIndex + Environment.NewLine.Length;
			}
			e.Handled = true;
			return;
		}
		if (e.Key == Key.Return && SendButton.IsEnabled)
		{
			SendButton_Click(sender, e);
		}
		if (e.Key != Key.V || Keyboard.Modifiers != ModifierKeys.Control || !Clipboard.ContainsImage())
		{
			return;
		}
		BitmapSource image = Clipboard.GetImage();
		if (image != null)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
				pngBitmapEncoder.Frames.Add(BitmapFrame.Create(image));
				pngBitmapEncoder.Save(memoryStream);
				byte[] bytes = memoryStream.ToArray();
				CleanupResources(null, bytes);
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
		e.Handled = true;
	}

	private async void ModeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (sender is ComboBox comboBox && comboBox.SelectedIndex >= 0)
		{
			await ResetStateAsync(comboBox.SelectedIndex == 1);
		}
	}

	internal void ApplyModulesModel3(ModulesModel modulesModel)
	{
		if (_items.Count((ModulesModel modulesModel36) => modulesModel36.IsUser) != 0)
		{
			int num = _items.IndexOf(modulesModel);
			if (num > 0)
			{
				lll.Text = _items[num - 1].Message;
				SendButton_Click(null, null);
			}
		}
	}

	public void CancelOperation2()
	{
		ResetState();
		_cts?.Cancel();
	}

	private string FormatText(string value)
	{
		string text = value;
		string[] array = value.Split(new string[1] { "|||" }, StringSplitOptions.None);
		string[] array2 = value.Split(new string[1] { "```" }, StringSplitOptions.None);
		if (array.Length >= 2 || array2.Length >= 2)
		{
			text = ((array.Length >= 2) ? array : array2)[1].Trim();
		}
		try
		{
			int num = text.IndexOf('[');
			if (num != -1)
			{
				text = text.Substring(num);
			}
		}
		catch
		{
		}
		return text;
	}

	private void ImageButton_Click(object sender, RoutedEventArgs e)
	{
		OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "Image Files (*.png;*.jpg)|*.png;*.jpg",
			InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
			Title = LocalizationService.GetString("ChooseFile")
		};
		if (openFileDialog.ShowDialog().GetValueOrDefault())
		{
			CleanupResources(openFileDialog.FileName, null);
		}
	}

	private void OnDrop(object sender, DragEventArgs e)
	{
		if (e.Data.GetDataPresent(DataFormats.FileDrop))
		{
			string[] array = (string[])e.Data.GetData(DataFormats.FileDrop);
			if (array[0].EndsWith(".jpg") || array[0].EndsWith(".jpeg") || array[0].EndsWith(".png"))
			{
				CleanupResources(array[0], null);
			}
		}
	}

	private void RunAction3()
	{
		TempImageGrid.Visibility = Visibility.Collapsed;
		TempImage.Source = null;
	}

	private void CleanupResources(string value, byte[] bytes)
	{
		DisplayNameModel11 displayNameModel = GetDisplayNameModel11();
		if (displayNameModel == null || !displayNameModel.SupportsImages)
		{
			return;
		}
		if (!string.IsNullOrEmpty(value))
		{
			TempImage.Source = null;
			TempImage.Source = new BitmapImage(new Uri(value, UriKind.RelativeOrAbsolute));
			_byteEntry = ByteEntry.ReadFile(value, "image/png");
			TempImageGrid.Visibility = Visibility.Visible;
		}
		else if (bytes != null && bytes.Length > 0)
		{
			TempImage.Source = null;
			BitmapImage bitmapImage = new BitmapImage();
			MemoryStream memoryStream = new MemoryStream(bytes);
			try
			{
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = memoryStream;
				bitmapImage.EndInit();
				TempImage.Source = bitmapImage;
				_byteEntry = ByteEntry.Create(bytes, "image/png");
				TempImageGrid.Visibility = Visibility.Visible;
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
	}

	private void TempImageClearButton_Click(object sender, RoutedEventArgs e)
	{
		RunAction3();
		_byteEntry = null;
	}

	private async void ModelCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_isEnabled3 || GetDisplayNameModel11() == null)
		{
			return;
		}
		if (_titleModel2 != null)
		{
			TitleModel2 titleModel = _titleModel2;
			if (titleModel.ReasoningByModel == null)
			{
				titleModel.ReasoningByModel = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			if (!string.IsNullOrEmpty(_titleModel2.ModelId) && !string.IsNullOrEmpty(_titleModel2.ReasoningEffort))
			{
				_titleModel2.ReasoningByModel[_titleModel2.ModelId] = _titleModel2.ReasoningEffort;
			}
		}
		string value = GetDisplayNameModel11().DefaultReasoningEffort;
		if (_titleModel2?.ReasoningByModel != null && _titleModel2.ReasoningByModel.TryGetValue(GetDisplayNameModel11().Id, out var value2))
		{
			value = value2;
		}
		RunActionString(value);
		ApplyDisplayNameModel112(GetDisplayNameModel11());
		if (!GetDisplayNameModel11().SupportsImages)
		{
			RunAction3();
			_byteEntry = null;
		}
		if (_titleModel2 != null)
		{
			_titleModel2.ModelId = GetDisplayNameModel11().Id;
			_titleModel2.ModelIndex = CalculateValueString(GetDisplayNameModel11().Id);
			_titleModel2.CatalogVersion = 2;
			_titleModel2.ReasoningEffort = GetText2();
			_titleModel2.ReasoningByModel[GetDisplayNameModel11().Id] = GetText2();
			if (_chatSessionServiceManager != null)
			{
				_chatSessionServiceManager.RunActionString(GetDisplayNameModel11().Id);
				_chatSessionServiceManager.RunAction(_titleModel2.ModelIndex);
				_chatSessionServiceManager.RunAction3(GetText2());
			}
			await UpdateAsyncBoolean(enabled: false);
		}
	}

	private string GetText2()
	{
		return (ReasoningCB.SelectedValue as string) ?? string.Empty;
	}

	private void RunActionString(string value)
	{
		bool isEnabled = _isEnabled3;
		_isEnabled3 = true;
		try
		{
			DisplayNameModel11 displayNameModel = GetDisplayNameModel11();
			ReasoningCB.Visibility = ((displayNameModel == null || !displayNameModel.SupportsReasoning) ? Visibility.Collapsed : Visibility.Visible);
			ReasoningCB.ItemsSource = (displayNameModel?.ReasoningLevels ?? Array.Empty<string>()).Select(delegate(string value37)
			{
				DisplayNameItem displayNameItem = new DisplayNameItem
				{
					Id = value37
				};
				DisplayNameItem displayNameItem2 = displayNameItem;
				displayNameItem2.DisplayName = LocalizationService.GetString(value37 switch
				{
					"max" => "TweaXThinkingMax",
					"low" => "TweaXThinkingLow",
					"xhigh" => "TweaXThinkingXHigh",
					"medium" => "TweaXThinkingMedium",
					"minimal" => "TweaXThinkingMinimal",
					"none" => "TweaXThinkingNone",
					_ => "TweaXThinkingHigh",
				});
				return displayNameItem;
			}).ToArray();
			ReasoningCB.SelectedValue = TitleModelHelper.FormatText(displayNameModel, value);
			if (displayNameModel != null && displayNameModel.SupportsReasoning)
			{
				AppSettings.Stored.SetTweaXReasoningEffort(GetText2());
			}
		}
		finally
		{
			_isEnabled3 = isEnabled;
		}
	}

	private async void ReasoningCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (_isEnabled3)
		{
			return;
		}
		DisplayNameModel11 displayNameModel = GetDisplayNameModel11();
		if (displayNameModel == null || !displayNameModel.SupportsReasoning || GetText2().Length == 0)
		{
			return;
		}
		AppSettings.Stored.SetTweaXReasoningEffort(GetText2());
		if (_titleModel2 != null)
		{
			_titleModel2.ReasoningEffort = GetText2();
			TitleModel2 titleModel = _titleModel2;
			if (titleModel.ReasoningByModel == null)
			{
				titleModel.ReasoningByModel = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			}
			_titleModel2.ReasoningByModel[GetDisplayNameModel11().Id] = GetText2();
			if (_chatSessionServiceManager != null)
			{
				_chatSessionServiceManager.RunAction3(GetText2());
			}
			await UpdateAsyncBoolean(enabled: false);
		}
	}

	private async Task ResetStateAsync(bool enabled)
	{
		if (_isEnabled3 || !_isEnabled2)
		{
			return;
		}
		AppSettings.Stored.SetIsAIonGEN(enabled);
		_isEnabled = enabled;
		if (_titleModel2 != null && _titleModel2.IsCreationMode != enabled)
		{
			_titleModel2.IsCreationMode = enabled;
			CancelOperation2();
			if (_titleModel2.Transcript.Any((RoleModel roleModel38) => string.Equals(roleModel38.Role, "user", StringComparison.OrdinalIgnoreCase)))
			{
				await UpdateAsyncBoolean(enabled: false);
				await UpdateAsync2();
			}
			else
			{
				_titleModel2.Transcript.Clear();
				_items.Clear();
				_items.Add(ResolveModulesModel(enabled: false));
				await UpdateAsync();
			}
			await UpdateAsyncBoolean(enabled: false);
		}
	}

	private async Task ResetStateAsync2()
	{
		DisplayNameModel11 displayNameModel = GetDisplayNameModel11() ?? GetDisplayNameModel112();
		_titleModel2 = new TitleModel2
		{
			Title = LocalizationService.GetString("TweaXNewChat"),
			CatalogVersion = 2,
			ModelId = displayNameModel.Id,
			ModelIndex = CalculateValueString(displayNameModel.Id),
			ReasoningEffort = (displayNameModel.SupportsReasoning ? GetText2() : AppSettings.Stored.GetTweaXReasoningEffort()),
			IsCreationMode = _isEnabled,
			LastMessageUtc = DateTime.UtcNow
		};
		VersionModel14 versionModel = _versionModel14;
		if (versionModel.Conversations == null)
		{
			versionModel.Conversations = new List<TitleModel2>();
		}
		_versionModel14.Conversations.Add(_titleModel2);
		_versionModel14.SelectedConversationId = _titleModel2.Id;
		_text = string.Empty;
		_byteEntry = null;
		RunAction3();
		SendButton.IsEnabled = true;
		_items.Clear();
		_items.Add(ResolveModulesModel(enabled: false));
		await UpdateAsync();
		ResetState2();
		await UpdateAsyncBoolean(enabled: false);
	}

	private async Task ResetStateAsyncTitleModel2(TitleModel2 titleModel2, bool flag)
	{
		if (titleModel2 == null)
		{
			throw new ArgumentNullException("conversation");
		}
		CancelOperation2();
		bool flag2 = ValidateString(titleModel2.ModelId, titleModel2.ModelIndex);
		DisplayNameModel11 displayNameModel = ResolveDisplayNameModel11(titleModel2.ModelId, titleModel2.ModelIndex);
		string text = (displayNameModel.SupportsReasoning ? TitleModelHelper.FormatText(displayNameModel, flag2 ? "low" : titleModel2.ReasoningEffort) : titleModel2.ReasoningEffort);
		bool flag3 = !string.Equals(titleModel2.ModelId, displayNameModel.Id, StringComparison.OrdinalIgnoreCase) || titleModel2.ModelIndex != CalculateValueString(displayNameModel.Id) || titleModel2.ReasoningEffort != text;
		titleModel2.CatalogVersion = 2;
		titleModel2.ReasoningEffort = text;
		titleModel2.ModelId = displayNameModel.Id;
		titleModel2.ModelIndex = CalculateValueString(displayNameModel.Id);
		TitleModel2 titleModel3 = titleModel2;
		if (titleModel3.Transcript == null)
		{
			titleModel3.Transcript = new List<RoleModel>();
		}
		titleModel3 = titleModel2;
		if (titleModel3.DisplayMessages == null)
		{
			titleModel3.DisplayMessages = new List<IsUserModel>();
		}
		titleModel2.Title = (string.IsNullOrWhiteSpace(titleModel2.Title) ? LocalizationService.GetString("TweaXNewChat") : titleModel2.Title);
		titleModel2.CreatedUtc = ((titleModel2.CreatedUtc == default(DateTime)) ? DateTime.UtcNow : titleModel2.CreatedUtc);
		titleModel2.UpdatedUtc = ((titleModel2.UpdatedUtc == default(DateTime)) ? titleModel2.CreatedUtc : titleModel2.UpdatedUtc);
		titleModel2.LastMessageUtc = ResolveDateTime(titleModel2);
		_titleModel2 = titleModel2;
		_versionModel14.SelectedConversationId = titleModel2.Id;
		_isEnabled = titleModel2.IsCreationMode;
		_isEnabled3 = true;
		try
		{
			AppSettings.Stored.SetIsAIonGEN(titleModel2.IsCreationMode);
			ApplyDisplayNameModel112(displayNameModel);
			ModeCB.SelectedIndex = (titleModel2.IsCreationMode ? 1 : 0);
			ApplyDisplayNameModel11(displayNameModel);
			RunActionString(titleModel2.ReasoningEffort);
		}
		finally
		{
			_isEnabled3 = false;
		}
		_text = string.Empty;
		_byteEntry = null;
		RunAction3();
		SendButton.IsEnabled = true;
		_items.Clear();
		foreach (IsUserModel displayMessage in titleModel2.DisplayMessages)
		{
			_items.Add(ResolveModulesModelIsUserModel(displayMessage));
		}
		if (_items.Count == 0)
		{
			_items.Add(ResolveModulesModel(enabled: false));
		}
		await UpdateAsync();
		if (titleModel2.Transcript.Count > 0)
		{
			_chatSessionServiceManager.ApplyRoleModel(titleModel2.Transcript);
		}
		ResetState2();
		ScrollViewerMain.ScrollToEnd();
		if (flag || flag3)
		{
			await UpdateAsyncBoolean(enabled: false);
		}
	}

	private async void OnChecked(object sender, RoutedEventArgs e)
	{
		if (_isEnabled4 || !(sender is CheckBox checkBox))
		{
			return;
		}
		object dataContext = checkBox.DataContext;
		ConversationIdModel conversationIdModel = dataContext as ConversationIdModel;
		if (conversationIdModel != null && !(_titleModel2?.Id == conversationIdModel.ConversationId))
		{
			TitleModel2 titleModel268 = _versionModel14.Conversations.FirstOrDefault((TitleModel2 titleModel267) => titleModel267.Id == conversationIdModel.ConversationId);
			if (titleModel268 != null)
			{
				await UpdateAsyncBoolean(enabled: false);
				await ResetStateAsyncTitleModel2(titleModel268, flag: true);
			}
		}
	}

	private void OnUnchecked(object sender, RoutedEventArgs e)
	{
		if (!_isEnabled4 && sender is CheckBox checkBox && checkBox.DataContext is ConversationIdModel conversationIdModel && _titleModel2?.Id == conversationIdModel.ConversationId)
		{
			conversationIdModel.IsSelected = true;
		}
	}

	private async void OnClick(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
		if (!(sender is Button button))
		{
			return;
		}
		object dataContext = button.DataContext;
		ConversationIdModel conversationIdModel = dataContext as ConversationIdModel;
		if (conversationIdModel == null)
		{
			return;
		}
		TitleModel2 titleModel257 = _versionModel14.Conversations.FirstOrDefault((TitleModel2 titleModel256) => titleModel256.Id == conversationIdModel.ConversationId);
		if (titleModel257 == null)
		{
			return;
		}
		Guid id = titleModel257.Id;
		Guid? obj = _titleModel2?.Id;
		bool num = id == obj;
		if (num)
		{
			CancelOperation2();
		}
		_versionModel14.Conversations.Remove(titleModel257);
		if (!num)
		{
			await UpdateAsyncBoolean(enabled: false);
			return;
		}
		TitleModel2 titleModel258 = _versionModel14.Conversations.OrderByDescending(ResolveDateTime).FirstOrDefault();
		if (titleModel258 == null)
		{
			await ResetStateAsync2();
			return;
		}
		await ResetStateAsyncTitleModel2(titleModel258, flag: false);
		await UpdateAsyncBoolean(enabled: false);
	}

	private void ResetState2()
	{
		_isEnabled4 = true;
		try
		{
			_chatHistoryItems.Clear();
			foreach (TitleModel2 item in _versionModel14.Conversations.OrderByDescending(ResolveDateTime))
			{
				ObservableCollection<ConversationIdModel> chatHistoryItems = _chatHistoryItems;
				ConversationIdModel obj = new ConversationIdModel
				{
					ConversationId = item.Id,
					Title = item.Title,
					Date = ResolveDateTime(item).ToLocalTime().ToString("dd.MM.yyyy HH:mm")
				};
				Guid id = item.Id;
				Guid? obj2 = _titleModel2?.Id;
				obj.IsSelected = id == obj2;
				chatHistoryItems.Add(obj);
			}
		}
		finally
		{
			_isEnabled4 = false;
		}
	}

	private async Task UpdateAsyncBoolean(bool enabled)
	{
		if (_titleModel2 == null || _chatSessionServiceManager == null)
		{
			return;
		}
		_titleModel2.Transcript = _chatSessionServiceManager.GetRoleModel();
		_titleModel2.DisplayMessages = _items.Select(ResolveIsUserModel).ToList();
		_titleModel2.Title = FormatTextTitleModel2(_titleModel2);
		if (enabled)
		{
			_titleModel2.LastMessageUtc = DateTime.UtcNow;
			_titleModel2.UpdatedUtc = _titleModel2.LastMessageUtc;
		}
		_versionModel14.SelectedConversationId = _titleModel2.Id;
		ResetState2();
		try
		{
			await _tweaXHistoryService.RunSynchronizedAsyncVersionModel14(_versionModel14, default(CancellationToken));
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweaXHistory] Failed to save chat history.", exception);
		}
	}

	private IsUserModel ResolveIsUserModel(ModulesModel modulesModel)
	{
		return new IsUserModel
		{
			IsUser = modulesModel.IsUser,
			IsSystemMessage = modulesModel.IsSystemMessage,
			Message = (modulesModel.Message ?? string.Empty),
			Reasoning = (modulesModel.Reasoning ?? string.Empty),
			ImageData = FormatTextBitmapImage(modulesModel.MessageImage),
			Tweaks = modulesModel.Tweaks.Select((NameBModel nameBModel39) => nameBModel39.GetIsEditableDto()).ToList()
		};
	}

	private ModulesModel ResolveModulesModelIsUserModel(IsUserModel isUserModel)
	{
		ModulesModel modulesModel = new ModulesModel();
		modulesModel.IsUser = isUserModel.IsUser;
		modulesModel.IsSystemMessage = isUserModel.IsSystemMessage;
		modulesModel.IsMessageOnWrite = false;
		modulesModel.Reasoning = isUserModel.Reasoning ?? string.Empty;
		modulesModel.Message = isUserModel.Message ?? string.Empty;
		modulesModel.IsReasoningExpanded = false;
		modulesModel.SetAction(CancelOperation2);
		ModulesModel modulesModel2 = modulesModel;
		BitmapImage bitmapImage = ResolveBitmapImage(isUserModel.ImageData);
		if (bitmapImage != null)
		{
			modulesModel2.MessageImage = bitmapImage;
			modulesModel2.HasMessageImage = Visibility.Visible;
		}
		List<IsEditableDto> tweaks = isUserModel.Tweaks;
		if (tweaks != null && tweaks.Count > 0)
		{
			AddEntryModulesModel(modulesModel2, isUserModel.Tweaks);
		}
		return modulesModel2;
	}

	private static string FormatTextBitmapImage(BitmapImage bitmapImage)
	{
		if (bitmapImage == null)
		{
			return string.Empty;
		}
		try
		{
			PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
			pngBitmapEncoder.Frames.Add(BitmapFrame.Create(bitmapImage));
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				pngBitmapEncoder.Save(memoryStream);
				return Convert.ToBase64String(memoryStream.ToArray());
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweaXHistory] Failed to serialize a chat image.", exception);
			return string.Empty;
		}
	}

	private static BitmapImage ResolveBitmapImage(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		try
		{
			MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(value));
			try
			{
				BitmapImage bitmapImage = new BitmapImage();
				bitmapImage.BeginInit();
				bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
				bitmapImage.StreamSource = memoryStream;
				bitmapImage.EndInit();
				bitmapImage.Freeze();
				return bitmapImage;
			}
			finally
			{
				((IDisposable)memoryStream).Dispose();
			}
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[TweaXHistory] Failed to restore a chat image.", exception);
			return null;
		}
	}

	private string FormatTextTitleModel2(TitleModel2 titleModel2)
	{
		string text = titleModel2.DisplayMessages.FirstOrDefault((IsUserModel isUserModel40) => isUserModel40.IsUser && !string.IsNullOrWhiteSpace(isUserModel40.Message))?.Message;
		if (string.IsNullOrWhiteSpace(text))
		{
			return LocalizationService.GetString("TweaXNewChat");
		}
		string text2 = string.Join(" ", text.Split(new char[3] { '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries).Select((string value41) => value41.Trim()).Where((string value42) => !string.IsNullOrEmpty(value42)));
		if (text2.Length <= 52)
		{
			return text2;
		}
		return text2.Substring(0, 52) + "...";
	}

	private DisplayNameModel11 GetDisplayNameModel11()
	{
		return ModelCB.SelectedItem as DisplayNameModel11;
	}

	private async Task UpdateAsync3()
	{
		string value = _titleModel2?.ModelId ?? AppSettings.Stored.GetTweaXModelId();
		int count = _titleModel2?.ModelIndex ?? Convert.ToInt32(AppSettings.Stored.GetTweaXModel().GetValueOrDefault());
		_list = await ClientConfigManifestService.GetInstance().GetReadOnlyListAsync();
		DisplayNameModel11 displayNameModel = ResolveDisplayNameModel11(value, count);
		string text = (ValidateString(value, count) ? "low" : (_titleModel2?.ReasoningEffort ?? AppSettings.Stored.GetTweaXReasoningEffort()));
		string text2 = (displayNameModel.SupportsReasoning ? TitleModelHelper.FormatText(displayNameModel, text) : text);
		bool flag = _titleModel2 != null && (!string.Equals(_titleModel2.ModelId, displayNameModel.Id, StringComparison.OrdinalIgnoreCase) || _titleModel2.ModelIndex != CalculateValueString(displayNameModel.Id) || _titleModel2.ReasoningEffort != text2);
		_isEnabled3 = true;
		try
		{
			ModelCB.ItemsSource = _list;
			ApplyDisplayNameModel11(displayNameModel);
			RunActionString(text2);
			if (_titleModel2 != null)
			{
				_titleModel2.ReasoningEffort = text2;
				_titleModel2.ModelId = displayNameModel.Id;
				_titleModel2.ModelIndex = CalculateValueString(displayNameModel.Id);
				ApplyDisplayNameModel112(displayNameModel);
				if (_chatSessionServiceManager != null)
				{
					_chatSessionServiceManager.RunActionString(displayNameModel.Id);
					_chatSessionServiceManager.RunAction(_titleModel2.ModelIndex);
					_chatSessionServiceManager.RunAction3(GetText2());
				}
				if (!displayNameModel.SupportsImages)
				{
					RunAction3();
					_byteEntry = null;
				}
			}
		}
		finally
		{
			_isEnabled3 = false;
		}
		if (flag)
		{
			await UpdateAsyncBoolean(enabled: false);
		}
	}

	private bool ValidateString(string value, int count)
	{
		if (!_list.Any((DisplayNameModel11 displayNameMod60) => string.Equals(displayNameMod60.Id, value, StringComparison.OrdinalIgnoreCase)))
		{
			return TitleModelHelper.Matches(value, count);
		}
		return false;
	}

	private DisplayNameModel11 ResolveDisplayNameModel11(string value, int count)
	{
		DisplayNameModel11 displayNameModel = _list.FirstOrDefault((DisplayNameModel11 displayNameMod64) => string.Equals(displayNameMod64.Id, value, StringComparison.OrdinalIgnoreCase));
		if (displayNameModel != null)
		{
			return displayNameModel;
		}
		if (ValidateString(value, count))
		{
			value = "reasoner";
		}
		if (string.IsNullOrWhiteSpace(value) && count == 0)
		{
			return GetDisplayNameModel112();
		}
		if (string.IsNullOrWhiteSpace(value))
		{
			value = FormatTextInt32(count);
		}
		return _list.FirstOrDefault((DisplayNameModel11 displayNameMod65) => string.Equals(displayNameMod65.Id, value, StringComparison.OrdinalIgnoreCase)) ?? new DisplayNameModel11
		{
			Id = value,
			DisplayName = value,
			Enabled = false
		};
	}

	private DisplayNameModel11 GetDisplayNameModel112()
	{
		return _list.FirstOrDefault((DisplayNameModel11 displayNameMod43) => displayNameMod43.IsDefault && displayNameMod43.Enabled) ?? _list.FirstOrDefault((DisplayNameModel11 displayNameMod44) => displayNameMod44.Enabled) ?? throw new InvalidOperationException("AI model catalog is empty.");
	}

	private void ApplyDisplayNameModel11(DisplayNameModel11 displayNameModel11)
	{
		if (!_list.Contains(displayNameModel11))
		{
			_list = _list.Concat(new DisplayNameModel11[1] { displayNameModel11 }).ToArray();
			ModelCB.ItemsSource = _list;
		}
		ModelCB.SelectedItem = displayNameModel11;
	}

	private static void ApplyDisplayNameModel112(DisplayNameModel11 displayNameModel11)
	{
		AppSettings.Stored.SetTweaXModelId(displayNameModel11.Id);
		AppSettings.Stored.SetTweaXModel(CalculateValueString(displayNameModel11.Id));
	}

	private static string FormatTextInt32(int value)
	{
		return value switch
		{
			1 => "reasoner",
			2 => "reasoner",
			_ => "basic",
		};
	}

	private static int CalculateValueString(string value)
	{
		string text = value?.ToLowerInvariant();
		if (!(text == "elite"))
		{
			if (text == "reasoner")
			{
				return 2;
			}
			return 0;
		}
		return 1;
	}

	private static DateTime ResolveDateTime(TitleModel2 titleModel2)
	{
		if (titleModel2.LastMessageUtc != default(DateTime))
		{
			return titleModel2.LastMessageUtc;
		}
		if (titleModel2.UpdatedUtc != default(DateTime))
		{
			return titleModel2.UpdatedUtc;
		}
		if (!(titleModel2.CreatedUtc == default(DateTime)))
		{
			return titleModel2.CreatedUtc;
		}
		return DateTime.UtcNow;
	}

	private void TweaXRoot_Click(object sender, RoutedEventArgs e)
	{
		e.Handled = true;
	}

	private void TweaXRoot_RequestNavigate(object sender, RequestNavigateEventArgs e)
	{
		e.Handled = true;
	}

	private bool IsValidTitleModel2(TitleModel2 titleModel2)
	{
		return titleModel2.Id == _versionModel14.SelectedConversationId.Value;
	}
}
