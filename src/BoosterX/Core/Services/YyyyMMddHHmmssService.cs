using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StoreX;
using BoosterX.UI;
using Microsoft.Win32;

namespace BoosterX.Core;

public sealed class YyyyMMddHHmmssService : IYyyyMMddHHmmss
{
	private readonly IReadOnlyListProvider2 _readOnlyListProvider2;

	private readonly IReadOnlyListProvider _readOnlyListProvider;

	private readonly string _name;

	private readonly string _name2;

	private readonly object _syncRoot = new object();

	private string _text;

	public YyyyMMddHHmmssService(IReadOnlyListProvider2 readOnlyListProvider2, IReadOnlyListProvider readOnlyListProvider, Func<bool> selector = null, string text3 = null, string text4 = null)
	{
		_readOnlyListProvider2 = readOnlyListProvider2 ?? throw new ArgumentNullException("enumerator");
		_readOnlyListProvider = readOnlyListProvider ?? throw new ArgumentNullException("registryHelper");
		_name = text3 ?? DisabledDevicesService.Text21;
		_name2 = text4 ?? Path.Combine(DisabledDevicesService.Text27, "MsiMode.log");
	}

	public Task<IReadOnlyList<DeviceIdModel>> ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{
		AppLogger.Info("Detecting MSI capable devices");
		return _readOnlyListProvider2.ResolveReadOnlyListAsync(cancellationToken);
	}

	Task<IReadOnlyList<DeviceIdModel>> IYyyyMMddHHmmss.ResolveReadOnlyListAsync(CancellationToken cancellationToken)
	{

		return this.ResolveReadOnlyListAsync(cancellationToken);
	}

	public Task<RequiresRebootModel> ResolveRequiresRebootModelAsync(IEnumerable<DesiredModeModel> items, CancellationToken cancellationToken)
	{
		if (items == null)
		{
			throw new ArgumentNullException("requests");
		}
		List<DesiredModeModel> list = items.Where((DesiredModeModel desiredModeMod15) => desiredModeMod15 != null && desiredModeMod15.GetFlag() && desiredModeMod15.GetDeviceIdModel() != null).ToList();
		AppLogger.Info($"Building MSI preview for {list.Count} change(s)");
		return Task.Run(delegate
		{
			List<RequiresRebootModel2> list2 = new List<RequiresRebootModel2>();
			bool requiresReboot = false;
			foreach (DesiredModeModel item in list)
			{
				cancellationToken.ThrowIfCancellationRequested();
				RequiresRebootModel2 requiresRebootModel = new RequiresRebootModel2();
				requiresRebootModel.SetText(item.GetDeviceIdModel().Name);
				requiresRebootModel.SetTextString(item.GetDeviceIdModel().DeviceInstancePath);
				requiresRebootModel.SetMsiXMode(item.GetDeviceIdModel().CurrentMode);
				requiresRebootModel.SetMsiXMode2(item.DesiredMode);
				requiresRebootModel.SetText2(item.GetDeviceIdModel().CurrentAffinityMask);
				requiresRebootModel.SetText3(item.GetText());
				requiresRebootModel.SetNumber(item.GetDeviceIdModel().CurrentPriority);
				requiresRebootModel.SetNumberInt32(item.DesiredPriority);
				requiresRebootModel.SetReadOnlyList(item.GetDeviceIdModel().RegistryPaths);
				requiresRebootModel.SetReadOnlyDictionary(item.GetReadOnlyDictionary());
				requiresRebootModel.RequiresReboot = item.GetDeviceIdModel().RequiresReboot;
				RequiresRebootModel2 requiresRebootModel2 = requiresRebootModel;
				if (requiresRebootModel2.RequiresReboot)
				{
					requiresReboot = true;
				}
				list2.Add(requiresRebootModel2);
				AppLogger.Debug($"Preview prepared for {requiresRebootModel2.GetText()}: mode {requiresRebootModel2.GetMsiXMode()} -> {requiresRebootModel2.GetMsiXMode2()}, affinity {requiresRebootModel2.GetText3()} -> {requiresRebootModel2.GetText4()}");
			}
			string summary = ((list2.Count == 0) ? string.Empty : $"{list2.Count} changes ready");
			RequiresRebootModel requiresRebootModel3 = new RequiresRebootModel();
			requiresRebootModel3.SetReadOnlyList(list2);
			requiresRebootModel3.RequiresReboot = requiresReboot;
			requiresRebootModel3.Summary = summary;
			return requiresRebootModel3;
		}, cancellationToken);
	}

