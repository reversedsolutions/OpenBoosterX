using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using PIManagerX;

namespace BoosterX.Core;

internal static class WmiQueryHelper12
{
	internal static ValidationEnvironmentModel ResolveValidationEnvironmentModel(NormalizedCoreIndexModelManager input)
	{
		GuidManager4 guidManager = null;
		DisplayVersionModel displayVersionModel = null;
		bool? flag = null;
		List<string> list = new List<string>();
		try
		{
			guidManager = SystemManagerHelper12.GetGuidManager4();
		}
		catch (Exception ex)
		{
			list.Add("PowerPolicy:" + ex.GetType().Name);
		}
		try
		{
			displayVersionModel = CpuPerformanceStackHelper5.ReadRegistryValue();
		}
		catch (Exception ex2)
		{
			list.Add("WindowsPlatform:" + ex2.GetType().Name);
		}
		try
		{
			bool flag2;
			if (flag2 = SystemManagerHelper9.TryGetValueByte(out var data))
			{
				bool flag3 = (uint)data <= 1u;
				flag2 = flag3;
			}
			if (flag2)
			{
				flag = data == 1;
			}
		}
		catch (Exception ex3)
		{
			list.Add("PowerSource:" + ex3.GetType().Name);
		}
		ExecutionSpeedControlledModel executionSpeedControlledModel = GetExecutionSpeedControlledModel();
		if (!string.IsNullOrWhiteSpace(executionSpeedControlledModel.Failure))
		{
			list.Add("ProcessPowerThrottling:" + executionSpeedControlledModel.Failure);
		}
		DeviceNameModel deviceNameModel = QueryWmi();
		if (!string.IsNullOrWhiteSpace(deviceNameModel.Failure))
		{
			list.Add("ProcessorDriver:" + deviceNameModel.Failure);
		}
		bool flag4 = input?.CreateGroupModel().Select((GroupModel groupModel3) => groupModel3.EfficiencyClass).Distinct()
			.Skip(1)
			.Any() ?? false;
		return ResolveValidationEnvironmentModelGuidManager4(guidManager, displayVersionModel, flag, executionSpeedControlledModel, deviceNameModel, flag4, (list.Count == 0) ? null : string.Join(",", list));
	}

	internal static ValidationEnvironmentModel ResolveValidationEnvironmentModelGuidManager4(GuidManager4 guidManager4, DisplayVersionModel displayVersionModel, bool? flag2, ExecutionSpeedControlledModel input3, DeviceNameModel deviceNameModel, bool flag5, string text6)
	{
		ValidationEnvironmentModel validationEnvironmentModel = new ValidationEnvironmentModel();
		validationEnvironmentModel.ActivePowerScheme = ((guidManager4?.GetGuid() == Guid.Empty) ? null : guidManager4?.GetGuid());
		validationEnvironmentModel.ActivePowerSchemeName = guidManager4?.GetText();
		validationEnvironmentModel.IsAcPowered = flag2;
		validationEnvironmentModel.WindowsProductName = displayVersionModel?.GetText();
		validationEnvironmentModel.WindowsEdition = displayVersionModel?.GetText2();
		validationEnvironmentModel.WindowsDisplayVersion = displayVersionModel?.DisplayVersion;
		validationEnvironmentModel.WindowsBuild = displayVersionModel?.GetText3();
		validationEnvironmentModel.MinimumProcessorState = ResolveStableIdModel2(guidManager4, "ppm.minimum-state");
		validationEnvironmentModel.MaximumProcessorState = ResolveStableIdModel2(guidManager4, "ppm.maximum-state");
		validationEnvironmentModel.BoostMode = ResolveStableIdModel2(guidManager4, "ppm.boost-mode");
		validationEnvironmentModel.EnergyPerformancePreference = new BoosterX.Core.ArrayReadOnlyList<StableIdModel2>(new StableIdModel2[3]
		{
			ResolveStableIdModel2(guidManager4, "ppm.epp.class0"),
			ResolveStableIdModel2(guidManager4, "ppm.epp.class1"),
			ResolveStableIdModel2(guidManager4, "ppm.epp.class2")
		});
		validationEnvironmentModel.CoreParkingMinimum = ResolveStableIdModel2(guidManager4, "ppm.parking-min");
		validationEnvironmentModel.CoreParkingMaximum = ResolveStableIdModel2(guidManager4, "ppm.parking-max");
		validationEnvironmentModel.HeterogeneousPolicy = (flag5 ? ResolveStableIdModel2(guidManager4, "ppm.heterogeneous-policy") : new StableIdModel2
		{
			StableId = "ppm.heterogeneous-policy",
			IsRelevant = false,
			Source = "WindowsCpuSetEfficiencyClass",
			Availability = "NotRelevant"
		});
		validationEnvironmentModel.ProcessPowerThrottling = input3 ?? CreateExecutionSpeedControlledModel("Unavailable");
		validationEnvironmentModel.ProcessorDriver = deviceNameModel ?? new DeviceNameModel
		{
			Source = "Win32_PnPSignedDriver",
			Failure = "Unavailable"
		};
		validationEnvironmentModel.Failure = text6;
		return validationEnvironmentModel;
	}

