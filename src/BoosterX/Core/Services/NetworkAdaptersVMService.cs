using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using PIManagerX;

namespace BoosterX.Core;

public sealed class NetworkAdaptersVMService : ObservableViewModelBase
{
	private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private ObservableCollection<ModelModel> _networkAdapters = new ObservableCollection<ModelModel>();

	private ModelModel _currentNetworkAdapter;

	public bool IsEnabled;

	private bool _isEnabled;

	private RelayCommand _updateCommand;

	private RelayCommand _defaultCommand;

	private RelayCommand _optimalClickCommand;

	private RelayCommand _maximumClickCommand;

	public ObservableCollection<ModelModel> NetworkAdapters
	{
		get
		{
			return _networkAdapters;
		}
		private set
		{
			SetProperty(ref _networkAdapters, value, "NetworkAdapters", null, Array.Empty<string>());
		}
	}

	public ModelModel CurrentNetworkAdapter
	{
		get
		{
			return _currentNetworkAdapter;
		}
		set
		{
			SetProperty(ref _currentNetworkAdapter, value, "CurrentNetworkAdapter", null, Array.Empty<string>());
		}
	}

	public RelayCommand UpdateCommand => _updateCommand ?? (_updateCommand = new RelayCommand(ExecuteUpdate));

	public RelayCommand DefaultCommand => _defaultCommand ?? (_defaultCommand = new RelayCommand(ExecuteDefault));

	public RelayCommand OptimalClickCommand => _optimalClickCommand ?? (_optimalClickCommand = new RelayCommand(ExecuteOptimalClick));

	public RelayCommand MaximumClickCommand => _maximumClickCommand ?? (_maximumClickCommand = new RelayCommand(ExecuteMaximumClick));

	public void RunAction2()
	{
		UpdateAsync3().ApplyTask(flag: false);
	}

