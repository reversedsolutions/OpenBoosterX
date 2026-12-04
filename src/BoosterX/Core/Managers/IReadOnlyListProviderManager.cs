using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class IReadOnlyListProviderManager : IReadOnlyListProvider2
{
	private readonly IReadOnlyListProvider _readOnlyListProvider;

	public IReadOnlyListProviderManager(IReadOnlyListProvider readOnlyListProvider)
	{
		_readOnlyListProvider = readOnlyListProvider ?? throw new ArgumentNullException("registryHelper");
	}

	public Task<IReadOnlyList<DeviceIdModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{
		return ResolveReadOnlyListAsync2(cancellationToken, flag: false);
	}

	Task<IReadOnlyList<DeviceIdModel>> IReadOnlyListProvider2.ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{

		return this.ResolveReadOnlyListAsync(cancellationToken);
	}

	internal Task<IReadOnlyList<DeviceIdModel>> ResolveReadOnlyListAsyncCancellationToken(CancellationToken cancellationToken)
	{
		return ResolveReadOnlyListAsync2(cancellationToken, flag: true);
	}

	private async Task<IReadOnlyList<DeviceIdModel>> ResolveReadOnlyListAsync2(CancellationToken cancellationToken, bool flag)
	{
		List<DeviceIdModel> list = new List<DeviceIdModel>();
		List<ManufacturerModel2> manufacturerModel;
		try
		{
			manufacturerModel = RegistryService2.GetInstance().GetManufacturerModel2();
			AppLogger.Info($"MSI enumerator pulled {manufacturerModel.Count} devices from DevicesUtils");
		}
		catch (Exception ex)
		{
			AppLogger.Error("Failed to obtain device snapshot for MSI enumeration", ex);
			if (flag)
			{
				throw new InvalidOperationException("Failed to obtain device snapshot for MSI enumeration.", ex);
			}
			return list;
		}
		List<ManufacturerModel2> list2 = manufacturerModel.Where((ManufacturerModel2 manufacturerMo5) => manufacturerMo5?.GetFlag() ?? false).ToList();
		int num = 0;
		int num2 = manufacturerModel.Count - list2.Count;
		if (num2 > 0)
		{
			AppLogger.Debug($"Skipping {num2} devices without MSI support");
		}
		foreach (ManufacturerModel2 item in list2)
		{
			cancellationToken.ThrowIfCancellationRequested();
			try
			{
				AppLogger.Debug("Building MSI state for " + item.Id + " (" + item.Name + ")");
				DeviceIdModel deviceIdModel = await ResolveDeviceIdModelAsync(item, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (!deviceIdModel.SupportsMsi && !deviceIdModel.SupportsMsiX)
				{
					AppLogger.Debug("Device " + item.Id + " does not expose MSI capabilities after inspection, skipping");
				}
				else
				{
					list.Add(deviceIdModel);
				}
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception exception)
			{
				num++;
				AppLogger.WarnString("Failed to build MSI state for " + item?.Id, exception);
			}
		}
		if (flag && list2.Count > 0 && num == list2.Count)
		{
			throw new InvalidOperationException("Failed to build MSI state for all supported devices.");
		}
		AppLogger.Info($"MSI enumeration completed. {list.Count} devices ready for UI");
		return list;
	}

	private async Task<DeviceIdModel> ResolveDeviceIdModelAsync(ManufacturerModel2 manufacturerModel2, CancellationToken cancellationToken)
	{
		string text = FormatTextString(manufacturerModel2.Id);
		string text2 = FormatText2(manufacturerModel2.Id);
		List<string> list = new List<string>();
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		string currentAffinityMask = "0";
		int currentPriority = 0;
		bool requiresReboot = false;
		bool flag = false;
		try
		{
			list.Add(text);
			object obj = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "MSISupported", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			object obj2 = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "MessageNumberLimit", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			object obj3 = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text, "InterruptTypeOverride", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			dictionary[FormatText(text, "MSISupported")] = obj?.ToString();
			dictionary[FormatText(text, "MessageNumberLimit")] = obj2?.ToString();
			dictionary[FormatText(text, "InterruptTypeOverride")] = obj3?.ToString();
			if (obj2 is int)
			{
				int num = (int)obj2;
				if (num > 1)
				{
					flag = true;
				}
			}
		}
		catch (Exception ex)
		{
			dictionary[FormatText(text, "Error")] = ex.Message;
			AppLogger.WarnString("Failed to read MSI registry values for " + manufacturerModel2?.Id, ex);
		}
		try
		{
			list.Add(text2);
			object obj2 = await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text2, "AssignmentSetOverride", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (obj2 is byte[] array && array.Length != 0)
			{
				if (array.Length >= 8)
				{
					currentAffinityMask = BitConverter.ToUInt64(array, 0).ToString("X");
				}
				else
				{
					byte[] array2 = new byte[8];
					Array.Copy(array, array2, array.Length);
					currentAffinityMask = BitConverter.ToUInt64(array2, 0).ToString("X");
				}
			}
			if (await _readOnlyListProvider.LoadAsync(RegistryHive.LocalMachine, text2, "DevicePriority", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false) is int num2)
			{
				currentPriority = num2;
			}
			string key = FormatText(text2, "AssignmentSetOverride");
			string value = ((obj2 == null) ? string.Empty : ((obj2 is byte[] array3) ? BitConverter.ToString(array3).Replace("-", string.Empty) : obj2.ToString()));
			dictionary[key] = value;
			dictionary[FormatText(text2, "DevicePriority")] = currentPriority.ToString();
		}
		catch (IOException)
		{
			currentAffinityMask = "0";
		}
		catch (UnauthorizedAccessException)
		{
			requiresReboot = true;
			AppLogger.Warn("Affinity policy registry requires elevated permissions for " + manufacturerModel2?.Id);
		}
		catch (Exception ex4)
		{
			dictionary[FormatText(text2, "Error")] = ex4.Message;
			AppLogger.WarnString("Failed to read affinity policy for " + manufacturerModel2?.Id, ex4);
		}
		bool flag2;
		MsiXMode currentMode = ((!(flag2 = manufacturerModel2.GetFlag())) ? MsiXMode.Legacy : ((!manufacturerModel2.GetFlag2()) ? MsiXMode.Msi : MsiXMode.Legacy));
		if (flag)
		{
			currentMode = (manufacturerModel2.GetFlag2() ? MsiXMode.Legacy : MsiXMode.MsiX);
		}
		return new DeviceIdModel
		{
			DeviceId = Guid.NewGuid(),
			DeviceInstancePath = manufacturerModel2.Id,
			Name = (string.IsNullOrWhiteSpace(manufacturerModel2.Name) ? manufacturerModel2.DriverName : manufacturerModel2.Name),
			Vendor = (string.IsNullOrWhiteSpace(manufacturerModel2.Manufacturer) ? "Unknown" : manufacturerModel2.Manufacturer),
			DeviceClass = manufacturerModel2.GetText(),
			IconKey = manufacturerModel2.GetText2(),
			CurrentMode = currentMode,
			CurrentAffinityMask = currentAffinityMask,
			CurrentPriority = currentPriority,
			SupportsMsi = flag2,
			SupportsMsiX = (flag2 && flag),
			SupportsLegacy = true,
			RequiresReboot = requiresReboot,
			RegistryPaths = list,
			RegistryValues = dictionary,
			LogicalProcessorCount = Environment.ProcessorCount
		};
	}

	private static string FormatText(string value, string text)
	{
		return value + "\\" + text;
	}

	private static string FormatTextString(string value)
	{
		return "SYSTEM\\CurrentControlSet\\Enum\\" + value + "\\Device Parameters\\Interrupt Management\\MessageSignaledInterruptProperties";
	}

	private static string FormatText2(string value)
	{
		return "SYSTEM\\CurrentControlSet\\Enum\\" + value + "\\Device Parameters\\Interrupt Management\\Affinity Policy";
	}
}