	Task<RequiresRebootModel> IYyyyMMddHHmmss.ResolveRequiresRebootModelAsync(IEnumerable<DesiredModeModel> items, CancellationToken cancellationToken)
	{

		return this.ResolveRequiresRebootModelAsync(items, cancellationToken);
	}

	public async Task<RequiresRebootModel3> ResolveRequiresRebootModel3Async(IEnumerable<DesiredModeModel> items, CancellationToken cancellationToken)
	{
		if (items == null)
		{
			throw new ArgumentNullException("requests");
		}
		List<DesiredModeModel> list2 = items.Where((DesiredModeModel desiredModeMod16) => desiredModeMod16 != null && desiredModeMod16.GetFlag() && desiredModeMod16.GetDeviceIdModel() != null).ToList();
		if (list2.Count == 0)
		{
			RequiresRebootModel3 requiresRebootModel = new RequiresRebootModel3();
			requiresRebootModel.SetFlag(enabled: true);
			requiresRebootModel.Message = "MSI_NoChanges";
			requiresRebootModel.SetReadOnlyList(Array.Empty<MessageModel3>());
			requiresRebootModel.SetReadOnlyListDeviceIdModel(Array.Empty<DeviceIdModel>());
			return requiresRebootModel;
		}
		Directory.CreateDirectory(_name);
		Directory.CreateDirectory(Path.GetDirectoryName(_name2));
		List<DeviceIdModel> list = list2.Select((DesiredModeModel desiredModeMod17) => desiredModeMod17.GetDeviceIdModel()).ToList();
		string text = Path.Combine(_name, $"msi_{DateTime.Now:yyyyMMdd_HHmmss}.json");
		AppLogger.Info($"Applying MSI changes for {list2.Count} device(s). Backup will be stored at {text}");
		await Task.Run(delegate
		{
			string contents = JsonConvert.FormatText13(list, (JsonSerializerResult3)1);
			File.WriteAllText(text, contents, Encoding.UTF8);
		}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		List<MessageModel3> list3 = new List<MessageModel3>();
		List<DeviceIdModel> list4 = new List<DeviceIdModel>();
		bool flag = false;
		try
		{
			foreach (DesiredModeModel item in list2)
			{
				cancellationToken.ThrowIfCancellationRequested();
				(bool, MessageModel3, DeviceIdModel) tuple = await ResolveValueTupleAsync(item, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				list3.Add(tuple.Item2);
				if (tuple.Item1)
				{
					flag |= tuple.Item3.RequiresReboot;
					list4.Add(tuple.Item3);
					continue;
				}
				await UpdateAsync("Rollback triggered after failure on " + item.GetDeviceIdModel().Name + ": " + tuple.Item2.Message, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				AppLogger.Warn("Applying MSI settings failed for " + item.GetDeviceIdModel().Name + ", initiating rollback");
				await CleanupResourcesAsync(list, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				RequiresRebootModel3 requiresRebootModel2 = new RequiresRebootModel3();
				requiresRebootModel2.SetFlag(enabled: false);
				requiresRebootModel2.Message = "MSI_StatusApplyFailed";
				requiresRebootModel2.SetTextString(tuple.Item2.Message);
				requiresRebootModel2.SetReadOnlyList(list3);
				requiresRebootModel2.SetReadOnlyListDeviceIdModel(list);
				requiresRebootModel2.SetText(text);
				requiresRebootModel2.RequiresReboot = true;
				return requiresRebootModel2;
			}
			lock (_syncRoot)
			{
				_text = text;
			}
			await UpdateAsync($"MSI apply completed for {list4.Count} devices", cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AppLogger.Info($"MSI apply completed successfully for {list4.Count} device(s)");
			RequiresRebootModel3 requiresRebootModel3 = new RequiresRebootModel3();
			requiresRebootModel3.SetFlag(enabled: true);
			requiresRebootModel3.Message = "MSI_ApplySuccess";
			requiresRebootModel3.SetReadOnlyList(list3);
			requiresRebootModel3.SetReadOnlyListDeviceIdModel(list4);
			requiresRebootModel3.SetText(text);
			requiresRebootModel3.RequiresReboot = flag;
			return requiresRebootModel3;
		}
		catch (Exception ex)
		{
			await UpdateAsync($"Exception during apply: {ex}", cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AppLogger.Error("Unexpected exception while applying MSI settings", ex);
			await CleanupResourcesAsync(list, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			RequiresRebootModel3 requiresRebootModel4 = new RequiresRebootModel3();
			requiresRebootModel4.SetFlag(enabled: false);
			requiresRebootModel4.Message = "MSI_StatusApplyFailed";
			requiresRebootModel4.SetTextString(ex.Message);
			requiresRebootModel4.SetReadOnlyList(list3);
			requiresRebootModel4.SetReadOnlyListDeviceIdModel(list);
			requiresRebootModel4.SetText(text);
			requiresRebootModel4.RequiresReboot = true;
			return requiresRebootModel4;
		}
	}

	Task<RequiresRebootModel3> IYyyyMMddHHmmss.ResolveRequiresRebootModel3Async(IEnumerable<DesiredModeModel> items, CancellationToken cancellationToken)
	{

		return this.ResolveRequiresRebootModel3Async(items, cancellationToken);
	}

	public async Task<RequiresRebootModel3> ResolveRequiresRebootModel3Async2(CancellationToken cancellationToken)
	{
		string text;
		lock (_syncRoot)
		{
			text = _text;
		}
		if (string.IsNullOrEmpty(text) || !File.Exists(text))
		{
			AppLogger.Warn("Rollback requested but no backup is available");
			RequiresRebootModel3 requiresRebootModel = new RequiresRebootModel3();
			requiresRebootModel.SetFlag(enabled: false);
			requiresRebootModel.Message = "MSI_StatusRollbackNoBackup";
			requiresRebootModel.SetReadOnlyList(Array.Empty<MessageModel3>());
			requiresRebootModel.SetReadOnlyListDeviceIdModel(Array.Empty<DeviceIdModel>());
			return requiresRebootModel;
		}
		List<DeviceIdModel> list = await Task.Run(() => JsonConvert.DeserializeObject<List<DeviceIdModel>>(File.ReadAllText(text, Encoding.UTF8)) ?? new List<DeviceIdModel>(), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await CleanupResourcesAsync(list, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		await UpdateAsync("Rollback executed from " + text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		AppLogger.Info("Rollback executed using snapshot " + text);
		RequiresRebootModel3 requiresRebootModel2 = new RequiresRebootModel3();
		requiresRebootModel2.SetFlag(enabled: true);
		requiresRebootModel2.Message = "MSI_RollbackCompleted";
		requiresRebootModel2.SetReadOnlyList(Array.Empty<MessageModel3>());
		requiresRebootModel2.SetReadOnlyListDeviceIdModel(list);
		requiresRebootModel2.SetText(text);
		requiresRebootModel2.RequiresReboot = true;
		return requiresRebootModel2;
	}

	Task<RequiresRebootModel3> IYyyyMMddHHmmss.ResolveRequiresRebootModel3Async2(CancellationToken cancellationToken)
	{

		return this.ResolveRequiresRebootModel3Async2(cancellationToken);
	}

	private async Task<(bool, MessageModel3, DeviceIdModel)> ResolveValueTupleAsync(DesiredModeModel desiredModeModel, CancellationToken cancellationToken)
	{
		MessageModel3 messageModel = new MessageModel3();
		messageModel.SetText(desiredModeModel.GetDeviceIdModel().Name);
		messageModel.SetTextString(desiredModeModel.GetDeviceIdModel().DeviceInstancePath);
		messageModel.SetText2("Apply");
		messageModel.SetFlag(enabled: false);
		MessageModel3 messageModel2 = messageModel;
		try
		{
			AppLogger.Debug($"Applying MSI mode {desiredModeModel.DesiredMode} for {desiredModeModel.GetDeviceIdModel().Name}");
			await Task.Delay(25, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			IReadOnlyList<string> registryPaths = desiredModeModel.GetDeviceIdModel().RegistryPaths;
			string text;
			if (registryPaths != null)
			{
				text = registryPaths.FirstOrDefault();
				if (text != null)
				{
					goto IL_0160;
				}
			}
			text = string.Empty;
			goto IL_0160;
			IL_01c9:
			object obj;
			string text2 = (string)obj;
			if (!string.IsNullOrEmpty(text2))
			{
				if (!string.IsNullOrEmpty(desiredModeModel.GetText()) && ulong.TryParse(desiredModeModel.GetText(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
				{
					byte[] bytes = BitConverter.GetBytes(result);
					await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text2, "AssignmentSetOverride", bytes, RegistryValueKind.Binary, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text2, "DevicePriority", desiredModeModel.DesiredPriority, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			string text3;
			if (!string.IsNullOrEmpty(text3))
			{
				int num = ((desiredModeModel.DesiredMode != MsiXMode.Legacy) ? 1 : 0);
				await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text3, "MSISupported", num, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			messageModel2.SetFlag(enabled: true);
			messageModel2.Message = "Applied";
			DeviceIdModel item = new DeviceIdModel
			{
				DeviceId = desiredModeModel.GetDeviceIdModel().DeviceId,
				DeviceInstancePath = desiredModeModel.GetDeviceIdModel().DeviceInstancePath,
				Name = desiredModeModel.GetDeviceIdModel().Name,
				Vendor = desiredModeModel.GetDeviceIdModel().Vendor,
				DeviceClass = desiredModeModel.GetDeviceIdModel().DeviceClass,
				IconKey = desiredModeModel.GetDeviceIdModel().IconKey,
				CurrentMode = desiredModeModel.DesiredMode,
				CurrentAffinityMask = desiredModeModel.GetText(),
				CurrentPriority = desiredModeModel.DesiredPriority,
				SupportsMsi = desiredModeModel.GetDeviceIdModel().SupportsMsi,
				SupportsMsiX = desiredModeModel.GetDeviceIdModel().SupportsMsiX,
				SupportsLegacy = desiredModeModel.GetDeviceIdModel().SupportsLegacy,
				RequiresReboot = true,
				RegistryPaths = desiredModeModel.GetDeviceIdModel().RegistryPaths,
				RegistryValues = desiredModeModel.GetReadOnlyDictionary(),
				LogicalProcessorCount = desiredModeModel.GetDeviceIdModel().LogicalProcessorCount
			};
			await UpdateAsync($"Applied MSI mode {desiredModeModel.DesiredMode} for {desiredModeModel.GetDeviceIdModel().Name}", cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AppLogger.Debug($"MSI mode {desiredModeModel.DesiredMode} applied for {desiredModeModel.GetDeviceIdModel().Name} with priority {desiredModeModel.DesiredPriority} and affinity {desiredModeModel.GetText()}");
			return (true, messageModel2, item);
			IL_0160:
			text3 = text;
			IReadOnlyList<string> registryPaths2 = desiredModeModel.GetDeviceIdModel().RegistryPaths;
			if (registryPaths2 != null)
			{
				obj = registryPaths2.FirstOrDefault((string value18) => value18.EndsWith("Affinity Policy", StringComparison.OrdinalIgnoreCase));
				if (obj != null)
				{
					goto IL_01c9;
				}
			}
			obj = (string.IsNullOrEmpty(text3) ? string.Empty : (text3 + "\\Affinity Policy"));
			goto IL_01c9;
		}
		catch (Exception ex)
		{
			messageModel2.SetFlag(enabled: false);
			messageModel2.Message = ex.Message;
			await UpdateAsync("Failed to apply MSI for " + desiredModeModel.GetDeviceIdModel().Name + ": " + ex.Message, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			AppLogger.Error("Failed to apply MSI settings for " + desiredModeModel.GetDeviceIdModel().Name, ex);
			return (false, messageModel2, desiredModeModel.GetDeviceIdModel());
		}
	}

	private async Task CleanupResourcesAsync(IEnumerable<DeviceIdModel> items, CancellationToken cancellationToken)
	{
		List<DeviceIdModel> list;
		if (items != null)
		{
			list = items.ToList();
			if (list != null)
			{
				goto IL_002d;
			}
		}
		list = new List<DeviceIdModel>();
		goto IL_002d;
		IL_002d:
		List<DeviceIdModel> list2 = list;
		AppLogger.Info($"Restoring MSI backup for {list2.Count} device(s)");
		foreach (DeviceIdModel item in list2)
		{
			cancellationToken.ThrowIfCancellationRequested();
			if (item == null)
			{
				continue;
			}
			try
			{
				string text = FormatText(item);
				string text2 = FormatTextDeviceIdModel(item, text);
				await ApplyDeviceIdModelAsync(item, text, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				await ApplyDeviceIdModelAsyncDeviceIdModel(item, text2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				await UpdateAsync("Restored state for " + item.Name, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				AppLogger.Debug("State restored for " + item.Name);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex2)
			{
				YyyyMMddHHmmssService yyyyMMddHHmmssService = this;
				object obj;
				if (item != null)
				{
					obj = item.Name;
					if (obj != null)
					{
						goto IL_029e;
					}
				}
				obj = item?.DeviceInstancePath;
				goto IL_029e;
				IL_029e:
				await yyyyMMddHHmmssService.UpdateAsync("Failed to restore state for " + (string)obj + ": " + ex2.Message, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				AppLogger.Error("Failed to restore MSI state for " + item?.DeviceInstancePath, ex2);
			}
		}
	}

	private async Task ApplyDeviceIdModelAsync(DeviceIdModel deviceIdModel, string text, CancellationToken cancellationToken)
	{
		if (!string.IsNullOrEmpty(text))
		{
			IReadOnlyDictionary<string, string> registryValues = deviceIdModel.RegistryValues;
			await ApplyReadOnlyDictionaryAsync(registryValues, text, "MSISupported", (deviceIdModel.CurrentMode != MsiXMode.Legacy) ? 1 : 0, flag4: true, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await ApplyReadOnlyDictionaryAsync(registryValues, text, "MessageNumberLimit", null, flag4: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			await ApplyReadOnlyDictionaryAsync(registryValues, text, "InterruptTypeOverride", null, flag4: false, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task ApplyDeviceIdModelAsyncDeviceIdModel(DeviceIdModel deviceIdModel, string text, CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		IReadOnlyDictionary<string, string> registryValues = deviceIdModel.RegistryValues;
		string key = FormatTextString(text, "AssignmentSetOverride");
		bool flag = false;
		if (registryValues != null && registryValues.TryGetValue(key, out var value))
		{
			flag = true;
			byte[] bytes;
			byte[] bytes2;
			if (string.IsNullOrWhiteSpace(value))
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "AssignmentSetOverride", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (TryGetValueString(value, out bytes))
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "AssignmentSetOverride", bytes, RegistryValueKind.Binary, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (!TryGetValue2(deviceIdModel.CurrentAffinityMask, out bytes2))
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "AssignmentSetOverride", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "AssignmentSetOverride", bytes2, RegistryValueKind.Binary, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		if (!flag)
		{
			if (!TryGetValue2(deviceIdModel.CurrentAffinityMask, out var bytes3))
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "AssignmentSetOverride", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "AssignmentSetOverride", bytes3, RegistryValueKind.Binary, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		string key2 = FormatTextString(text, "DevicePriority");
		int count;
		if (registryValues == null || !registryValues.TryGetValue(key2, out var value2))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "DevicePriority", deviceIdModel.CurrentPriority, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (string.IsNullOrWhiteSpace(value2))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, "DevicePriority", RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else if (TryGetValue(value2, out count))
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "DevicePriority", count, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, "DevicePriority", deviceIdModel.CurrentPriority, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private async Task ApplyReadOnlyDictionaryAsync(IReadOnlyDictionary<string, string> map, string text, string text2, int? count3, bool flag4, CancellationToken cancellationToken)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		string key = FormatTextString(text, text2);
		string value = null;
		if (map?.TryGetValue(key, out value) ?? false)
		{
			int count4;
			if (string.IsNullOrWhiteSpace(value))
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync2(RegistryHive.LocalMachine, text, text2, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (TryGetValue(value, out count4))
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, text2, count4, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
			else if (count3.HasValue)
			{
				await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, text2, count3.Value, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
		else if (flag4 && count3.HasValue)
		{
			await _readOnlyListProvider.ApplyRegistryHiveAsync(RegistryHive.LocalMachine, text, text2, count3.Value, RegistryValueKind.DWord, RegistryView.Default, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	private static string FormatText(DeviceIdModel deviceIdModel)
	{
		if (deviceIdModel?.RegistryPaths != null && deviceIdModel.RegistryPaths.Count > 0)
		{
			return deviceIdModel.RegistryPaths[0];
		}
		if (string.IsNullOrWhiteSpace(deviceIdModel?.DeviceInstancePath))
		{
			return null;
		}
		return "SYSTEM\\CurrentControlSet\\Enum\\" + deviceIdModel.DeviceInstancePath + "\\Device Parameters\\Interrupt Management\\MessageSignaledInterruptProperties";
	}

	private static string FormatTextDeviceIdModel(DeviceIdModel deviceIdModel, string text)
	{
		string text2 = deviceIdModel?.RegistryPaths?.FirstOrDefault((string value19) => value19.EndsWith("Affinity Policy", StringComparison.OrdinalIgnoreCase));
		if (!string.IsNullOrEmpty(text2))
		{
			return text2;
		}
		if (!string.IsNullOrEmpty(text))
		{
			return text + "\\Affinity Policy";
		}
		return null;
	}

	private static string FormatTextString(string value, string text)
	{
		return value + "\\" + text;
	}

	private static bool TryGetValue(string value, out int count)
	{
		count = 0;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim();
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out count))
		{
			return true;
		}
		if (uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			count = (int)result;
			return true;
		}
		if (int.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out count))
		{
			return true;
		}
		if (uint.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out result))
		{
			count = (int)result;
			return true;
		}
		return false;
	}

	private static bool TryGetValueString(string value, out byte[] bytes)
	{
		bytes = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim();
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		if (text.Length % 2 != 0)
		{
			text = "0" + text;
		}
		byte[] array = new byte[text.Length / 2];
		int num = 0;
		while (true)
		{
			if (num < array.Length)
			{
				if (!byte.TryParse(text.Substring(num * 2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out array[num]))
				{
					break;
				}
				num++;
				continue;
			}
			bytes = array;
			return true;
		}
		bytes = null;
		return false;
	}

	private static bool TryGetValue2(string value, out byte[] bytes)
	{
		bytes = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		string text = value.Trim();
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		if (!ulong.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return false;
		}
		bytes = BitConverter.GetBytes(result);
		return true;
	}

	private Task UpdateAsync(string value, CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			string contents = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {value}{Environment.NewLine}";
			File.AppendAllText(_name2, contents, Encoding.UTF8);
		}, cancellationToken);
	}
}
