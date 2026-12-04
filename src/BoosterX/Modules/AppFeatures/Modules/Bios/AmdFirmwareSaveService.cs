using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.Bios;

internal sealed class AmdFirmwareSaveService : IAmdFirmwareSave
{
	private static readonly TimeSpan _duration = TimeSpan.FromMinutes(2.0);

	private readonly Func<IBios4> _factory;

	private readonly IBios _bios;

	private Task _task;

	private bool _isEnabled;

	private readonly TimeSpan _duration2;

	private IBios4 _bios4;

	private FileStreamManager _fileStreamManager;

	private string _text = "ProviderProbeRequired";

	internal AmdFirmwareSaveService(Func<IBios4> selector = null, IBios bios = null, ToolNameModel toolNameModel = null, TimeSpan? timeout = null)
	{
		_factory = selector ?? ((Func<IBios4>)(() => new BiosService("AmdPbo")));
		_bios = bios ?? new BiosService8();
		_duration2 = timeout ?? _duration;
		if (_duration2 <= TimeSpan.Zero)
		{
			throw new ArgumentOutOfRangeException("operationTimeout", "BIOS provider timeout must be positive.");
		}
	}

	[SpecialName]
	public bool CanExecute()
	{
		return true;
	}

	bool IAmdFirmwareSave.CanExecute()
	{

		return this.CanExecute();
	}

	internal string GetText()
	{
		return _text;
	}

	internal async Task UpdateAsync()
	{
		if (_isEnabled)
		{
			return;
		}
		Task task = _task;
		if (task == null || task.IsCompleted)
		{
			FileStreamManager fileStreamManager = _fileStreamManager;
			_fileStreamManager = null;
			if (fileStreamManager != null && _bios4 != null)
			{
				await _bios4.DeletePathAsync(fileStreamManager).ConfigureAwait(continueOnCapturedContext: false);
			}
		}
	}

