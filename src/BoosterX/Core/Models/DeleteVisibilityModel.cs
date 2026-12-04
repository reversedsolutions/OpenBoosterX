using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Common.Utils.UI;

namespace BoosterX.Core;

internal sealed class DeleteVisibilityModel : ObservableViewModelBase
{
	private HistoryService2 _historyService2;

	private KeyModel19 _name;

	private Visibility _deleteVisibility;

	private string _statusText = string.Empty;

	private SolidColorBrush _statusColor = VisualUtils.mainColor;

	private double _statusOpacity;

	private bool _delete;

	public Visibility DeleteVisibility
	{
		get
		{
			return _deleteVisibility;
		}
		set
		{
			_deleteVisibility = value;
			OnPropertyChanged("DeleteVisibility");
		}
	}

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

	public string Name => _name.Name;

	public string DateCreated => _name.CreationDate.ToLocalTime().ToString("dd.MM.yyyy HH:mm");

	public RelayCommand Delete
	{
		get
		{
			if (_delete)
			{
				return null;
			}
			return new RelayCommand(ExecuteDelete);
		}
	}

	public RelayCommand Download
	{
		get
		{
			if (_delete)
			{
				return null;
			}
			return new RelayCommand(ExecuteDownload);
		}
	}

	public DeleteVisibilityModel(KeyModel19 keyModel19, HistoryService2 historyService2 = null)
	{
		_name = keyModel19;
		_historyService2 = historyService2;
		if (historyService2 == null)
		{
			DeleteVisibility = Visibility.Collapsed;
		}
	}

	internal KeyModel19 GetKeyModel19()
	{
		return _name;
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

	private async void ExecuteDelete(object value)
	{
		_delete = true;
		await Task.Run((Func<Task>)UpdateAsync3);
		_delete = false;
	}

	private async Task UpdateAsync3()
	{
		RunActionString(LocalizationService.GetString("Deleting"), VisualUtils.redColor);
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BackUpDelete", _name.Id);
		if (!successModel.Success)
		{
			RunActionString(successModel.Message, VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
		}
		else
		{
			_historyService2.RunAction3();
			RunActionString(successModel.Message, VisualUtils.mainColor);
			await Task.Delay(1500);
			RunActionString(LocalizationService.GetString("storexins7"), VisualUtils.mainColor);
		}
	}

	private async void ExecuteDownload(object value)
	{
		_delete = true;
		await Task.Run((Func<Task>)WriteFileAsync);
		_delete = false;
	}

	private async Task WriteFileAsync()
	{
		RunActionString(LocalizationService.GetString("Downloading"), VisualUtils.mainColor);
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("BackUpGet", _name.Id);
		if (!successModel.Success)
		{
			RunActionString(successModel.Message, VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
			return;
		}
		string path = Path.Combine(DisabledDevicesService.Text20, _name.Name + ".buxz");
		if (File.Exists(path))
		{
			RunActionString(LocalizationService.GetString("FileExists"), VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
			return;
		}
		try
		{
			DataModel dataModel = JsonConvert.DeserializeObject<DataModel>(successModel.Message);
			File.WriteAllBytes(path, dataModel.Data);
		}
		catch (Exception ex)
		{
			AppLogger.LogError(ex.Message);
			RunActionString(LocalizationService.GetString("unknownerror"), VisualUtils.redColor);
			await Task.Delay(1500);
			RunActionString(string.Empty, VisualUtils.mainColor);
			return;
		}
		if (_historyService2 != null)
		{
			_historyService2.RunAction2();
		}
		RunActionString(LocalizationService.GetString("storexins7"), VisualUtils.mainColor);
		await Task.Delay(1500);
		RunActionString(string.Empty, VisualUtils.mainColor);
	}
}
