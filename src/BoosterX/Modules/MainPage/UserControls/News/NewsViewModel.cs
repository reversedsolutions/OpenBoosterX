using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.MainPage.UserControls.News;

internal sealed class NewsViewModel : ObservableViewModelBase
{
	public ObservableCollection<DateCreatedModel2> News2 = new ObservableCollection<DateCreatedModel2>();

	private SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public ObservableCollection<DateCreatedModel2> News
	{
		get
		{
			return News2;
		}
		set
		{
			News2 = value;
			OnPropertyChanged("News");
		}
	}

	public string _Error { get; set; }

	public string Error
	{
		get
		{
			return _Error;
		}
		set
		{
			_Error = value;
			OnPropertyChanged("Error");
		}
	}

	public NewsViewModel()
	{
		News2.CollectionChanged += OnNotifyCollectionChanged;
		RunAction2();
		LocalizationManager.GetInstance().Subscribe(ApplyCultureInfo);
	}

	private void ApplyCultureInfo(CultureInfo formatProvider)
	{
		RunAction2();
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("News");
	}

	private async void RunAction2()
	{
		await Task.Run((Func<Task>)RunSynchronizedAsync);
	}

	private static string GetText()
	{
		string text = LocalizationService.GetString("CurrentLocalization");
		if (string.IsNullOrWhiteSpace(text))
		{
			text = CultureInfo.CurrentUICulture?.Name;
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			text = "en-US";
		}
		return text;
	}

	private List<DateCreatedModel> ReadFile(string value)
	{
		try
		{
			if (!Directory.Exists(DisabledDevicesService.Text22))
			{
				return new List<DateCreatedModel>();
			}
			string text = FormatText(value);
			string text2 = Path.Combine(DisabledDevicesService.Text22, "News.json");
			string text3 = null;
			if (File.Exists(text))
			{
				text3 = text;
			}
			else if (File.Exists(text2))
			{
				text3 = text2;
			}
			if (text3 == null)
			{
				return new List<DateCreatedModel>();
			}
			string value2 = File.ReadAllText(text3);
			if (string.IsNullOrWhiteSpace(value2))
			{
				return new List<DateCreatedModel>();
			}
			return ResolveDateCreatedModel(JsonConvert.DeserializeObject<List<DateCreatedModel>>(value2), value);
		}
		catch
		{
			return new List<DateCreatedModel>();
		}
	}

	private static List<DateCreatedModel> ResolveDateCreatedModel(List<DateCreatedModel> items, string text)
	{
		if (items == null)
		{
			return new List<DateCreatedModel>();
		}
		foreach (DateCreatedModel item in items)
		{
			DateCreatedModel dateCreatedModel = item;
			if (dateCreatedModel.Buttons == null)
			{
				dateCreatedModel.Buttons = new List<StyleModel>();
			}
			if (item.Contents != null && item.Contents.Count != 0)
			{
				LanguageModel languageModel14 = item.Contents.FirstOrDefault((LanguageModel languageModel13) => string.Equals(languageModel13.Language, text, StringComparison.OrdinalIgnoreCase));
				if (languageModel14 == null)
				{
					languageModel14 = item.Contents.FirstOrDefault((LanguageModel languageModel7) => string.Equals(languageModel7.Language, "en-US", StringComparison.OrdinalIgnoreCase)) ?? item.Contents.First();
				}
				item.Contents = new List<LanguageModel> { languageModel14 };
			}
			else
			{
				item.Contents = new List<LanguageModel>();
			}
		}
		return items;
	}

	private void WriteFile(List<DateCreatedModel> items, string text)
	{
		if (items == null)
		{
			return;
		}
		try
		{
			if (!Directory.Exists(DisabledDevicesService.Text22))
			{
				Directory.CreateDirectory(DisabledDevicesService.Text22);
			}
			string path = FormatText(text);
			string contents = JsonConvert.SerializeObject2(items);
			File.WriteAllText(path, contents);
		}
		catch
		{
		}
	}

	private string FormatText(string value)
	{
		string text = FormatTextString(value);
		return Path.Combine(DisabledDevicesService.Text22, "News_" + text + ".json");
	}

	private static string FormatTextString(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return "default";
		}
		char[] chars = Path.GetInvalidFileNameChars();
		return new string(value.Select((char ch2) => (!chars.Contains(ch2)) ? ch2 : '_').ToArray());
	}

	private void UpdateUi()
	{
		Application.Current.Dispatcher.Invoke(ResetState);
	}

	private void UpdateUiDateCreatedModel(List<DateCreatedModel> items)
	{
		if (items == null)
		{
			return;
		}
		List<DateCreatedModel2> list = items.Select((DateCreatedModel dateCreatedMod8) => new DateCreatedModel2(dateCreatedMod8)).ToList();
		Application.Current.Dispatcher.Invoke(delegate
		{
			News.Clear();
			list.ForEach(delegate(DateCreatedModel2 dateCreatedMod11)
			{
				News.Add(dateCreatedMod11);
			});
		});
	}

	private async Task RunSynchronizedAsync()
	{
		try
		{
			await _semaphore.WaitAsync();
			string text = GetText();
			List<DateCreatedModel> items = ReadFile(text);
			if (ByteHelper.CreateBoolean(items))
			{
				UpdateUiDateCreatedModel(items);
			}
			else
			{
				UpdateUi();
			}
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("News", new CoreController26(text));
			if (successModel.Success)
			{
				List<DateCreatedModel> list = JsonConvert.DeserializeObject<List<DateCreatedModel>>(successModel.Message);
				if (list != null)
				{
					list = ResolveDateCreatedModel(list, text);
					UpdateUiDateCreatedModel(list);
					WriteFile(list, text);
				}
			}
		}
		catch
		{
		}
		finally
		{
			_semaphore.Release();
		}
	}

	private void ResetState()
	{
		if (News.Count > 0)
		{
			News.Clear();
		}
	}
}
