using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.Cs2;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Modules.AppFeatures.Modules.InternetTest.Pages;

internal sealed class InternetTestOriginalViewModel : ObservableViewModelBase
{
	private InternetTestOriginal _internetTestOriginal;

	public byte ByteValue;

	private ObservableCollection<SpeedTextModel> _models = new ObservableCollection<SpeedTextModel>();

	private SpeedTextModel _choosen;

	private RelayCommand _newTestCommand;

	public ObservableCollection<SpeedTextModel> Models
	{
		get
		{
			return _models;
		}
		set
		{
			_models = value;
			OnPropertyChanged("Models");
		}
	}

	public SpeedTextModel Choosen
	{
		get
		{
			return _choosen;
		}
		set
		{
			_choosen = value;
			OnPropertyChanged("Choosen");
		}
	}

	public RelayCommand NewTestCommand => _newTestCommand ?? (_newTestCommand = new RelayCommand(ExecuteNewTest));

	public InternetTestOriginalViewModel(InternetTestOriginal internetTestOriginal)
	{
		_internetTestOriginal = internetTestOriginal;
		_models.CollectionChanged += OnNotifyCollectionChanged;
		RunAction2();
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChande");
	}

	private async void RunAction2()
	{
		await Task.Run((Action)ReadFile);
	}

	private void ReadFile()
	{
		if (!Directory.Exists(DisabledDevicesService.Text16))
		{
			Directory.CreateDirectory(DisabledDevicesService.Text16);
		}
		Application.Current.Dispatcher.Invoke(ResetState);
		string[] files = Directory.GetFiles(DisabledDevicesService.Text16);
		if (files.Count() == 0)
		{
			Application.Current.Dispatcher.Invoke(RunAction3);
			return;
		}
		List<ATRDto> list = new List<ATRDto>();
		string[] array = files;
		foreach (string text in array)
		{
			try
			{
				string value = PinCryptoService.Decrypt(File.ReadAllText(text));
				list.Add(JsonConvert.DeserializeObject<ATRDto>(value));
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to load internet test profile: " + text, exception);
			}
		}
		if (list.Count() == 0)
		{
			Application.Current.Dispatcher.Invoke(RunAction4);
			return;
		}
		foreach (ATRDto aTRDto6 in list.OrderByDescending((ATRDto aTRDto5) => aTRDto5.Date).ToList())
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				Models.Add(new SpeedTextModel(_internetTestOriginal.TestPage, this, aTRDto6, string.Empty));
			});
		}
		Models.First().IsChoosen = true;
	}

	private void ResetState()
	{
		Models.Clear();
	}

	private void RunAction3()
	{
		NewTestCommand.Execute(null);
	}

	private void RunAction4()
	{
		NewTestCommand.Execute(null);
	}

	private void ExecuteNewTest(object value)
	{
		SpeedTextModel item = new SpeedTextModel(_internetTestOriginal.TestPage, this, null, "Test " + Models.Count());
		Models.Add(item);
		List<SpeedTextModel> list = Models.OrderByDescending((SpeedTextModel speedTextModel6) => speedTextModel6.Date).ToList();
		Models.Clear();
		foreach (SpeedTextModel item2 in list)
		{
			Models.Add(item2);
		}
		Models.First().IsChoosen = true;
	}
}
