using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.Modules.Tweaking.Modules.WinServices;

namespace BoosterX.Core;

internal sealed class WinServicesTotalControllerService
{
	public sealed class HeaderItem
	{
		private List<ServicesViewGroupNameViewModel> _list;

		public string Header { get; set; }

		public string Desc { get; set; }

		public List<ServicesViewGroupNameViewModel> GetList()
		{
			return _list;
		}

		public void SetList(List<ServicesViewGroupNameViewModel> items)
		{
			_list = items;
		}
	}

	public static GroupServicesModel GroupServicesModel = new GroupServicesModel();

	private static bool _isEnabled = false;

	private static bool _isEnabled2 = false;

	private static Task _task = Task.CompletedTask;

	public static void RunAction()
	{
		GroupServicesModel.ResetState();
	}

	public static GroupServicesModel ResolveGroupServicesModel(bool enabled)
	{
		if (!_isEnabled || enabled)
		{
			_isEnabled2 = false;
			_isEnabled = true;
			TweakQueueManager.GetInstance().RemoveEntry2<ServiceNameModel2>();
			_task = UpdateUiAsync();
		}
		return GroupServicesModel;
	}

	private static async Task UpdateUiAsync()
	{
		try
		{
			(List<WinServiceWrapperViewModelService>, List<ServicesViewGroupModelsModel>) valueTuple = await Task.Run(delegate
			{
				List<WinServiceWrapperViewModelService> winServiceWrapperViewModelService = StoreXWARNService5.Create().GetWinServiceWrapperViewModelService();
				List<HeaderItem> list = new List<HeaderItem>();
				HeaderItem headerItem17 = new HeaderItem();
				headerItem17.Header = "WinSerGroup1";
				headerItem17.Desc = "WinSerGroup1Desc";
				headerItem17.SetList(CreateServicesViewGroupNameViewModel(winServiceWrapperViewModelService, CoreItem4.SubEntry));
				list.Add(headerItem17);
				HeaderItem headerItem18 = new HeaderItem();
				headerItem18.Header = "WinSerGroup2";
				headerItem18.Desc = "WinSerGroup2Desc";
				headerItem18.SetList(CreateServicesViewGroupNameViewModel(winServiceWrapperViewModelService, CoreItem4.SubEntry2));
				list.Add(headerItem18);
				List<ServicesViewGroupModelsModel> item = list.Select((HeaderItem headerItem16) => new ServicesViewGroupModelsModel
				{
					HeaderText = headerItem16.Header,
					DescText = headerItem16.Desc,
					ServicesViewGroupModels = headerItem16.GetList()
				}).ToList();
				return (winServiceWrapperViewModelService, item);
			});
			await Application.Current.Dispatcher.InvokeAsync(delegate
			{
				GroupServicesModel.AllServices = new ObservableCollection<WinServiceWrapperViewModelService>(valueTuple.Item1);
				GroupServicesModel.GroupServices = new ObservableCollection<ServicesViewGroupModelsModel>(valueTuple.Item2);
				TweakQueueManager.GetInstance().RunAction2();
			});
		}
		catch (Exception exception)
		{
			AppLogger.Error("[WinServicesTotalController] Failed to build services view model", exception);
		}
		finally
		{
			_isEnabled2 = true;
		}
	}

	private static List<ServicesViewGroupNameViewModel> CreateServicesViewGroupNameViewModel(List<WinServiceWrapperViewModelService> items, WinServicesCatalog.SubEntry subEntry)
	{
		return subEntry.GetList().Select(delegate(WinServicesCatalog.IsRedItem isRedItem10)
		{
			List<WinServiceWrapperViewModelService> list = new List<WinServiceWrapperViewModelService>();
			return new ServicesViewGroupNameViewModel(items: (!AppSettings.Stored.GetHideManualServices().GetValueOrDefault()) ? items.Where((WinServiceWrapperViewModelService input29) => isRedItem10.Services.Contains(WindowsServiceHelper.FormatTextString(input29.Service.ServiceName)) && !input29.IsBlocked).ToList() : items.Where((WinServiceWrapperViewModelService input28) => isRedItem10.Services.Contains(WindowsServiceHelper.FormatTextString(input28.Service.ServiceName)) && !input28.IsBlocked && input28.Service.Status == ServiceControllerStatus.Running).ToList(), isRedItem: isRedItem10);
		}).ToList();
	}

	public static async Task CleanupResourcesAsync()
	{
		if (!_isEnabled2)
		{
			await UpdateAsync();
		}
		foreach (ServicesViewGroupModelsModel groupService in GroupServicesModel.GroupServices)
		{
			groupService.ServicesViewGroupModels.ForEach(delegate(ServicesViewGroupNameViewModel input17)
			{
				CoreItem4.SubEntry3.GetList().ForEach(delegate(WinServicesCatalog.IsRedItem isRedItem24)
				{
					if (isRedItem24 == input17.ServicesViewGroupName)
					{
						input17.IsDisabled = true;
					}
				});
			});
		}
		if (BackEndService.IsEnabled11)
		{
			return;
		}
		foreach (ServicesViewGroupModelsModel groupService2 in GroupServicesModel.GroupServices)
		{
			groupService2.ServicesViewGroupModels.ForEach(delegate(ServicesViewGroupNameViewModel input18)
			{
				if (input18.ServicesViewGroupName == StoreXServicesManager.IsRedItem23)
				{
					input18.IsDisabled = true;
				}
			});
		}
	}

	public static async Task CleanupResourcesAsyncRoutedEventArgs(RoutedEventArgs e)
	{
		if (!_isEnabled2)
		{
			await UpdateAsync();
		}
		foreach (ServicesViewGroupModelsModel groupService in GroupServicesModel.GroupServices)
		{
			groupService.ServicesViewGroupModels.ForEach(delegate(ServicesViewGroupNameViewModel input19)
			{
				CoreItem4.SubEntry4.GetList().ForEach(delegate(WinServicesCatalog.IsRedItem isRedItem8)
				{
					if (isRedItem8 == input19.ServicesViewGroupName)
					{
						input19.IsDisabled = true;
					}
				});
			});
		}
	}

	public static async Task CleanupResourcesAsync2()
	{
		if (!_isEnabled2)
		{
			await UpdateAsync();
		}
		foreach (ServicesViewGroupModelsModel groupService in GroupServicesModel.GroupServices)
		{
			groupService.ServicesViewGroupModels.ForEach(delegate(ServicesViewGroupNameViewModel input20)
			{
				input20.IsDisabled = false;
			});
		}
	}

	public static async Task UpdateAsync()
	{
		await _task;
	}
}