	public async Task<ReasonModel19> ResolveReasonModel19Async(CoreController19 coreController19, CancellationToken cancellationToken)
	{
		if (!_isEnabled)
		{
			Task task = _task;
			if (task == null || task.IsCompleted)
			{
				if (coreController19 == null)
				{
					return ResolveReasonModel19("AmdFirmwareExportRequestMissing", null, null, "ProviderUnavailable");
				}
				try
				{
					IsSupportedModel isSupportedModel = await LoadAsync(ResolveIsSupportedModelAsync, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					ErrorMessageModel2 errorMessageModel;
					AmdFirmwareSaveService amdFirmwareSaveService;
					object obj;
					if (isSupportedModel != null && isSupportedModel.IsSupported)
					{
						if (_bios4 == null)
						{
							_bios4 = _factory();
						}
						if (_bios4 == null)
						{
							return ResolveReasonModel19("BIOS tool runtime is unavailable.", null, null, "ProviderUnavailable");
						}
						if (_fileStreamManager == null)
						{
							_fileStreamManager = await LoadAsync(ResolveFileStreamManagerAsync, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						}
						if (_fileStreamManager == null || string.IsNullOrWhiteSpace(_fileStreamManager.GetText()))
						{
							return ResolveReasonModel19("BIOS tool session is unavailable.", null, null, "ProviderUnavailable");
						}
						errorMessageModel = await LoadAsync(ResolveErrorMessageModel2Async, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						if (errorMessageModel != null && errorMessageModel.GetFlag() && !string.IsNullOrWhiteSpace(errorMessageModel.GetText()) && File.Exists(errorMessageModel.GetText()))
						{
							RunAction(errorMessageModel.GetText());
							string text = File.ReadAllText(errorMessageModel.GetText());
							if (string.IsNullOrWhiteSpace(text))
							{
								return ResolveReasonModel19("BIOS provider produced an empty export.", errorMessageModel.GetNullable(), errorMessageModel.GetText2(), "ProviderUnavailable");
							}
							string text2 = FileVersionInfo.GetVersionInfo(_fileStreamManager.GetText2()).FileVersion ?? string.Empty;
							string text3 = ComputeHash(_fileStreamManager.GetText2());
							ToolNameModel toolNameModel = coreController19.GetCatalogIdModelManager()?.GetToolNameModel();
							bool flag = (coreController19.GetCatalogIdModelManager()?.GetFlag2() ?? false) && toolNameModel != null && toolNameModel.LicenseStatus == NotVerifiedMode.Verified && string.Equals(toolNameModel.ToolName, "SCEWIN_64.exe", StringComparison.OrdinalIgnoreCase) && string.Equals(toolNameModel.Version, text2, StringComparison.Ordinal) && string.Equals(toolNameModel.Sha256, text3, StringComparison.OrdinalIgnoreCase);
							_text = string.Empty;
							ReasonModel19 reasonModel = new ReasonModel19();
							reasonModel.SetFlag(enabled: true);
							reasonModel.SetText3("AMI-SCEWIN");
							reasonModel.SetTextString(errorMessageModel.GetText());
							reasonModel.SetText(text);
							reasonModel.SetInt32(errorMessageModel.GetNullable());
							reasonModel.SetText2(errorMessageModel.GetText2());
							reasonModel.SetVendorModel(new VendorModel
							{
								Vendor = isSupportedModel.GetText(),
								Manufacturer = isSupportedModel.GetText2(),
								Product = isSupportedModel.GetText3(),
								Version = isSupportedModel.GetText4(),
								BiosVersion = isSupportedModel.GetText7(),
								BiosReleaseDate = isSupportedModel.GetText8()
							});
							reasonModel.SetToolNameModel(new ToolNameModel
							{
								ToolName = "SCEWIN_64.exe",
								Version = text2,
								Sha256 = text3,
								IntegrityVerified = true,
								LicenseStatus = (flag ? NotVerifiedMode.Verified : NotVerifiedMode.Unknown)
							});
							return reasonModel;
						}
						amdFirmwareSaveService = this;
						if (errorMessageModel != null)
						{
							obj = errorMessageModel.ErrorMessage;
							if (obj != null)
							{
								goto IL_0512;
							}
						}
						obj = "BIOS provider did not produce an export.";
						goto IL_0512;
					}
					AmdFirmwareSaveService amdFirmwareSaveService2 = this;
					object obj2;
					if (isSupportedModel != null)
					{
						obj2 = isSupportedModel.Reason;
						if (obj2 != null)
						{
							goto IL_01d4;
						}
					}
					obj2 = "BIOS provider did not report support.";
					goto IL_01d4;
					IL_01d4:
					return amdFirmwareSaveService2.ResolveReasonModel19((string)obj2, null, null, "ProviderUnavailable");
					IL_0512:
					return amdFirmwareSaveService.ResolveReasonModel19((string)obj, errorMessageModel?.GetNullable(), errorMessageModel?.GetText2(), "ProviderUnavailable");
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (TimeoutException ex2)
				{
					_text = "ProviderTimeout";
					return ResolveReasonModel19(ex2.Message, null, ex2.Message, "ProviderTimeout");
				}
				catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException || ex3 is SecurityException || ex3 is InvalidOperationException || ex3 is ArgumentException || ex3 is Win32Exception) ? 1 : 0) != 0)
				{
					return ResolveReasonModel19(ex3.Message, null, null, "ProviderUnavailable");
				}
			}
		}
		return ResolveReasonModel19("AmdFirmwarePendingIntentReviewRequired", null, null, "ProviderUnavailable");
	}

	Task<ReasonModel19> IAmdFirmwareSave.ResolveReasonModel19Async(CoreController19 coreController19, CancellationToken cancellationToken)
	{

		return this.ResolveReasonModel19Async(coreController19, cancellationToken);
	}

	private static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		using FileStream inputStream = File.OpenRead(value);
		return BitConverter.ToString(sHA.ComputeHash(inputStream)).Replace("-", string.Empty).ToLowerInvariant();
	}

