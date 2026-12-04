using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.ServiceProcess;
using System.Threading;
using BoosterX.Core;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

internal sealed class StoreXWARNService5
{
	internal sealed class ServiceNameItem
	{
		private ServiceStartMode _serviceStartMode;

		private ServiceControllerStatus _serviceControllerStatus;

		private ServiceStartMode? _nullable;

		public string ServiceName { get; set; }

		public ServiceStartMode GetServiceStartMode()
		{
			return _serviceStartMode;
		}

		public void SetServiceStartMode(ServiceStartMode serviceStartMode)
		{
			_serviceStartMode = serviceStartMode;
		}

		public ServiceControllerStatus GetServiceControllerStatus()
		{
			return _serviceControllerStatus;
		}

		public void SetServiceControllerStatus(ServiceControllerStatus serviceControllerStatus)
		{
			_serviceControllerStatus = serviceControllerStatus;
		}

		public ServiceStartMode? GetNullable()
		{
			return _nullable;
		}

		public void SetServiceStartMode2(ServiceStartMode? serviceStartMode)
		{
			_nullable = serviceStartMode;
		}
	}

	[CompilerGenerated]
	private sealed class LocalClosure
	{
		public Func<string, string> Factory;

		internal void ApplyWinServiceWrapperViewModelService(WinServiceWrapperViewModelService input11)
		{

			input11.Description = Factory(input11.ServiceName);
			input11.DependenciesTree.ForEach(ApplyWinServiceWrapperViewModelService);
		}
	}

	private static readonly object _syncRoot = new object();

	private static StoreXWARNService5 _storeXWARNService5;

	private readonly List<ServiceNameModel3> _list;

	private readonly List<ServiceNameItem> _list2;

	private string _text = string.Empty;

	private readonly List<ServiceController> _services;

	private readonly List<ServiceController> _list3;

	private readonly List<ServiceController> _list4;

	private object _state = new object();

	private readonly List<ServiceModel> _list22;

	private Dictionary<string, string> _cache;

	public List<ServiceController> Services => _services;

	private StoreXWARNService5()
	{
		_services = new List<ServiceController>();
		_list3 = new List<ServiceController>();
		_list4 = new List<ServiceController>();
		_list = new List<ServiceNameModel3>();
		_list2 = new List<ServiceNameItem>();
		_list22 = new List<ServiceModel>();
	}

	public static StoreXWARNService5 Create()
	{
		if (_storeXWARNService5 == null)
		{
			lock (_syncRoot)
			{
				if (_storeXWARNService5 == null)
				{
					_storeXWARNService5 = new StoreXWARNService5();
				}
			}
		}
		return _storeXWARNService5;
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public void ConfigureWindowsService()
	{
		_list.Clear();
		ServiceController[] services = ServiceController.GetServices();
		foreach (ServiceController serviceController in services)
		{
			_list.Add(new ServiceNameModel3(serviceController));
		}
	}

	public List<ServiceController> GetList()
	{
		return _list3;
	}

	public List<ServiceController> GetServiceController()
	{
		_list4.Clear();
		_list4.AddRange(_services);
		_list4.AddRange(_list3);
		return _list4;
	}

	private void ConfigureWindowsService2()
	{
		_services.Clear();
		_services.AddRange(ServiceController.GetServices());
	}

	private void ConfigureWindowsService3()
	{
		_list3.Clear();
		_list3.AddRange(ServiceController.GetDevices());
	}

	private void RunAction()
	{
		ConfigureWindowsService2();
		ConfigureWindowsService3();
		ConfigureWindowsService4();
	}

	public List<WinServiceWrapperViewModelService> GetWinServiceWrapperViewModelService()
	{
		lock (_state)
		{
			LocalClosure localClosure = new LocalClosure();
			RunAction();
			localClosure.Factory = GetString();
			List<WinServiceWrapperViewModelService> list = new List<WinServiceWrapperViewModelService>();
			using (List<ServiceModel>.Enumerator enumerator = GetList2().GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					WinServiceWrapperViewModelService winServiceWrapperViewModelService = new WinServiceWrapperViewModelService(enumerator.Current)
					{
						EnableParents = false
					};
					localClosure.ApplyWinServiceWrapperViewModelService(winServiceWrapperViewModelService);
					list.Add(winServiceWrapperViewModelService);
				}
			}
			return list;
		}
	}