	internal async Task UpdateAsync3()
	{
		if (!(await _semaphore.WaitAsync(0).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return;
		}
		try
		{
			TweakQueueManager.GetInstance().RemoveEntry2<WmiQueryService3>();
			IsEnabled = false;
			List<IsEnabledModel2> list = await WmiQueryHelper5.CreateListAsync().ConfigureAwait(continueOnCapturedContext: false);
			string text = await Task.Run((Func<string>)GetText).ConfigureAwait(continueOnCapturedContext: false);
			ModelModel modelModel21 = null;
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				string text2 = CurrentNetworkAdapter?.Model.GetText();
				List<ModelModel> list2 = list.Select((IsEnabledModel2 isEnabledModel9) => new ModelModel(isEnabledModel9)).ToList();
				NetworkAdapters.Clear();
				foreach (ModelModel item in list2)
				{
					NetworkAdapters.Add(item);
				}
				modelModel21 = NetworkAdapters.FirstOrDefault((ModelModel modelModel15) => string.Equals(modelModel15.Model.GetText(), text2, StringComparison.OrdinalIgnoreCase)) ?? NetworkAdapters.FirstOrDefault((ModelModel modelModel20) => string.Equals(modelModel20.Model.GetText2(), text, StringComparison.OrdinalIgnoreCase)) ?? NetworkAdapters.FirstOrDefault((ModelModel modelModel10) => modelModel10.Model.IsEnabled) ?? NetworkAdapters.FirstOrDefault();
			});
			await Application.Current.Dispatcher.InvokeAsync(() => CurrentNetworkAdapter = modelModel21, DispatcherPriority.DataBind);
		}
		catch (Exception exception)
		{
			AppLogger.Error("[NetworkAdaptersVM] Failed to update network adapters", exception);
		}
		finally
		{
			IsEnabled = true;
			_semaphore.Release();
		}
	}

	private static string GetText()
	{
		try
		{
			IEnumerable<NetworkInterface> enumerable = NetworkInterface.GetAllNetworkInterfaces().Where((NetworkInterface networkInterfa11) => networkInterfa11.NetworkInterfaceType != NetworkInterfaceType.Loopback && networkInterfa11.OperationalStatus == OperationalStatus.Up);
			uint dwDestAddr = BitConverter.ToUInt32(IPAddress.Parse("8.8.8.8").GetAddressBytes().Reverse()
				.ToArray(), 0);
			try
			{
				if (NetAdapManager.GetBestInterface(dwDestAddr, out var pdwBestIfIndex) == 0)
				{
					foreach (NetworkInterface item in enumerable)
					{
						IPv4InterfaceProperties iPv4Properties = item.GetIPProperties().GetIPv4Properties();
						if (iPv4Properties != null && iPv4Properties.Index == pdwBestIfIndex)
						{
							return item.Id;
						}
					}
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to get best network interface", exception);
			}
			foreach (NetworkInterface item2 in enumerable)
			{
				if (item2.GetIPProperties().GatewayAddresses.Any((GatewayIPAddressInformation input12) => !object.Equals(input12.Address, IPAddress.Any)))
				{
					return item2.Id;
				}
			}
			return enumerable.FirstOrDefault()?.Id;
		}
		catch (Exception exception2)
		{
			AppLogger.WarnString("Failed to get default network adapter ID", exception2);
			return null;
		}
	}

	private void CleanupResources(IReadOnlyDictionary<string, int> map, IEnumerable<IsSelectedDefaultModel> items)
	{
		foreach (IsSelectedDefaultModel item in items)
		{
			try
			{
				if (!map.TryGetValue(item.NameClean, out var value))
				{
					continue;
				}
				if (value == -1)
				{
					item.RunAction4();
				}
				else if (item.Values != null)
				{
					string key = value.ToString();
					if (item.Min2.GetDictionary().TryGetValue(key, out var value2))
					{
						item.SelectedLabel = value2;
					}
				}
				else
				{
					item.CustomValue = value.ToString();
				}
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("Failed to apply profile setting for " + item.NameClean, exception);
			}
		}
	}

	private void OptimalClick(IReadOnlyDictionary<string, int> map)
	{
		UpdateUiAsync(map).ApplyTask(flag: false);
	}

	private async Task UpdateUiAsync(IReadOnlyDictionary<string, int> map)
	{
		if (!LicenseStateStore.IsProActive() || _isEnabled)
		{
			return;
		}
		_isEnabled = true;
		bool isEnabled = await Application.Current.Dispatcher.InvokeAsync(() => (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift);
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			if (!isEnabled)
			{
				CleanupResources(map, CurrentNetworkAdapter.Settings);
				return;
			}
			foreach (ModelModel networkAdapter in NetworkAdapters)
			{
				CleanupResources(map, networkAdapter.Settings);
			}
		});
		await Task.Delay(500);
		_isEnabled = false;
	}

	private async void ExecuteUpdate(object value)
	{
		if (_isEnabled)
		{
			return;
		}
		_isEnabled = true;
		try
		{
			await UpdateAsync3();
		}
		finally
		{
			_isEnabled = false;
		}
	}

	private async void ExecuteDefault(object value)
	{
		if (_isEnabled)
		{
			return;
		}
		_isEnabled = true;
		bool isEnabled = (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift;
		await Application.Current.Dispatcher.InvokeAsync(delegate
		{
			if (!isEnabled)
			{
				foreach (IsSelectedDefaultModel setting in CurrentNetworkAdapter.Settings)
				{
					setting.RunAction4();
				}
				return;
			}
			foreach (ModelModel networkAdapter in NetworkAdapters)
			{
				foreach (IsSelectedDefaultModel setting2 in networkAdapter.Settings)
				{
					setting2.RunAction4();
				}
			}
		});
		await Task.Delay(500);
		_isEnabled = false;
	}

	private void ExecuteOptimalClick(object value)
	{
		OptimalClick(LinkNegotiationProcessHelper.ReadOnlyDictionary2);
	}

	private void ExecuteMaximumClick(object value)
	{
		OptimalClick(LinkNegotiationProcessHelper.ReadOnlyDictionary);
	}
}
