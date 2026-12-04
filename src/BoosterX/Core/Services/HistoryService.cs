using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Backup.Views;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class HistoryService : ObservableViewModelBase
{
	private HistoryService2 _historyService2;

	public DateTimeManager3 DateTimeManager3;

	public byte[] Buffer;

	public SchemaVersionDto2 SchemaVersionDto2;

	private string _text;

	private KeyModel19 _keyModel19;

	private bool _flag;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	private string _name;

	private bool _uploadToCloud;

	public Visibility IsSyncedVisibility
	{
		get
		{
			if (!Rename2() || !Validate3())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility UploadVisibility
	{
		get
		{
			if (!Rename2() || Validate3())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility OpenLocationVisibility
	{
		get
		{
			if (!Rename2())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility OpenVisibility
	{
		get
		{
			if (!Rename2())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public Visibility DownloadVisibility
	{
		get
		{
			if (Rename2() || !Validate3())
			{
				return Visibility.Collapsed;
			}
			return Visibility.Visible;
		}
	}

	public bool IsNameReadOnly => !Rename2();

	public string StatusText
	{
		get
		{
			return _statusText;
		}
		set
		{
			_statusText = value;
			OnPropertyChanged("StatusText");
		}
	}

	public SolidColorBrush StatusColor
	{
		get
		{
			return _statusColor;
		}
		set
		{
			_statusColor = value;
			OnPropertyChanged("StatusColor");
		}
	}

	public double StatusOpacity
	{
		get
		{
			return _statusOpacity;
		}
		set
		{
			_statusOpacity = value;
			OnPropertyChanged("StatusOpacity");
		}
	}

	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
			OnPropertyChanged("Name");
		}
	}

	public string DateCreated => GetDateTime().ToString("dd.MM.yyyy HH:mm");

	public RelayCommand Rename => new RelayCommand(ExecuteRename);

	public RelayCommand Delete => new RelayCommand(ExecuteDelete);

	public RelayCommand Choose => new RelayCommand(ExecuteChoose);

	public RelayCommand OpenLocation => new RelayCommand(ExecuteOpenLocation);

	public RelayCommand UploadToCloud
	{
		get
		{
			if (_uploadToCloud)
			{
				return null;
			}
			return new RelayCommand(ExecuteUploadToCloud);
		}
	}

	public RelayCommand Download => new RelayCommand(ExecuteDownload);

	public HistoryService(string value, HistoryService2 historyService2)
	{
		CtorInitHelper_1(historyService2, value);
	}

	public HistoryService(KeyModel19 keyModel19, HistoryService2 historyService2)
	{
		CtorInitHelper_2(historyService2, keyModel19);
	}

	internal DateTime GetDateTime()
	{
		DateTimeManager3 dateTimeManager = DateTimeManager3;
		if (dateTimeManager == null)
		{
			KeyModel19 keyModel = _keyModel19;
			if (keyModel == null)
			{
				if (string.IsNullOrWhiteSpace(_text) || !File.Exists(_text))
				{
					return DateTime.MinValue;
				}
				return File.GetCreationTime(_text);
			}
			return keyModel.CreationDate.ToLocalTime();
		}
		return dateTimeManager.Timestamp;
	}

	internal bool Validate2()
	{
		return Rename2();
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	internal string GetText()
	{
		return _text;
	}

	internal void ApplyKeyModel19(KeyModel19 keyModel19)
	{
		_keyModel19 = keyModel19;
		OnPropertyChanged("IsSyncedVisibility");
		OnPropertyChanged("UploadVisibility");
		OnPropertyChanged("DownloadVisibility");
	}

	private bool Rename2()
	{
		return !string.IsNullOrEmpty(_text);
	}

	private bool Validate3()
	{
		return _keyModel19 != null;
	}

	private void SetName(string value)
	{
		_text = value;
		Name = Path.GetFileNameWithoutExtension(value);
		try
		{
			ApplyReadOnlyDictionary(ByteHelper2.ResolveDictionary(value));
			SetFlag(DateTimeManager3 != null);
			string text = ByteHelper2.FormatText(value);
			if (GetFlag() && File.Exists(text))
			{
				try
				{
					ApplyReadOnlyDictionary(ByteHelper2.ResolveDictionary(text));
				}
				catch (Exception exception)
				{
					AppLogger.WarnString("[History] Failed to read comparison sidecar " + Path.GetFileName(text), exception);
				}
			}
		}
		catch (Exception exception2)
		{
			SetFlag(enabled: false);
			AppLogger.WarnString("[History] Failed to read backup " + Path.GetFileName(value), exception2);
		}
		OnPropertyChanged("Name");
		OnPropertyChanged("DateCreated");
	}

	private void ApplyReadOnlyDictionary(IReadOnlyDictionary<string, byte[]> map)
	{
		if (map.TryGetValue("BOOSTER.bux", out var value))
		{
			DateTimeManager3 = BackupService.ResolveDateTimeManager3(value);
		}
		if (map.TryGetValue("NVIDIA.nvx", out var value2))
		{
			Buffer = value2;
		}
		if (map.TryGetValue("SYSTEM.bxs", out var value3))
		{
			SchemaVersionDto2 = ByteHelper4.ResolveSchemaVersionDto2(value3);
		}
	}

	internal CapturedAtModel GetCapturedAtModel()
	{
		if (!Rename2() || !GetFlag())
		{
			return null;
		}
		return new CapturedAtModel
		{
			Name = Name,
			CapturedAt = GetDateTime(),
			ProfileMeta = DateTimeManager3,
			NvidiaProfile = Buffer,
			SystemSnapshot = SchemaVersionDto2
		};
	}

	private async void RunActionString(string value, SolidColorBrush brush)
	{
		while (StatusOpacity != 0.0)
		{
			StatusOpacity -= 0.1;
			if (StatusOpacity < 0.05)
			{
				StatusOpacity = 0.0;
			}
			await Task.Delay(10);
		}
		StatusColor = brush;
		StatusText = value;
		while (StatusOpacity != 1.0)
		{
			StatusOpacity += 2.0 / 15.0;
			if (StatusOpacity > 0.95)
			{
				StatusOpacity = 1.0;
			}
			await Task.Delay(10);
		}
	}

	internal bool Validate4()
	{
		return LicenseStateStore.IsProActive();
	}

	private void ExecuteRename(object value)
	{
		if (Rename2())
		{
			Task.Run((Func<Task>)UpdateAsync3);
		}
	}

	private async Task UpdateAsync3()
	{
		if (Path.GetFileNameWithoutExtension(_text) != Name)
		{
			string text = Path.Combine(Path.GetDirectoryName(_text), Name + ".buxz");
			ByteHelper2.CopyFile(_text, text);
			_text = text;
		}
		RunActionString(LocalizationService.GetString("Renamed"), VisualUtils.mainColor);
		await Task.Delay(1500);
		RunActionString(string.Empty, VisualUtils.mainColor);
	}

	private async void ExecuteDelete(object value)
	{
		if (_uploadToCloud)
		{
			return;
		}
		_uploadToCloud = true;
		try
		{
			if (!Rename2())
			{
				if (!Validate3())
				{
					return;
				}
				RunActionString(LocalizationService.GetString("Deleting"), VisualUtils.redColor);
				SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BackUpDelete", _keyModel19.Id);
				if (!successModel.Success)
				{
					RunActionString(successModel.Message, VisualUtils.redColor);
					await Task.Delay(1500);
					RunActionString(string.Empty, VisualUtils.mainColor);
					return;
				}
				await _historyService2.DeserializeJsonAsync();
				return;
			}
			await Task.Run((Action)RunAction2);
			await _historyService2.UpdateUiAsync();
			return;
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to delete profile", exception);
			RunActionString(LocalizationService.GetString("unknownerror"), VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
		finally
		{
			_uploadToCloud = false;
		}
	}

	private void RunAction2()
	{
		ByteHelper2.DeletePathString(_text);
	}

	private void ExecuteChoose(object value)
	{
		if (Rename2())
		{
			Application.Current.Dispatcher.Invoke(RunAction3);
		}
	}

	private void RunAction3()
	{
		_historyService2.ChoosenForImport = this;
		NavigationService.GetInstance().Navigate<BackupchoosePage>(NavigationService.GetInstance().GetFrame(), flag: false);
	}

	private void ExecuteOpenLocation(object value)
	{
		if (Rename2())
		{
			Task.Run((Action)LaunchProcess);
		}
	}

	private void LaunchProcess()
	{
		string arguments = "/select, \"" + _text + "\"";
		Process.Start("explorer.exe", arguments);
	}

	private async void ExecuteUploadToCloud(object value)
	{
		if (Rename2() && !Validate3())
		{
			_uploadToCloud = true;
			await Task.Run((Func<Task>)UpdateUiAsync);
			_uploadToCloud = false;
		}
	}

	private async Task UpdateUiAsync()
	{
		if (!Validate4())
		{
			await Application.Current.Dispatcher.Invoke((Func<Task>)UpdateAsync4);
			_uploadToCloud = false;
			return;
		}
		RunActionString(LocalizationService.GetString("Uploading"), VisualUtils.mainColor);
		var target = new
		{
			Key = AppSettings.Stored.Key,
			Name = Name,
			CreationDate = DateTimeManager3.Timestamp.ToUniversalTime(),
			Id = Guid.NewGuid(),
			Data = ByteHelper2.ResolveByte(_text)
		};
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BackUpAdd", target);
		if (!successModel.Success)
		{
			RunActionString(successModel.Message, VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
		else
		{
			await _historyService2.DeserializeJsonAsync();
			RunActionString(LocalizationService.GetString("storexins7"), VisualUtils.mainColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
	}

	private async Task UpdateAsync4()
	{
		RunActionString(LocalizationService.GetString("prorequired"), VisualUtils.redColor);
		await Task.Delay(1500);
		RunActionString(string.Empty, VisualUtils.mainColor);
	}

	private async void ExecuteDownload(object value)
	{
		if (_uploadToCloud || Rename2() || !Validate3())
		{
			return;
		}
		_uploadToCloud = true;
		try
		{
			RunActionString(LocalizationService.GetString("Downloading"), VisualUtils.mainColor);
			SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BackUpGet", _keyModel19.Id);
			if (!successModel.Success)
			{
				RunActionString(successModel.Message, VisualUtils.redColor);
				await Task.Delay(1500);
				RunActionString(string.Empty, VisualUtils.mainColor);
				return;
			}
			string text = Path.Combine(DisabledDevicesService.Text20, _keyModel19.Name + ".buxz");
			if (File.Exists(text))
			{
				RunActionString(LocalizationService.GetString("FileExists"), VisualUtils.redColor);
				await Task.Delay(1500);
				RunActionString(string.Empty, VisualUtils.mainColor);
				return;
			}
			DataModel dataModel = JsonConvert.DeserializeObject<DataModel>(successModel.Message);
			if (dataModel?.Data == null)
			{
				throw new InvalidDataException("Cloud backup response does not contain profile data");
			}
			Directory.CreateDirectory(DisabledDevicesService.Text20);
			await Task.Run(delegate
			{
				File.WriteAllBytes(text, dataModel.Data);
			});
			await _historyService2.UpdateUiAsync();
		}
		catch (Exception exception)
		{
			AppLogger.Error("[BackUp] Failed to download profile", exception);
			RunActionString(LocalizationService.GetString("unknownerror"), VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
		finally
		{
			_uploadToCloud = false;
		}
	}

	private void CtorInitHelper_1(HistoryService2 historyService2, string text)
	{
		_historyService2 = historyService2;
		SetName(text);
	}

	private void CtorInitHelper_2(HistoryService2 historyService2, KeyModel19 keyModel19)
	{
		_historyService2 = historyService2;
		_keyModel19 = keyModel19;
		Name = keyModel19.Name;
	}
}