	public async Task<SuccessModel2> ResolveSuccessModel2Async(ActionManager actionManager, CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return new SuccessModel2
			{
				ProcessStarted = false,
				Cancelled = true,
				Reason = "AmdFirmwareCancelledBeforeDispatch"
			};
		}
		if (!_isEnabled)
		{
			Task task = _task;
			if (task == null || task.IsCompleted)
			{
				if (_bios is BiosService8)
				{
					ActionManager actionManager2 = actionManager;
					if (actionManager2 == null || !(actionManager2.GetCatalogIdModelManager()?.Validate2()).GetValueOrDefault())
					{
						return new SuccessModel2
						{
							ProcessStarted = false,
							Reason = "AmdFirmwareMappingQualificationRequired"
						};
					}
				}
				if (_fileStreamManager != null)
				{
					ActionManager actionManager3 = actionManager;
					int num;
					if (actionManager3 == null)
					{
						num = 0;
					}
					else
					{
						int? num2 = actionManager3.GetReadOnlyList()?.Count;
						num = (((num2.GetValueOrDefault() == 0) & num2.HasValue) ? 1 : 0);
					}
					if (num == 0)
					{
						if (!string.Equals(actionManager.GetText5() ?? string.Empty, string.Empty, StringComparison.OrdinalIgnoreCase) && !string.Equals(actionManager.GetText5(), "AMI-SCEWIN", StringComparison.OrdinalIgnoreCase))
						{
							return new SuccessModel2
							{
								Success = false,
								ProcessStarted = false,
								Reason = "AmdFirmwareProviderIdentityMismatch"
							};
						}
						if (!string.IsNullOrWhiteSpace(actionManager.GetText()) && File.Exists(actionManager.GetText()))
						{
							RunAction(actionManager.GetText());
							if (!string.IsNullOrWhiteSpace(actionManager.GetText6()) && !string.Equals(Path.GetFullPath(actionManager.GetText6()).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), Path.GetFullPath(_fileStreamManager.GetText()).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
							{
								return new SuccessModel2
								{
									Success = false,
									ProcessStarted = false,
									Reason = "AmdFirmwareWorkingDirectoryMismatch"
								};
							}
							string value = File.ReadAllText(actionManager.GetText());
							if (!string.Equals(CryptoHelper12.ComputeHash(value), actionManager.GetText2(), StringComparison.OrdinalIgnoreCase))
							{
								throw new InvalidOperationException("Firmware export changed before import.");
							}
							string text2 = AmdFirmwareExportEmptyService.MatchPattern2(value, actionManager.GetReadOnlyList());
							string text = Path.Combine(_fileStreamManager.GetText(), "amd-selected-settings-" + Guid.NewGuid().ToString("N") + ".txt");
							DeletePath(text, text2);
							bool isEnabled = false;
							bool flag = false;
							ErrorMessageModel3 errorMessageModel;
							try
							{
								if (actionManager.GetCatalogIdModelManager() != null && (!actionManager.GetCatalogIdModelManager().GetToolNameModel().Matches(new ToolNameModel
								{
									ToolName = "SCEWIN_64.exe",
									Version = (FileVersionInfo.GetVersionInfo(_fileStreamManager.GetText2()).FileVersion ?? string.Empty),
									Sha256 = ComputeHash(_fileStreamManager.GetText2())
								}) || actionManager.GetText4() != actionManager.GetCatalogIdModelManager().GetText3() || actionManager.GetCatalogIdModelManager().GetText3() != actionManager.GetCatalogIdModelManager().GetCatalogIdModel().BuildText() || !actionManager.GetCatalogIdModelManager().CreateBoolean(actionManager.GetReadOnlyList())))
								{
									return new SuccessModel2
									{
										ProcessStarted = false,
										Reason = "AmdFirmwareToolIdentityDrift"
									};
								}
								flag = true;
								errorMessageModel = await LoadAsync(delegate(CancellationToken cancellationTo7)
								{
									IBios bios = _bios;
									ActionManager2 actionManager4 = new ActionManager2();
									actionManager4.SetFileStreamManager(_fileStreamManager);
									actionManager4.SetText(text);
									actionManager4.SetFlag(enabled: false);
									actionManager4.SetTimeSpan(_duration2);
									actionManager4.SetAction(delegate
									{
										isEnabled = true;
										actionManager.GetAction()?.Invoke();
									});
									return bios.ResolveErrorMessageModel3Async(actionManager4, cancellationTo7);
								}, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
							}
							catch (OperationCanceledException)
							{
								_isEnabled = flag;
								return new SuccessModel2
								{
									ProcessStarted = (isEnabled ? new bool?(true) : (flag ? null : new bool?(false))),
									Cancelled = true,
									ProviderId = "AMI-SCEWIN",
									Reason = "ProviderCancelled"
								};
							}
							catch (TimeoutException ex2)
							{
								_text = "ProviderTimeout";
								_isEnabled = flag;
								return new SuccessModel2
								{
									Success = false,
									ProcessStarted = (isEnabled ? new bool?(true) : (flag ? null : new bool?(false))),
									TimedOut = true,
									ProviderId = "AMI-SCEWIN",
									Reason = "ProviderTimeout",
									RawOutput = FormatText(ex2.Message)
								};
							}
							catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException || ex3 is SecurityException || ex3 is InvalidOperationException || ex3 is ArgumentException || ex3 is Win32Exception) ? 1 : 0) != 0)
							{
								_isEnabled = flag;
								return new SuccessModel2
								{
									Success = false,
									ProcessStarted = (isEnabled ? new bool?(true) : (flag ? null : new bool?(false))),
									ProviderId = "AMI-SCEWIN",
									Reason = "ProviderUnavailable",
									RawOutput = FormatText(ex3.Message)
								};
							}
							if ((errorMessageModel == null || errorMessageModel.GetNullable2() != false) && (errorMessageModel == null || !errorMessageModel.GetFlag2()))
							{
								_isEnabled = true;
							}
							return new SuccessModel2
							{
								Success = (errorMessageModel?.GetFlag() ?? false),
								RawOutput = FormatText(errorMessageModel?.GetText5()),
								ExitCode = errorMessageModel?.GetNullable(),
								ProcessStarted = (errorMessageModel?.GetNullable2() ?? (isEnabled ? new bool?(true) : null)),
								ProcessCompleted = (errorMessageModel?.GetFlag2() ?? false),
								TimedOut = (errorMessageModel?.GetFlag3() ?? false),
								Cancelled = (errorMessageModel?.GetFlag4() ?? false),
								ProviderId = "AMI-SCEWIN",
								StandardOutput = FormatText(errorMessageModel?.GetText()),
								StandardError = FormatText(errorMessageModel?.GetText2()),
								Reason = ((errorMessageModel != null && errorMessageModel.GetFlag()) ? string.Empty : (string.IsNullOrWhiteSpace(errorMessageModel?.ErrorMessage) ? "ProviderUnavailable" : (errorMessageModel.GetNotSupportedVendorMode().ToString() + ":" + FormatText(errorMessageModel.ErrorMessage))))
							};
						}
						return new SuccessModel2
						{
							Success = false,
							ProcessStarted = false,
							Reason = "ProviderUnavailable"
						};
					}
				}
				throw new InvalidOperationException("Firmware export session is required.");
			}
		}
		return new SuccessModel2
		{
			ProcessStarted = false,
			Reason = "AmdFirmwarePendingIntentReviewRequired"
		};
	}

	Task<SuccessModel2> IAmdFirmwareSave.ResolveSuccessModel2Async(ActionManager actionManager, CancellationToken cancellationToken)
	{

		return this.ResolveSuccessModel2Async(actionManager, cancellationToken);
	}

	private async Task<T> LoadAsync<T>(Func<CancellationToken, Task<T>> selector, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		Task<T> task4 = selector(cancellationTokenSource.Token) ?? throw new InvalidOperationException("BIOS provider returned no operation task.");
		Task task5 = Task.Delay(_duration2, CancellationToken.None);
		Task task6 = Task.Delay(-1, cancellationToken);
		if (await Task.WhenAny(task4, task5, task6).ConfigureAwait(continueOnCapturedContext: false) != task4)
		{
			_task = task4;
			cancellationTokenSource.Cancel();
			task4.ContinueWith(delegate(Task<T> task3)
			{
				AppLogger.WarnString("[AmdFirmwareSave] Pending provider failed", task3.Exception);
			}, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
			if (cancellationToken.IsCancellationRequested)
			{
				throw new OperationCanceledException(cancellationToken);
			}
			throw new TimeoutException("BIOS provider operation exceeded the configured timeout.");
		}
		return await task4.ConfigureAwait(continueOnCapturedContext: false);
	}

	private static string FormatText(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		if (value.IndexOf("Setup Question", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			return "[firmware script omitted]";
		}
		if (value.Length > 4096)
		{
			return value.Substring(0, 4096);
		}
		return value;
	}

	private static void DeletePath(string value, string text)
	{
		string text2 = value + ".tmp." + Guid.NewGuid().ToString("N");
		try
		{
			byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text ?? string.Empty);
			FileStream fileStream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
			try
			{
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			File.Move(text2, value);
		}
		finally
		{
			if (File.Exists(text2))
			{
				File.Delete(text2);
			}
		}
	}

	private void RunAction(string value)
	{
		string text = Path.GetFullPath(_fileStreamManager.GetText()).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string fullPath = Path.GetFullPath(value);
		string value2 = text + Path.DirectorySeparatorChar;
		if (!fullPath.StartsWith(value2, StringComparison.OrdinalIgnoreCase))
		{
			throw new SecurityException("Firmware export is outside the prepared provider session.");
		}
	}

	private ReasonModel19 ResolveReasonModel19(string value, int? count, string text2, string text3)
	{
		_text = text3;
		ReasonModel19 reasonModel = new ReasonModel19();
		reasonModel.SetFlag(enabled: false);
		reasonModel.SetText3("AMI-SCEWIN");
		reasonModel.Reason = text3;
		reasonModel.SetInt32(count);
		reasonModel.SetText2(string.IsNullOrWhiteSpace(text2) ? (value ?? string.Empty) : text2);
		return reasonModel;
	}

	private Task<IsSupportedModel> ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{
		return _bios.ResolveIsSupportedModelAsync(cancellationToken);
	}

	private Task<FileStreamManager> ResolveFileStreamManagerAsync(CancellationToken cancellationToken)
	{
		return _bios4.ResolveFileStreamManagerAsync(cancellationToken);
	}

	private Task<ErrorMessageModel2> ResolveErrorMessageModel2Async(CancellationToken cancellationToken)
	{
		return _bios.ResolveErrorMessageModel2Async(_fileStreamManager, cancellationToken);
	}
}
