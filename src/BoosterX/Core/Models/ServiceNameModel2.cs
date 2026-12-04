using System;
using System.Linq;
using System.ServiceProcess;
using BoosterX.Modules.AppFeatures.Modules.StoreX;

namespace BoosterX.Core;

internal sealed class ServiceNameModel2 : NameModel16
{
	private ServiceNameModel3 _serviceName;

	private readonly bool _isEnabled;

	private ServiceControllerStatus? _serviceControllerStatus;

	public string ServiceName => _serviceName.ServiceName;

	public ServiceStartMode? NewStartMode { get; set; }

	public ServiceNameModel2(ServiceNameModel3 serviceNameModel3, bool flag = false)
	{
		_serviceName = serviceNameModel3;
		_isEnabled = flag;
	}

	protected override void DeletePath(object value)
	{
		lock (BackEndService.State2)
		{
			if (_isEnabled)
			{
				BackgroundProcessSafetyHelper.RunAction(ServiceName);
			}
			RunActionString(value.ToString());
			RunAction2(LocalizationService.GetString("Changing") + " " + LocalizationService.GetString("Service") + " " + ServiceName);
			if (NewStartMode.HasValue)
			{
				string text = WindowsServiceHelper.FormatText(NewStartMode);
				if (WindowsServiceHelper.ValidateString(ServiceName, text))
				{
					return;
				}
				WindowsServiceHelper.AddEntry(ServiceName, text);
				if (!_isEnabled && ServiceName.Contains(StoreXWARNService5.Create().GetText()))
				{
					string text2 = ServiceName.Split('_')[0];
					BackEndService.List5.Add("reg add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + text2 + "\" /v \"Start\" /t REG_DWORD /d \"" + text + "\" /f");
				}
				BackEndService.List5.Add("reg add \"HKEY_LOCAL_MACHINE\\SYSTEM\\CurrentControlSet\\Services\\" + ServiceName + "\" /v \"Start\" /t REG_DWORD /d \"" + text + "\" /f");
			}
			if (GetNullable().HasValue)
			{
				string text3 = WindowsServiceHelper.FormatTextServiceControllerStatus(GetNullable());
				BackEndService.List5.Add("sc " + text3 + " \"" + ServiceName + "\"");
			}
		}
	}

	public void RunActionString(string value)
	{
		if (value != null)
		{
			SetNewStartMode(value.Split('|').ElementAtOrDefault(0) ?? string.Empty);
			RunAction4(value.Split('|').ElementAtOrDefault(1) ?? string.Empty);
		}
	}

	private string GetText2()
	{
		return NewStartMode?.ToString();
	}

	private void SetNewStartMode(string value)
	{
		NewStartMode = (Enum.TryParse<ServiceStartMode>(value, out var result) ? new ServiceStartMode?(result) : null);
	}

	private string GetText3()
	{
		return GetNullable()?.ToString();
	}

	private void RunAction4(string value)
	{
		SetNullableServiceControllerStatus(Enum.TryParse<ServiceControllerStatus>(value, out var result) ? new ServiceControllerStatus?(result) : null);
	}

	private ServiceControllerStatus? GetNullable()
	{
		return _serviceControllerStatus;
	}

	private void SetNullableServiceControllerStatus(ServiceControllerStatus? serviceControllerStatus)
	{
		_serviceControllerStatus = serviceControllerStatus;
	}
}