	private static StableIdModel2 ResolveStableIdModel2(GuidManager4 guidManager4, string text)
	{
		TitleModel titleModel = guidManager4?.CreateTitleModel(text);
		return new StableIdModel2
		{
			StableId = text,
			AcValue = titleModel?.GetNullable(),
			DcValue = titleModel?.GetNullable2(),
			Source = "PowrProf.PowerReadACValueIndex/PowerReadDCValueIndex",
			Availability = ((titleModel == null || !titleModel.Validate()) ? "Unknown" : "Available")
		};
	}

	private static ExecutionSpeedControlledModel GetExecutionSpeedControlledModel()
	{
		try
		{
			BoosterXWin32.ProcessPowerThrottlingState processPowerThrottlingState = default(BoosterXWin32.ProcessPowerThrottlingState);
			processPowerThrottlingState.Version = 1u;
			BoosterXWin32.ProcessPowerThrottlingState processInformation = processPowerThrottlingState;
			using Process process = Process.GetCurrentProcess();
			if (!BoosterXWin32.GetProcessInformation(process.Handle, 4, ref processInformation, (uint)Marshal.SizeOf<BoosterXWin32.ProcessPowerThrottlingState>()))
			{
				return CreateExecutionSpeedControlledModel("Win32Error" + Marshal.GetLastWin32Error());
			}
			return new ExecutionSpeedControlledModel
			{
				ExecutionSpeedControlled = ((processInformation.ControlMask & 1) != 0),
				ExecutionSpeedThrottled = ((processInformation.StateMask & 1) != 0),
				Source = "GetProcessInformation(ProcessPowerThrottling)"
			};
		}
		catch (Exception ex) when (((ex is EntryPointNotFoundException || ex is DllNotFoundException || ex is PlatformNotSupportedException) ? 1 : 0) != 0)
		{
			return CreateExecutionSpeedControlledModel(ex.GetType().Name);
		}
	}

	private static ExecutionSpeedControlledModel CreateExecutionSpeedControlledModel(string value)
	{
		return new ExecutionSpeedControlledModel
		{
			Source = "GetProcessInformation(ProcessPowerThrottling)",
			Failure = value
		};
	}

	private static DeviceNameModel QueryWmi()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT DeviceName, DriverProviderName, DriverVersion, InfName FROM Win32_PnPSignedDriver WHERE DeviceClass='PROCESSOR'");
			try
			{
				using ManagementObjectCollection managementObjectCollection = managementObjectSearcher.Get();
				using (ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectCollection.GetEnumerator())
				{
					if (managementObjectEnumerator.MoveNext())
					{
						ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
						using (managementObject)
						{
							return new DeviceNameModel
							{
								DeviceName = managementObject["DeviceName"]?.ToString(),
								Provider = managementObject["DriverProviderName"]?.ToString(),
								Version = managementObject["DriverVersion"]?.ToString(),
								InfName = managementObject["InfName"]?.ToString(),
								Source = "Win32_PnPSignedDriver"
							};
						}
					}
				}
				return new DeviceNameModel
				{
					Source = "Win32_PnPSignedDriver",
					Failure = "NoProcessorDriverRecord"
				};
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception ex)
		{
			return new DeviceNameModel
			{
				Source = "Win32_PnPSignedDriver",
				Failure = ex.GetType().Name
			};
		}
	}
}
