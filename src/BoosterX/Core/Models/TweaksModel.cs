using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class TweaksModel : ObservableViewModelBase
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	public ObservableCollection<NameBModel> Tweaks2 = new ObservableCollection<NameBModel>();

	public ObservableCollection<NameBModel> Tweaks
	{
		get
		{
			return Tweaks2;
		}
		set
		{
			Tweaks2 = value;
			OnPropertyChanged("Tweaks");
		}
	}

	public TweaksModel()
	{
		Tweaks2.CollectionChanged += OnNotifyCollectionChanged;
		ReadFileAsync().ApplyTask(flag: false);
	}

	private void OnNotifyCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("ColChanged");
	}

	internal async Task ReadFileAsync()
	{
		await _semaphore.WaitAsync();
		Tweaks.Clear();
		if (!Directory.Exists(DisabledDevicesService.Text14))
		{
			Directory.CreateDirectory(DisabledDevicesService.Text14);
		}
		List<string> list = Directory.GetFiles(DisabledDevicesService.Text14).ToList();
		List<Guid> list2 = new List<Guid>();
		if (list.Count() != 0)
		{
			foreach (string item in list)
			{
				try
				{
					IsEditableDto isEditableDto = JsonConvert.DeserializeObject<IsEditableDto>(PinCryptoService.Decrypt(File.ReadAllText(item)));
					Tweaks.Add(new NameBModel(isEditableDto, null, flag2: true));
					_ = isEditableDto.Id;
					list2.Add(isEditableDto.Id);
				}
				catch
				{
				}
			}
		}
		if (!LicenseStateStore.IsProActive())
		{
			_semaphore.Release();
			return;
		}
		var target = new
		{
			Key = AppSettings.Stored.Key,
			ExistingIds = list2
		};
		SuccessModel successModel = await BoosterXApiClient.SendHttpRequestAsync("TweaksGet", target);
		if (successModel.Success && successModel.Message != "KeyNotExist")
		{
			foreach (JsonModel item2 in JsonConvert.DeserializeObject<List<JsonModel>>(successModel.Message))
			{
				try
				{
					IsEditableDto isEditableDto2 = JsonConvert.DeserializeObject<IsEditableDto>(item2.Json);
					isEditableDto2.Id = item2.Id;
					Tweaks.Add(new NameBModel(isEditableDto2, null));
				}
				catch
				{
				}
			}
		}
		_semaphore.Release();
	}

	public async void RunAction2()
	{
		await _semaphore.WaitAsync();
		foreach (NameBModel tweak in Tweaks)
		{
			tweak.RunAction10();
		}
		_semaphore.Release();
	}

	public async void RunAction3()
	{
		await _semaphore.WaitAsync();
		foreach (NameBModel tweak in Tweaks)
		{
			tweak.RunAction12();
		}
		_semaphore.Release();
	}
}