	private List<ServiceModel> GetList2()
	{
		return _list22;
	}

	private void ConfigureWindowsService4()
	{
		List<ServiceModel> list = new List<ServiceModel>();
		List<ServiceController> serviceController = GetServiceController();
		SetText(WindowsServiceHelper.FormatText5(serviceController));
		Dictionary<string, ServiceController> dictionary = serviceController.ToDictionary((ServiceController serviceControl5) => serviceControl5.ServiceName);
		Dictionary<string, ServiceModel> dictionary2 = new Dictionary<string, ServiceModel>();
		foreach (ServiceController item in serviceController)
		{
			try
			{
				ServiceModel value = new ServiceModel(new ServiceNameModel3(item));
				dictionary2[item.ServiceName] = value;
			}
			catch
			{
			}
		}
		foreach (string item2 in dictionary.Keys.ToList())
		{
			try
			{
				ServiceController serviceController2 = dictionary[item2];
				if (!dictionary2.TryGetValue(item2, out var value2))
				{
					continue;
				}
				list.Add(value2);
				ServiceController[] servicesDependedOn = serviceController2.ServicesDependedOn;
				foreach (ServiceController serviceController3 in servicesDependedOn)
				{
					if (WindowsServiceHelper.ConfigureWindowsServiceServiceController(serviceController3) && dictionary2.TryGetValue(serviceController3.ServiceName, out var value3))
					{
						value2.DependOn.Add(value3);
						value3.DependenciesTree.Add(value2);
					}
				}
				servicesDependedOn = serviceController2.DependentServices;
				foreach (ServiceController serviceController4 in servicesDependedOn)
				{
					if (WindowsServiceHelper.ConfigureWindowsServiceServiceController(serviceController4) && dictionary2.TryGetValue(serviceController4.ServiceName, out var value4))
					{
						value2.DependenciesLinear.Add(value4);
					}
				}
			}
			catch
			{
			}
		}
		_list22.Clear();
		_list22.AddRange(list);
	}

	private Dictionary<string, string> GetDictionary()
	{
		return _cache ?? (_cache = WindowsServiceHelper.QueryWmi());
	}

	private Func<string, string> GetString()
	{
		return FormatText;
	}

