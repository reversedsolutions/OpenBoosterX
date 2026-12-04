using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class IReadOnlyListProviderManager2 : IReadOnlyListProvider3
{
	private static class SubEntry
	{
	}

	private readonly IReadOnlyListProvider _readOnlyListProvider;

	private readonly Func<bool> _factory;

	public IReadOnlyListProviderManager2(IReadOnlyListProvider readOnlyListProvider, Func<bool> selector = null)
	{
		_readOnlyListProvider = readOnlyListProvider ?? throw new ArgumentNullException("registry");
		_factory = selector ?? new Func<bool>(CreateBoolean);
	}

	public async Task<IReadOnlyList<ExecutableNameModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{
		List<ExecutableNameModel> list = new List<ExecutableNameModel>();
		foreach (var (flag, registryView) in CreateValueTuple())
		{
			foreach (string item in await _readOnlyListProvider.CreateReadOnlyListAsync(RegistryHive.LocalMachine, "SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (!string.Equals(item, "SilentProcessExit", StringComparison.OrdinalIgnoreCase))
				{
					ExecutableNameModel executableNameModel = await ResolveExecutableNameModelAsyncString(item, flag, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					if (executableNameModel != null)
					{
						list.Add(executableNameModel);
					}
				}
			}
		}
		return list.OrderBy((ExecutableNameModel executableName21) => executableName21.ExecutableName, StringComparer.OrdinalIgnoreCase).ToList();
	}

	Task<IReadOnlyList<ExecutableNameModel>> IReadOnlyListProvider3.ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{

		return this.ResolveReadOnlyListAsync(cancellationToken);
	}

	public Task<ExecutableNameModel> ResolveExecutableNameModelAsync(string value, bool flag, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException(LocalizationService.GetString("IFEO_ErrorExecutableNameMissing"), "exeName");
		}
		RegistryView registryView = ResolveRegistryView(flag);
		return ResolveExecutableNameModelAsyncString(value, flag, registryView, cancellationToken);
	}

	Task<ExecutableNameModel> IReadOnlyListProvider3.ResolveExecutableNameModelAsync(string value, bool flag, CancellationToken cancellationToken)
	{

		return this.ResolveExecutableNameModelAsync(value, flag, cancellationToken);
	}

	public async Task ApplyExecutableNameModelAsync(ExecutableNameModel executableNameModel, CancellationToken cancellationToken)
	{
		if (executableNameModel == null)
		{
			throw new ArgumentNullException("entry");
		}
		if (!LicenseStateStore.IsProActive())
		{
			throw new InvalidOperationException(LocalizationService.GetString("prorequired"));
		}
		RunAction();
		RegistryView registryView = ResolveRegistryView(executableNameModel.IsFromWow6432Node);
		string text = FormatText(executableNameModel.ExecutableName);
		if (!string.IsNullOrWhiteSpace(executableNameModel.Debugger))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "Debugger", executableNameModel.Debugger, RegistryValueKind.String, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "Debugger", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		ulong valueOrDefault = executableNameModel.GlobalFlag.GetValueOrDefault();
		valueOrDefault = UInt64Helper.CalculateValue(valueOrDefault, 512uL, executableNameModel.SilentExit?.IsEnabled ?? false);
		if (valueOrDefault != 0L)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "GlobalFlag", (int)valueOrDefault, RegistryValueKind.DWord, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			executableNameModel.GlobalFlag = valueOrDefault;
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "GlobalFlag", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			executableNameModel.GlobalFlag = null;
		}
		await ApplyExecutableNameModelAsync2(executableNameModel, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await ApplyExecutableNameModelAsync4(executableNameModel, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await ApplyExecutableNameModelAsync6(executableNameModel, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task IReadOnlyListProvider3.ApplyExecutableNameModelAsync(ExecutableNameModel executableNameModel, CancellationToken cancellationToken)
	{

		return this.ApplyExecutableNameModelAsync(executableNameModel, cancellationToken);
	}

	public async Task UpdateAsync(string value, bool flag, CancellationToken cancellationToken)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException(LocalizationService.GetString("IFEO_ErrorExecutableNameMissing"), "exeName");
		}
		RunAction();
		RegistryView registryView = ResolveRegistryView(flag);
		string text = FormatText(value);
		await _readOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive.LocalMachine, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		string text2 = FormatTextString(value);
		await _readOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive.LocalMachine, text2, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _readOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive.LocalMachine, FormatText2(value), registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task IReadOnlyListProvider3.UpdateAsync(string value, bool flag, CancellationToken cancellationToken)
	{

		return this.UpdateAsync(value, flag, cancellationToken);
	}

	public async Task<ExecutableNameModel> ResolveExecutableNameModelAsync2(ExecutableNameModel executableNameModel, string text, bool flag2, CancellationToken cancellationToken)
	{
		if (executableNameModel == null)
		{
			throw new ArgumentNullException("source");
		}
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException(LocalizationService.GetString("IFEO_ErrorNameMissing"), "newExeName");
		}
		ExecutableNameModel executableNameModel2 = executableNameModel.GetExecutableNameModel();
		executableNameModel2.ExecutableName = text;
		executableNameModel2.IsFromWow6432Node = flag2;
		await ApplyExecutableNameModelAsync(executableNameModel2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return executableNameModel2;
	}

	Task<ExecutableNameModel> IReadOnlyListProvider3.ResolveExecutableNameModelAsync2(ExecutableNameModel executableNameModel, string text, bool flag2, CancellationToken cancellationToken)
	{

		return this.ResolveExecutableNameModelAsync2(executableNameModel, text, flag2, cancellationToken);
	}

	private async Task<ExecutableNameModel> ResolveExecutableNameModelAsyncString(string value, bool flag, RegistryView registryView, CancellationToken cancellationToken)
	{
		string text = FormatText(value);
		if (!(await _readOnlyListProvider.CreateBooleanAsync(RegistryHive.LocalMachine, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			return null;
		}
		ExecutableNameModel executableNameModel = new ExecutableNameModel
		{
			ExecutableName = value,
			IsFromWow6432Node = flag
		};
		string text2 = (await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "Debugger", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) as string;
		executableNameModel.Debugger = text2 ?? string.Empty;
		object obj = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "GlobalFlag", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (obj != null)
		{
			ulong num = UInt64Helper.CalculateValue2(obj);
			executableNameModel.GlobalFlag = ((num == 0L) ? null : new ulong?(num));
		}
		await ApplyExecutableNameModelAsyncExecutableNameModel(executableNameModel, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await ApplyExecutableNameModelAsync3(executableNameModel, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await ApplyExecutableNameModelAsync5(executableNameModel, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		return executableNameModel;
	}

	private async Task ApplyExecutableNameModelAsyncExecutableNameModel(ExecutableNameModel executableNameModel, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		object value = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "MitigationOptions", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		object value2 = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "MitigationAuditOptions", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ulong num = UInt64Helper.CalculateValue2(value);
		ulong num2 = UInt64Helper.CalculateValue2(value2);
		DepEnableModel depEnableModel = executableNameModel.Mitigations ?? new DepEnableModel();
		depEnableModel.DepEnable = UInt64Helper.IsValidUInt64(num, 1uL) || UInt64Helper.IsValidUInt64(num2, 1uL);
		depEnableModel.DepAtlThunkDisable = UInt64Helper.IsValidUInt64(num, 2uL) || UInt64Helper.IsValidUInt64(num2, 2uL);
		depEnableModel.SehopEnable = UInt64Helper.IsValidUInt64(num, 4uL) || UInt64Helper.IsValidUInt64(num2, 4uL);
		depEnableModel.ForceRelocateImages = UInt64Helper.IsValidUInt64(num, 256uL);
		depEnableModel.BottomUpAslr = UInt64Helper.IsValidUInt64(num, 65536uL);
		depEnableModel.HighEntropyAslr = UInt64Helper.IsValidUInt64(num, 1048576uL);
		depEnableModel.StrictHandleChecks = UInt64Helper.IsValidUInt64(num, 16777216uL);
		depEnableModel.DisableWin32k = UInt64Helper.IsValidUInt64(num, 268435456uL);
		depEnableModel.DisableExtensionPoints = UInt64Helper.IsValidUInt64(num, 4294967296uL);
		depEnableModel.DisableDynamicCode = UInt64Helper.IsValidUInt64(num, 68719476736uL);
		depEnableModel.ControlFlowGuard = UInt64Helper.IsValidUInt64(num, 1099511627776uL);
		depEnableModel.AuditOnly = num2 != 0L && num == 0L;
		executableNameModel.Mitigations = depEnableModel;
	}

	private async Task ApplyExecutableNameModelAsync2(ExecutableNameModel executableNameModel, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		DepEnableModel depEnableModel = executableNameModel.Mitigations ?? new DepEnableModel();
		ulong value = UInt64Helper.CalculateValue(0uL, 1uL, depEnableModel.DepEnable);
		value = UInt64Helper.CalculateValue(value, 2uL, depEnableModel.DepAtlThunkDisable);
		value = UInt64Helper.CalculateValue(value, 4uL, depEnableModel.SehopEnable);
		value = UInt64Helper.CalculateValue(value, 256uL, depEnableModel.ForceRelocateImages);
		value = UInt64Helper.CalculateValue(value, 65536uL, depEnableModel.BottomUpAslr);
		value = UInt64Helper.CalculateValue(value, 1048576uL, depEnableModel.HighEntropyAslr);
		value = UInt64Helper.CalculateValue(value, 16777216uL, depEnableModel.StrictHandleChecks);
		value = UInt64Helper.CalculateValue(value, 268435456uL, depEnableModel.DisableWin32k);
		value = UInt64Helper.CalculateValue(value, 4294967296uL, depEnableModel.DisableExtensionPoints);
		value = UInt64Helper.CalculateValue(value, 68719476736uL, depEnableModel.DisableDynamicCode);
		value = UInt64Helper.CalculateValue(value, 1099511627776uL, depEnableModel.ControlFlowGuard);
		ulong num = (depEnableModel.AuditOnly ? value : 0uL);
		if (value != 0L && !depEnableModel.AuditOnly)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "MitigationOptions", (long)value, RegistryValueKind.QWord, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "MitigationOptions", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (num == 0L)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "MitigationAuditOptions", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "MitigationAuditOptions", (long)num, RegistryValueKind.QWord, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task ApplyExecutableNameModelAsync3(ExecutableNameModel executableNameModel, RegistryView registryView, CancellationToken cancellationToken)
	{
		string text = FormatTextString(executableNameModel.ExecutableName);
		bool flag = await _readOnlyListProvider.CreateBooleanAsync(RegistryHive.LocalMachine, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!flag)
		{
			string text2 = FormatText2(executableNameModel.ExecutableName);
			if (await _readOnlyListProvider.CreateBooleanAsync(RegistryHive.LocalMachine, text2, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
			{
				text = text2;
				flag = true;
			}
		}
		bool isEnabled = UInt64Helper.IsValidUInt64(executableNameModel.GlobalFlag.GetValueOrDefault(), 512uL);
		if (!flag)
		{
			executableNameModel.SilentExit = new IsEnabledModel
			{
				IsEnabled = isEnabled
			};
			return;
		}
		IsEnabledModel isEnabledModel = executableNameModel.SilentExit ?? new IsEnabledModel();
		isEnabledModel.IsEnabled = isEnabled;
		IsEnabledModel isEnabledModel2 = isEnabledModel;
		isEnabledModel2.ReportingMode = ResolveInt32(await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "ReportingMode", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
		isEnabledModel2 = isEnabledModel;
		isEnabledModel2.MonitorProcess = ((await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "MonitorProcess", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) as string) ?? string.Empty;
		isEnabledModel2 = isEnabledModel;
		isEnabledModel2.Debugger = ((await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "Debugger", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) as string) ?? string.Empty;
		isEnabledModel2 = isEnabledModel;
		isEnabledModel2.TimeoutSeconds = ResolveInt32(await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "Timeout", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false));
		isEnabledModel2 = isEnabledModel;
		string text3 = (await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "LocalDumpFolder", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) as string;
		if (text3 == null)
		{
			text3 = ((await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "DumpFolder", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)) as string) ?? string.Empty;
		}
		isEnabledModel2.DumpFolder = text3;
		executableNameModel.SilentExit = isEnabledModel;
	}

	private async Task ApplyExecutableNameModelAsync4(ExecutableNameModel executableNameModel, RegistryView registryView, CancellationToken cancellationToken)
	{
		IsEnabledModel silentExit = executableNameModel.SilentExit;
		if (silentExit == null || !silentExit.IsEnabled)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive.LocalMachine, FormatTextString(executableNameModel.ExecutableName), registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await _readOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive.LocalMachine, FormatText2(executableNameModel.ExecutableName), registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		string text = FormatTextString(executableNameModel.ExecutableName);
		await _readOnlyListProvider.ApplyRegistryHiveAsync3(RegistryHive.LocalMachine, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await _readOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive.LocalMachine, FormatText2(executableNameModel.ExecutableName), registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		if (!silentExit.ReportingMode.HasValue)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "ReportingMode", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "ReportingMode", silentExit.ReportingMode.Value, RegistryValueKind.DWord, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (string.IsNullOrWhiteSpace(silentExit.MonitorProcess))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "MonitorProcess", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "MonitorProcess", silentExit.MonitorProcess, RegistryValueKind.String, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (string.IsNullOrWhiteSpace(silentExit.Debugger))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "Debugger", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "Debugger", silentExit.Debugger, RegistryValueKind.String, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!silentExit.TimeoutSeconds.HasValue)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "Timeout", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "Timeout", silentExit.TimeoutSeconds.Value, RegistryValueKind.DWord, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!string.IsNullOrWhiteSpace(silentExit.DumpFolder))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "LocalDumpFolder", silentExit.DumpFolder, RegistryValueKind.ExpandString, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "DumpFolder", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "LocalDumpFolder", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "DumpFolder", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task ApplyExecutableNameModelAsync5(ExecutableNameModel executableNameModel, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		string text2 = text + "\\\\PerfOptions";
		if (!(await _readOnlyListProvider.CreateBooleanAsync(RegistryHive.LocalMachine, text2, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false)))
		{
			executableNameModel.PerfOptions = new CpuPriorityModel();
			return;
		}
		CpuPriorityModel cpuPriorityModel = executableNameModel.PerfOptions ?? new CpuPriorityModel();
		CpuPriorityModel cpuPriorityModel2 = cpuPriorityModel;
		object obj = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text2, "CpuPriorityClass", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		CpuPriorityModel cpuPriorityModel3 = cpuPriorityModel2;
		string text3;
		if (obj != null)
		{
			text3 = obj.ToString();
			if (text3 != null)
			{
				goto IL_019f;
			}
		}
		text3 = string.Empty;
		goto IL_019f;
		IL_0315:
		object cpuPriorityModel4;
		string text4;
		((CpuPriorityModel)cpuPriorityModel4).PagePriority = (string)text4;
		executableNameModel.PerfOptions = cpuPriorityModel;
		return;
		IL_025a:
		object cpuPriorityModel5;
		string text5;
		((CpuPriorityModel)cpuPriorityModel5).IoPriority = (string)text5;
		cpuPriorityModel2 = cpuPriorityModel;
		obj = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text2, "PagePriority", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		cpuPriorityModel4 = cpuPriorityModel2;
		if (obj != null)
		{
			text4 = obj.ToString();
			if (text4 != null)
			{
				goto IL_0315;
			}
		}
		text4 = string.Empty;
		goto IL_0315;
		IL_019f:
		cpuPriorityModel3.CpuPriority = text3;
		cpuPriorityModel2 = cpuPriorityModel;
		obj = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text2, "IoPriority", registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		cpuPriorityModel5 = cpuPriorityModel2;
		if (obj != null)
		{
			text5 = obj.ToString();
			if (text5 != null)
			{
				goto IL_025a;
			}
		}
		text5 = string.Empty;
		goto IL_025a;
	}

	private async Task ApplyExecutableNameModelAsync6(ExecutableNameModel executableNameModel, string text, RegistryView registryView, CancellationToken cancellationToken)
	{
		CpuPriorityModel cpuPriorityModel = executableNameModel.PerfOptions ?? new CpuPriorityModel();
		bool num = !string.IsNullOrWhiteSpace(cpuPriorityModel.CpuPriority) || !string.IsNullOrWhiteSpace(cpuPriorityModel.IoPriority) || !string.IsNullOrWhiteSpace(cpuPriorityModel.PagePriority);
		string text2 = text + "\\\\PerfOptions";
		if (!num)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync4(RegistryHive.LocalMachine, text2, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			return;
		}
		await _readOnlyListProvider.ApplyRegistryHiveAsync3(RegistryHive.LocalMachine, text2, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await UpdateAsyncString(text2, "CpuPriorityClass", cpuPriorityModel.CpuPriority, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await UpdateAsyncString(text2, "IoPriority", cpuPriorityModel.IoPriority, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await UpdateAsyncString(text2, "PagePriority", cpuPriorityModel.PagePriority, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task UpdateAsyncString(string value, string text, string text2, RegistryView registryView, CancellationToken cancellationToken)
	{
		int result;
		if (string.IsNullOrWhiteSpace(text2))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, value, text, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (int.TryParse(text2, out result))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, value, text, result, RegistryValueKind.DWord, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, value, text, text2, RegistryValueKind.String, registryView, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static IEnumerable<(bool wow, RegistryView view)> CreateValueTuple()
	{
		if (Environment.Is64BitOperatingSystem)
		{
			yield return (false, RegistryView.Registry64);
			yield return (true, RegistryView.Registry32);
		}
		else
		{
			yield return (false, RegistryView.Registry32);
		}
	}

	private static RegistryView ResolveRegistryView(bool enabled)
	{
		if (!Environment.Is64BitOperatingSystem)
		{
			return RegistryView.Registry32;
		}
		if (!enabled)
		{
			return RegistryView.Registry64;
		}
		return RegistryView.Registry32;
	}

	private static string FormatText(string value)
	{
		return "SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options\\" + value;
	}

	private static string FormatTextString(string value)
	{
		return "SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\SilentProcessExit\\" + value;
	}

	private static string FormatText2(string value)
	{
		return "SOFTWARE\\\\Microsoft\\\\Windows NT\\\\CurrentVersion\\\\Image File Execution Options\\\\SilentProcessExit\\" + value;
	}

	private static int? ResolveInt32(object value)
	{
		if (value != null)
		{
			if (value is int value2)
			{
				return value2;
			}
			if (value is uint value3)
			{
				return (int)value3;
			}
			if (value is string s && int.TryParse(s, out var result))
			{
				return result;
			}
			return null;
		}
		return null;
	}

	private void RunAction()
	{
		if (!_factory())
		{
			throw new UnauthorizedAccessException(LocalizationService.GetString("IFEO_AdminRequired"));
		}
	}

	private static bool CreateBoolean()
	{
		using WindowsIdentity ntIdentity = WindowsIdentity.GetCurrent();
		return new WindowsPrincipal(ntIdentity).IsInRole(WindowsBuiltInRole.Administrator);
	}
}
