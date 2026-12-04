using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class StoreXService : IStoreX
{
	internal sealed class SubEntry
	{
		public IProgress<StatusMessageModel> Progress;

		public int Count;
	}

	internal sealed class SubEntry2
	{
		private readonly CancellationTokenSource _cancellationTokenSource;

		private Task<ErrorMessageModel6> _task;

		internal SubEntry2(CancellationTokenSource cancellationTokenSource)
		{
			_cancellationTokenSource = cancellationTokenSource;
		}

		internal CancellationTokenSource GetCancellationTokenSource()
		{
			return _cancellationTokenSource;
		}

		internal Task<ErrorMessageModel6> GetTask()
		{
			return _task;
		}

		internal void SetTask(Task<ErrorMessageModel6> task)
		{
			_task = task;
		}
	}

	private sealed class SubEntry3<T> : IProgress<T>
	{
		private Action<T> _callback;

		public SubEntry3(Action<T> callback)
		{
			_callback = callback;
		}

		public void Report(T item)
		{
			_callback(item);
		}

		void IProgress<T>.Report(T item)
		{

			this.Report(item);
		}
	}

	private readonly IStoreXWARN3 _storeXWARN3;

	private readonly IStoreXWARN4 _storeXWARN4;

	private readonly IBoosterXService10 _boosterXService10;

	private readonly object _syncRoot = new object();

	private SubEntry2 _subEntry2;

	public StoreXService(IStoreXWARN3 storeXWARN3, IStoreXWARN4 storeXWARN4, IBoosterXService10 boosterXService10)
	{
		_storeXWARN3 = storeXWARN3 ?? throw new ArgumentNullException("downloader");
		_storeXWARN4 = storeXWARN4 ?? throw new ArgumentNullException("installer");
		_boosterXService10 = boosterXService10 ?? throw new ArgumentNullException("serviceManager");
	}

	[SpecialName]
	public bool Validate()
	{
		lock (_syncRoot)
		{
			return _subEntry2 != null;
		}
	}

	bool IStoreX.Validate()
	{

		return this.Validate();
	}

	public Task<ErrorMessageModel6> ResolveErrorMessageModel6Async(IReadOnlyList<AppXPackage> items, IProgress<StatusMessageModel> progress, CancellationToken cancellationToken, bool flag3 = true)
	{
		if (items != null && items.Count != 0)
		{
			lock (_syncRoot)
			{
				if (_subEntry2 != null)
				{
					throw new InvalidOperationException("An installation is already in progress.");
				}
				SubEntry2 subEntry = (_subEntry2 = new SubEntry2(CancellationTokenSource.CreateLinkedTokenSource(cancellationToken)));
				subEntry.SetTask(ResolveErrorMessageModel6AsyncAppXPackage(items, progress, flag3, subEntry));
				return subEntry.GetTask();
			}
		}
		return Task.FromResult(ResolveErrorMessageModel6(CancelledMode.NoPackagesSelected, "No packages to install", new List<string>(), new List<MessageModel5>(), new List<string>()));
	}

	Task<ErrorMessageModel6> IStoreX.ResolveErrorMessageModel6Async(IReadOnlyList<AppXPackage> items, IProgress<StatusMessageModel> progress, CancellationToken cancellationToken, bool flag3 = true)
	{

		return this.ResolveErrorMessageModel6Async(items, progress, cancellationToken, flag3);
	}

	private async Task<ErrorMessageModel6> ResolveErrorMessageModel6AsyncAppXPackage(IReadOnlyList<AppXPackage> items, IProgress<StatusMessageModel> progress, bool flag2, SubEntry2 subEntry2)
	{
		CancellationToken token = subEntry2.GetCancellationTokenSource().Token;
		Stopwatch stopwatch = Stopwatch.StartNew();
		List<string> list2 = new List<string>();
		List<MessageModel5> list3 = new List<MessageModel5>();
		List<string> list4 = new List<string>();
		List<AppXPackage> list5 = new List<AppXPackage>();
		ErrorMessageModel6 result;
		try
		{
			ApplyProgress(progress, PreparingMode.Preparing, items.Count);
			AppLogger.Info($"[StoreX] Install pipeline started. Packages requested: {items.Count}");
			try
			{
				EnsureDirectory();
			}
			catch (Exception ex)
			{
				AppLogger.WarnString("[StoreX-WARN] Failed to prepare StoreX prerequisites", ex);
				result = ResolveErrorMessageModel6(CancelledMode.PrerequisitesFailed, ex.Message, list2, list3, list4);
				goto end_IL_00bf;
			}
			AppLogger.Info("[StoreX] Prepare stage completed. StoreX path: " + DisabledDevicesService.Text25);
			token.ThrowIfCancellationRequested();
			SubEntry3<CoreController37> progress2 = ((progress == null) ? null : new SubEntry3<CoreController37>(delegate(CoreController37 coreController24)
			{
				progress.Report(ResolveStatusMessageModel(coreController24, flag: false));
			}));
			try
			{
				await _boosterXService10.ApplyProgressAsync(progress2, token).ConfigureAwait(continueOnCapturedContext: false);
				token.ThrowIfCancellationRequested();
				_storeXWARN4.WriteRegistryValue();
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex3)
			{
				AppLogger.WarnString("[StoreX-WARN] Installation environment is unavailable", ex3);
				result = ResolveErrorMessageModel6(CancelledMode.PrerequisitesFailed, ex3.Message, list2, list3, list4);
				goto end_IL_00bf;
			}
			AppLogger.Info("[StoreX] Installation environment enabled.");
			List<AppXPackage> list = items.Where((AppXPackage appXPackage14) => string.Equals(appXPackage14?.ProductId, "9WZDNCRFJBMP", StringComparison.OrdinalIgnoreCase)).ToList();
			List<AppXPackage> list6 = items.Where((AppXPackage appXPackage11) => !list.Contains(appXPackage11)).ToList();
			foreach (AppXPackage item in list)
			{
				token.ThrowIfCancellationRequested();
				string text2 = FormatText(item);
				IProgress<StatusMessageModel> progress3 = progress;
				if (progress3 != null)
				{
					StatusMessageModel statusMessageModel = new StatusMessageModel();
					statusMessageModel.SetNumber(list2.Count + list3.Count + 1);
					statusMessageModel.SetNumberInt32(items.Count);
					statusMessageModel.SetText(text2);
					statusMessageModel.SetPreparingMode(PreparingMode.Installing);
					progress3.Report(statusMessageModel);
				}
				try
				{
					await Task.Run((Action)ProcessUtilsHelper.CleanupResources, token).ConfigureAwait(continueOnCapturedContext: false);
					list2.Add(text2);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex5)
				{
					AppLogger.WarnString("[StoreX-WARN] Microsoft Store reinstall failed", ex5);
					MessageModel5 messageModel519 = new MessageModel5();
					messageModel519.SetText(text2);
					messageModel519.SetCancelledMode(CancelledMode.DeploymentFailed);
					messageModel519.Message = ex5.Message;
					list3.Add(messageModel519);
				}
			}
			if (list6.Count == 0)
			{
				IProgress<StatusMessageModel> progress4 = progress;
				if (progress4 != null)
				{
					StatusMessageModel statusMessageModel2 = new StatusMessageModel();
					statusMessageModel2.SetNumber(items.Count);
					statusMessageModel2.SetNumberInt32(items.Count);
					statusMessageModel2.SetAmount(100.0);
					statusMessageModel2.SetPreparingMode((list3.Count == 0) ? PreparingMode.Completed : PreparingMode.Error);
					progress4.Report(statusMessageModel2);
				}
				ErrorMessageModel6 errorMessageModel;
				if (list3.Count != 0)
				{
					errorMessageModel = ResolveErrorMessageModel6(list3[0].GetCancelledMode(), list3[0].Message, list2, list3, list4);
				}
				else
				{
					errorMessageModel = new ErrorMessageModel6();
					errorMessageModel.SetFlag(enabled: true);
					errorMessageModel.SetString(list2.ToList());
					errorMessageModel.SetString2(new List<string>());
					errorMessageModel.SetMessageModel5(new List<MessageModel5>());
					errorMessageModel.SetString3(new List<string>());
				}
				result = errorMessageModel;
			}
			else
			{
				for (int i = 0; i < list6.Count; i++)
				{
					token.ThrowIfCancellationRequested();
					AppXPackage appXPackage18 = list6[i];
					string text = FormatText(appXPackage18);
					int count = list.Count + i + 1;
					if (string.IsNullOrWhiteSpace(appXPackage18?.DownloadUrl))
					{
						AppLogger.Warn("[StoreX-WARN] Missing download URL for " + text);
						MessageModel5 messageModel520 = new MessageModel5();
						messageModel520.SetText(text);
						messageModel520.SetCancelledMode(CancelledMode.MissingDownloadUrl);
						messageModel520.Message = "Package download URL is missing.";
						list3.Add(messageModel520);
						continue;
					}
					IProgress<StatusMessageModel> progress5 = progress;
					if (progress5 != null)
					{
						StatusMessageModel statusMessageModel3 = new StatusMessageModel();
						statusMessageModel3.SetNumber(count);
						statusMessageModel3.SetNumberInt32(items.Count);
						statusMessageModel3.SetText(text);
						statusMessageModel3.SetPreparingMode(PreparingMode.Downloading);
						progress5.Report(statusMessageModel3);
					}
					try
					{
						string text3 = await _storeXWARN3.FormatTextAsync(appXPackage18, new SubEntry3<double>(delegate(double value28)
						{
							IProgress<StatusMessageModel> progress9 = progress;
							if (progress9 != null)
							{
								StatusMessageModel statusMessageModel7 = new StatusMessageModel();
								statusMessageModel7.SetNumber(count);
								statusMessageModel7.SetNumberInt32(items.Count);
								statusMessageModel7.SetText(text);
								statusMessageModel7.SetAmount(value28);
								statusMessageModel7.SetPreparingMode(PreparingMode.Downloading);
								progress9.Report(statusMessageModel7);
							}
						}), token).ConfigureAwait(continueOnCapturedContext: false);
						if (string.IsNullOrWhiteSpace(text3))
						{
							throw new InvalidOperationException("Empty local path after download for " + text);
						}
						appXPackage18.LocalPath = text3;
						list5.Add(appXPackage18);
					}
					catch (OperationCanceledException)
					{
						throw;
					}
					catch (Exception ex7)
					{
						AppLogger.WarnString("[StoreX-WARN] Download failed for " + text, ex7);
						MessageModel5 messageModel521 = new MessageModel5();
						messageModel521.SetText(text);
						messageModel521.SetCancelledMode(CancelledMode.DownloadFailed);
						messageModel521.Message = ex7.Message;
						list3.Add(messageModel521);
					}
				}
				token.ThrowIfCancellationRequested();
				AppLogger.Info($"[StoreX] Download stage completed. Downloaded: {list5.Count}, failures: {list3.Count}");
				if (list5.Count == 0)
				{
					result = ResolveErrorMessageModel6(CancelledMode.NoPackagesDownloaded, "No packages were downloaded successfully", list2, list3, list4);
				}
				else
				{
					List<AppXPackage> list7 = list5.Where((AppXPackage appXPackage15) => !string.IsNullOrWhiteSpace(appXPackage15.LocalPath)).ToList();
					List<AppXPackage> list8 = list7.Where((AppXPackage appXPackage16) => appXPackage16.IsLibrary).ToList();
					List<AppXPackage> items2 = list7.Where((AppXPackage appXPackage17) => !appXPackage17.IsLibrary).ToList();
					int num = list.Count + list7.Count;
					await AddEntryAsync(list8, list.Count, num, list2, list3, list4, progress, token).ConfigureAwait(continueOnCapturedContext: false);
					await AddEntryAsync(items2, list.Count + list8.Count, num, list2, list3, list4, progress, token).ConfigureAwait(continueOnCapturedContext: false);
					token.ThrowIfCancellationRequested();
					AppLogger.Info($"[StoreX] Install stage completed. Installed: {list2.Count}, failures: {list3.Count}");
					IProgress<StatusMessageModel> progress6 = progress;
					if (progress6 != null)
					{
						StatusMessageModel statusMessageModel4 = new StatusMessageModel();
						statusMessageModel4.SetNumber(num);
						statusMessageModel4.SetNumberInt32(num);
						statusMessageModel4.SetAmount(100.0);
						statusMessageModel4.SetPreparingMode((list3.Count == 0) ? PreparingMode.Completed : PreparingMode.Error);
						progress6.Report(statusMessageModel4);
					}
					ErrorMessageModel6 errorMessageModel2;
					if (list3.Count <= 0)
					{
						errorMessageModel2 = new ErrorMessageModel6();
						errorMessageModel2.SetFlag(enabled: true);
						errorMessageModel2.SetCancelledMode(CancelledMode.None);
						errorMessageModel2.SetString(list2.ToList());
						errorMessageModel2.SetString2(new List<string>());
						errorMessageModel2.SetMessageModel5(new List<MessageModel5>());
						errorMessageModel2.SetString3(list4.ToList());
					}
					else
					{
						errorMessageModel2 = ResolveErrorMessageModel6(list3[0].GetCancelledMode(), "One or more packages failed to install.", list2, list3, list4);
					}
					result = errorMessageModel2;
				}
			}
			end_IL_00bf:;
		}
		catch (OperationCanceledException)
		{
			IProgress<StatusMessageModel> progress7 = progress;
			if (progress7 != null)
			{
				StatusMessageModel statusMessageModel5 = new StatusMessageModel();
				statusMessageModel5.SetPreparingMode(PreparingMode.Cancelled);
				progress7.Report(statusMessageModel5);
			}
			ErrorMessageModel6 errorMessageModel3 = new ErrorMessageModel6();
			errorMessageModel3.SetFlag(enabled: false);
			errorMessageModel3.SetCancelledMode(CancelledMode.Cancelled);
			errorMessageModel3.ErrorMessage = "Installation cancelled";
			errorMessageModel3.SetString(list2.ToList());
			errorMessageModel3.SetString2(list3.Select((MessageModel5 messageModel518) => messageModel518.GetText()).Distinct().ToList());
			errorMessageModel3.SetMessageModel5(list3.ToList());
			errorMessageModel3.SetString3(list4.ToList());
			result = errorMessageModel3;
		}
		catch (Exception ex9)
		{
			AppLogger.Error("[StoreX-ERROR] Installation pipeline failed unexpectedly", ex9);
			MessageModel5 messageModel522 = new MessageModel5();
			messageModel522.SetText("StoreX");
			messageModel522.SetCancelledMode(CancelledMode.Unknown);
			messageModel522.Message = ex9.Message;
			list3.Add(messageModel522);
			IProgress<StatusMessageModel> progress8 = progress;
			if (progress8 != null)
			{
				StatusMessageModel statusMessageModel6 = new StatusMessageModel();
				statusMessageModel6.SetPreparingMode(PreparingMode.Error);
				progress8.Report(statusMessageModel6);
			}
			result = ResolveErrorMessageModel6(CancelledMode.Unknown, ex9.Message, list2, list3, list4);
		}
		finally
		{
			try
			{
				if (flag2)
				{
					await ApplyProgressAsync(progress).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			finally
			{
				AppLogger.Info($"[StoreX] Install pipeline finished in {stopwatch.Elapsed.TotalSeconds:0.00}s");
				lock (_syncRoot)
				{
					if (_subEntry2 == subEntry2)
					{
						_subEntry2 = null;
					}
					subEntry2.GetCancellationTokenSource().Dispose();
				}
			}
		}
		return result;
	}

	public async Task UpdateAsync()
	{
		SubEntry2 subEntry;
		lock (_syncRoot)
		{
			subEntry = _subEntry2;
			subEntry?.GetCancellationTokenSource().Cancel();
		}
		if (subEntry?.GetTask() != null)
		{
			await subEntry.GetTask().ConfigureAwait(continueOnCapturedContext: false);
		}
	}

	Task IStoreX.UpdateAsync()
	{

		return this.UpdateAsync();
	}

	public async Task ApplyProgressAsync(IProgress<StatusMessageModel> progress = null)
	{
		try
		{
			SubEntry3<CoreController37> progress2 = ((progress == null) ? null : new SubEntry3<CoreController37>(delegate(CoreController37 coreController26)
			{
				progress.Report(ResolveStatusMessageModel(coreController26, flag: true));
			}));
			try
			{
				_storeXWARN4.WriteRegistryValue2();
			}
			finally
			{
				await _boosterXService10.ApplyProgressAsync2(progress2).ConfigureAwait(continueOnCapturedContext: false);
			}
			AppLogger.Info("[StoreX] Installation environment restored.");
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] Failed to restore installation environment", exception);
			throw;
		}
	}

	Task IStoreX.ApplyProgressAsync(IProgress<StatusMessageModel> progress = null)
	{

		return this.ApplyProgressAsync(progress);
	}

	private async Task AddEntryAsync(IReadOnlyList<AppXPackage> items, int count, int count2, List<string> items2, List<MessageModel5> items3, List<string> items4, IProgress<StatusMessageModel> progress, CancellationToken cancellationToken)
	{
		SubEntry subEntry2 = new SubEntry
		{
			Progress = progress,
			Count = count2
		};
		for (int i = 0; i < items.Count; i++)
		{
			SubEntry subEntry = subEntry2;
			cancellationToken.ThrowIfCancellationRequested();
			AppXPackage appXPackage = items[i];
			string text = FormatText(appXPackage);
			int count3 = count + i + 1;
			IProgress<StatusMessageModel> progress2 = subEntry.Progress;
			if (progress2 != null)
			{
				StatusMessageModel statusMessageModel = new StatusMessageModel();
				statusMessageModel.SetNumber(count3);
				statusMessageModel.SetNumberInt32(subEntry.Count);
				statusMessageModel.SetText(text);
				statusMessageModel.SetPreparingMode(PreparingMode.Installing);
				progress2.Report(statusMessageModel);
			}
			if (string.IsNullOrWhiteSpace(appXPackage.LocalPath))
			{
				MessageModel5 messageModel = new MessageModel5();
				messageModel.SetText(text);
				messageModel.SetCancelledMode(CancelledMode.PackagePathInvalid);
				messageModel.Message = "Package location is empty.";
				items3.Add(messageModel);
				continue;
			}
			if (!File.Exists(appXPackage.LocalPath))
			{
				MessageModel5 messageModel2 = new MessageModel5();
				messageModel2.SetText(text);
				messageModel2.SetCancelledMode(CancelledMode.PackageNotFound);
				messageModel2.Message = "Package file not found: " + appXPackage.LocalPath;
				items3.Add(messageModel2);
				continue;
			}
			MessageModel messageModel3 = await _storeXWARN4.ResolveMessageModelAsync(appXPackage, new SubEntry3<double>(delegate(double value8)
			{
				IProgress<StatusMessageModel> progress3 = subEntry.Progress;
				if (progress3 != null)
				{
					StatusMessageModel statusMessageModel2 = new StatusMessageModel();
					statusMessageModel2.SetNumber(count3);
					statusMessageModel2.SetNumberInt32(subEntry.Count);
					statusMessageModel2.SetText(text);
					statusMessageModel2.SetAmount(value8);
					statusMessageModel2.SetPreparingMode(PreparingMode.Installing);
					progress3.Report(statusMessageModel2);
				}
			}), cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			if (!messageModel3.GetFlag())
			{
				MessageModel5 messageModel4 = new MessageModel5();
				messageModel4.SetText(text);
				messageModel4.SetCancelledMode(messageModel3.GetCancelledMode());
				messageModel4.Message = messageModel3.Message;
				messageModel4.SetTextString(messageModel3.GetText());
				items3.Add(messageModel4);
				if (messageModel3.GetCancelledMode() == CancelledMode.Cancelled)
				{
					throw new OperationCanceledException(messageModel3.Message);
				}
				AppLogger.Warn($"[StoreX-WARN] Install failed for {text}. Code={messageModel3.GetCancelledMode()}, HResult={messageModel3.GetText()}. {messageModel3.Message}");
			}
			else
			{
				items2.Add(text);
				if (!appXPackage.IsLibrary && !string.IsNullOrWhiteSpace(appXPackage.PackageIdentityName) && !items4.Any((string value9) => string.Equals(value9, appXPackage.PackageIdentityName, StringComparison.OrdinalIgnoreCase)))
				{
					items4.Add(appXPackage.PackageIdentityName);
				}
			}
		}
	}

	private static string FormatText(AppXPackage appXPackage)
	{
		object obj;
		if (appXPackage != null)
		{
			obj = appXPackage.Name;
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		if (appXPackage != null)
		{
			obj = appXPackage.ProductId;
			if (obj != null)
			{
				goto IL_0026;
			}
		}
		obj = "unknown";
		goto IL_0026;
		IL_0026:
		return (string)obj;
	}

	private static void EnsureDirectory()
	{
		if (string.IsNullOrWhiteSpace(DisabledDevicesService.Text25))
		{
			throw new InvalidOperationException("StoreX directory path is empty.");
		}
		Directory.CreateDirectory(DisabledDevicesService.Text25);
	}

	private static void ApplyProgress(IProgress<StatusMessageModel> progress, PreparingMode preparingMode, int count2)
	{
		if (progress != null)
		{
			StatusMessageModel statusMessageModel = new StatusMessageModel();
			statusMessageModel.SetNumber(0);
			statusMessageModel.SetNumberInt32(count2);
			statusMessageModel.SetPreparingMode(preparingMode);
			progress.Report(statusMessageModel);
		}
	}

	private static StatusMessageModel ResolveStatusMessageModel(CoreController37 coreController37, bool flag)
	{
		StatusMessageModel statusMessageModel = new StatusMessageModel();
		statusMessageModel.SetPreparingMode((!flag) ? PreparingMode.ServicesSetup : PreparingMode.ServicesRestore);
		statusMessageModel.SetCoreController37(coreController37);
		statusMessageModel.StatusMessage = FormatTextCoreController37(coreController37, flag);
		return statusMessageModel;
	}

	private static string FormatTextCoreController37(CoreController37 coreController37, bool flag)
	{
		if (coreController37 == null)
		{
			return string.Empty;
		}
		switch (coreController37.GetBoosterXOptionKind38())
		{
		default:
			return string.Empty;
		case (BoosterXOptionKind38)0:
			return $"Disabled services found: {coreController37.GetNumber5()}. Temporarily enabling.";
		case (BoosterXOptionKind38)1:
			return $"Enabling required services ({coreController37.GetNumber()}/{coreController37.GetNumber2()})";
		case (BoosterXOptionKind38)2:
			return $"Waiting for service dependencies ({coreController37.GetNumber3()}/{coreController37.GetNumber4()}s)";
		case (BoosterXOptionKind38)3:
			return "Required services are ready.";
		case (BoosterXOptionKind38)4:
			return "Restoring service states.";
		case (BoosterXOptionKind38)5:
			return "Service states restored.";
		case (BoosterXOptionKind38)6:
			if (flag)
			{
				return "Some services could not be restored automatically.";
			}
			return "Some services are still not running.";
		}
	}

	private static ErrorMessageModel6 ResolveErrorMessageModel6(CancelledMode cancelledMode, string text, IReadOnlyList<string> items, IReadOnlyList<MessageModel5> items2, IReadOnlyList<string> items3)
	{
		List<string> list;
		if (items2 != null)
		{
			list = items2.Select((MessageModel5 messageModel519) => messageModel519.GetText()).Where((string value20) => !string.IsNullOrWhiteSpace(value20)).Distinct()
				.ToList();
			if (list != null)
			{
				goto IL_0062;
			}
		}
		list = new List<string>();
		goto IL_0062;
		IL_00d2:
		object errorMessageModel;
		List<string> list2;
		((ErrorMessageModel6)errorMessageModel).SetString3((IReadOnlyList<string>)list2);
		return (ErrorMessageModel6)errorMessageModel;
		IL_00b5:
		List<MessageModel5> list3;
		((ErrorMessageModel6)errorMessageModel).SetMessageModel5((IReadOnlyList<MessageModel5>)list3);
		if (items3 != null)
		{
			list2 = items3.ToList();
			if (list2 != null)
			{
				goto IL_00d2;
			}
		}
		list2 = new List<string>();
		goto IL_00d2;
		IL_0062:
		List<string> @string = list;
		errorMessageModel = new ErrorMessageModel6();
		((ErrorMessageModel6)errorMessageModel).SetFlag(enabled: false);
		((ErrorMessageModel6)errorMessageModel).SetCancelledMode(cancelledMode);
		((ErrorMessageModel6)errorMessageModel).ErrorMessage = text;
		List<string> list4;
		if (items != null)
		{
			list4 = items.ToList();
			if (list4 != null)
			{
				goto IL_0093;
			}
		}
		list4 = new List<string>();
		goto IL_0093;
		IL_0093:
		((ErrorMessageModel6)errorMessageModel).SetString((IReadOnlyList<string>)list4);
		((ErrorMessageModel6)errorMessageModel).SetString2((IReadOnlyList<string>)@string);
		if (items2 != null)
		{
			list3 = items2.ToList();
			if (list3 != null)
			{
				goto IL_00b5;
			}
		}
		list3 = new List<MessageModel5>();
		goto IL_00b5;
	}
}