	public void ResetState(IProgress<CoreController37> progress, CancellationToken cancellationToken)
	{
		_list2.Clear();
		foreach (string text in StoreXServicesManager.IsRedItem.Services)
		{
			try
			{
				ServiceNameModel3 serviceNameModel3 = _list.FirstOrDefault((ServiceNameModel3 serviceNameMod2) => string.Equals(WindowsServiceHelper.FormatTextString(serviceNameMod2.ServiceName), text, StringComparison.OrdinalIgnoreCase));
				if (serviceNameModel3 == null)
				{
					AppLogger.Warn("[StoreX-WARN] Service not found: " + text);
				}
				else if (!_list2.Any((ServiceNameItem serviceNameIte9) => string.Equals(serviceNameIte9.ServiceName, serviceNameModel3.ServiceName, StringComparison.OrdinalIgnoreCase)))
				{
					List<ServiceNameItem> list = _list2;
					ServiceNameItem serviceNameItem = new ServiceNameItem();
					serviceNameItem.ServiceName = serviceNameModel3.ServiceName;
					serviceNameItem.SetServiceStartMode(serviceNameModel3.CurrentStartMode);
					serviceNameItem.SetServiceControllerStatus(serviceNameModel3.Status);
					serviceNameItem.SetServiceStartMode2(serviceNameModel3.DefaultStartMode);
					list.Add(serviceNameItem);
				}
			}
			catch (Exception exception)
			{
				AppLogger.Error("[StoreX-ERROR] Failed to enable service " + text, exception);
			}
		}
		List<string> list2 = _list2.Where((ServiceNameItem serviceNameIte6) => serviceNameIte6.GetServiceStartMode() == ServiceStartMode.Disabled).Select((ServiceNameItem serviceNameIte7) => serviceNameIte7.ServiceName).ToList();
		if (progress != null)
		{
			CoreController37 coreController = new CoreController37();
			coreController.SetBoosterXOptionKind38((BoosterXOptionKind38)0);
			coreController.SetNumber4(list2.Count);
			coreController.SetReadOnlyList(list2);
			progress.Report(coreController);
		}
		if (_list2.Count == 0)
		{
			AppLogger.Warn("[StoreX-WARN] No StoreX services were prepared for enabling.");
			if (progress != null)
			{
				CoreController37 coreController2 = new CoreController37();
				coreController2.SetBoosterXOptionKind38((BoosterXOptionKind38)6);
				coreController2.SetNumber4(0);
				coreController2.SetReadOnlyList(new List<string>());
				progress.Report(coreController2);
			}
			throw new InvalidOperationException("Required AppX services were not found.");
		}
		List<string> list3 = new List<string>();
		int num = 1;
		while (true)
		{
			if (num <= 5)
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (progress != null)
				{
					CoreController37 coreController3 = new CoreController37();
					coreController3.SetBoosterXOptionKind38((BoosterXOptionKind38)1);
					coreController3.SetNumber(num);
					coreController3.SetNumberInt32(5);
					coreController3.SetNumber4(_list2.Count);
					progress.Report(coreController3);
				}
				foreach (ServiceNameItem item in _list2)
				{
					cancellationToken.ThrowIfCancellationRequested();
					try
					{
						if (item.GetNullable() == item.GetServiceStartMode())
						{
							RunAction2(item.ServiceName);
						}
						else
						{
							RunActionString(item.ServiceName, item.GetNullable());
						}
					}
					catch (Exception exception2)
					{
						AppLogger.Error("[StoreX-ERROR] Failed to fire service " + item.ServiceName + " on attempt " + num, exception2);
					}
				}
				if (TryGetValue(out var items))
				{
					break;
				}
				list3 = items;
				AppLogger.Warn("[StoreX-WARN] StoreX services are not fully running after attempt " + num + ": " + string.Join(", ", items));
				if (num != 5)
				{
					for (int i = 1; i <= 8; i++)
					{
						if (cancellationToken.WaitHandle.WaitOne(1000))
						{
							cancellationToken.ThrowIfCancellationRequested();
						}
						if (!TryGetValue(out items))
						{
							list3 = items;
							if (progress != null)
							{
								CoreController37 coreController4 = new CoreController37();
								coreController4.SetBoosterXOptionKind38((BoosterXOptionKind38)2);
								coreController4.SetNumber(num);
								coreController4.SetNumberInt32(5);
								coreController4.SetNumber2(i);
								coreController4.SetNumber3(8);
								coreController4.SetNumber4(_list2.Count);
								coreController4.SetReadOnlyList(items.ToList());
								progress.Report(coreController4);
							}
							continue;
						}
						AppLogger.Info("[StoreX] Required services became running during wait on attempt " + num + ", second " + i + ".");
						if (progress != null)
						{
							CoreController37 coreController5 = new CoreController37();
							coreController5.SetBoosterXOptionKind38((BoosterXOptionKind38)3);
							coreController5.SetNumber(num);
							coreController5.SetNumberInt32(5);
							coreController5.SetNumber4(_list2.Count);
							coreController5.SetReadOnlyList(new List<string>());
							progress.Report(coreController5);
						}
						return;
					}
					num++;
					continue;
				}
			}
			AppLogger.Warn("[StoreX-WARN] Required services are still not fully running after all enable attempts.");
			if (progress != null)
			{
				CoreController37 coreController6 = new CoreController37();
				coreController6.SetBoosterXOptionKind38((BoosterXOptionKind38)6);
				coreController6.SetNumber(5);
				coreController6.SetNumberInt32(5);
				coreController6.SetNumber4(_list2.Count);
				coreController6.SetReadOnlyList(list3);
				progress.Report(coreController6);
			}
			throw new InvalidOperationException("Required AppX services are not running: " + string.Join(", ", list3));
		}
		AppLogger.Info("[StoreX] Required services are running after attempt " + num + ".");
		if (progress != null)
		{
			CoreController37 coreController7 = new CoreController37();
			coreController7.SetBoosterXOptionKind38((BoosterXOptionKind38)3);
			coreController7.SetNumber(num);
			coreController7.SetNumberInt32(5);
			coreController7.SetNumber4(_list2.Count);
			coreController7.SetReadOnlyList(new List<string>());
			progress.Report(coreController7);
		}
	}

	public void RevertStoreXEnabledServices(IProgress<CoreController37> progress)
	{
		if (progress != null)
		{
			CoreController37 coreController = new CoreController37();
			coreController.SetBoosterXOptionKind38((BoosterXOptionKind38)4);
			coreController.SetNumber4(_list2.Count);
			progress.Report(coreController);
		}
		bool flag = false;
		try
		{
			foreach (ServiceNameItem item in _list2.ToList())
			{
				try
				{
					RunActionString(item.ServiceName, item.GetServiceStartMode());
					if (!object.Equals(Registry.GetValue("HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + item.ServiceName, "Start", null), (int)item.GetServiceStartMode()))
					{
						throw new InvalidOperationException("Service startup mode was not restored: " + item.ServiceName);
					}
					if (item.GetServiceControllerStatus() != ServiceControllerStatus.Running)
					{
						ProcessHelper3.Validate("cmd.exe /c sc stop " + item.ServiceName, flag: false);
					}
					_list2.Remove(item);
				}
				catch (Exception exception)
				{
					flag = true;
					AppLogger.Error("[StoreX-ERROR] Failed to revert service " + item.ServiceName, exception);
				}
			}
		}
		catch (Exception exception2)
		{
			flag = true;
			AppLogger.Error("[StoreX-ERROR] RevertStoreXEnabledServices failed", exception2);
		}
		if (progress != null)
		{
			CoreController37 coreController2 = new CoreController37();
			coreController2.SetBoosterXOptionKind38(flag ? ((BoosterXOptionKind38)6) : ((BoosterXOptionKind38)5));
			coreController2.SetNumber4(0);
			coreController2.SetReadOnlyList(new List<string>());
			progress.Report(coreController2);
		}
		if (flag)
		{
			throw new InvalidOperationException("Some AppX services could not be restored. See the BoosterX log.");
		}
	}

	private bool TryGetValue(out List<string> items)
	{
		items = new List<string>();
		foreach (ServiceNameItem item in _list2)
		{
			try
			{
				if (SvchostService.ConfigureWindowsService7(item.ServiceName) != ServiceControllerStatus.Running)
				{
					items.Add(item.ServiceName);
				}
			}
			catch
			{
				items.Add(item.ServiceName);
			}
		}
		return items.Count == 0;
	}

	public void RunActionString(string value, ServiceStartMode? serviceStartMode)
	{
		if (serviceStartMode.HasValue)
		{
			ProcessHelper3.Validate("cmd.exe /c sc config " + value + " start= " + serviceStartMode switch
			{
				ServiceStartMode.Manual => "demand",
				ServiceStartMode.Automatic => "auto",
				_ => "disabled",
			}, flag: false);
			if (serviceStartMode.GetValueOrDefault() != ServiceStartMode.Disabled)
			{
				ProcessHelper3.Validate("cmd.exe /c net start " + value, flag: false);
			}
			else
			{
				ProcessHelper3.Validate("cmd.exe /c sc stop " + value, flag: false);
			}
		}
	}

	public void RunAction2(string value)
	{
		ProcessHelper3.Validate("cmd.exe /c net start " + value, flag: false);
	}

	private string FormatText(string value)
	{
		if (!GetDictionary().TryGetValue(value, out var value2))
		{
			return null;
		}
		return value2;
	}
}
