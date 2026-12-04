using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Management;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.Bios;

namespace BoosterX.Core;

public sealed class BiosService8 : IBios
{
	internal sealed class SubEntry
	{
		private int _number = -1;

		private bool _flag;

		private bool _flag2;

		private bool _flag3;

		private bool _flag4;

		private string _text = string.Empty;

		private string _text2 = string.Empty;

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public void SetFlag(bool enabled)
		{
			_flag = enabled;
		}

		public bool GetFlag2()
		{
			return _flag2;
		}

		public void SetFlagBoolean(bool enabled)
		{
			_flag2 = enabled;
		}

		public bool GetFlag3()
		{
			return _flag3;
		}

		public void SetFlag2(bool enabled)
		{
			_flag3 = enabled;
		}

		public bool GetFlag4()
		{
			return _flag4;
		}

		public void SetFlag3(bool enabled)
		{
			_flag4 = enabled;
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public string GetText2()
		{
			return _text2;
		}

		public void SetTextString(string value)
		{
			_text2 = value;
		}

		public string GetText3()
		{
			return (GetText() + Environment.NewLine + GetText2()).Trim();
		}
	}

	[CompilerGenerated]
	private sealed class ClosureScope_2_0
	{
		public Process process;

		internal void RunAction()
		{
			process.WaitForExit();
		}
	}

	[CompilerGenerated]
	internal sealed class LocalClosure
	{
		public string Text;

		public string Text2;

		public CancellationToken CancellationToken;

		public string Text3;

		public int Count;

		public Action Callback;

		internal async Task<SubEntry> LaunchProcessAsync()
		{
			try
			{
				ClosureScope_2_0 closure0 = new ClosureScope_2_0();
				string directoryName = Path.GetDirectoryName(Text);
				using (new FileStream(Text, FileMode.Open, FileAccess.Read, FileShare.Read))
				{
					using (new FileStream(Path.Combine(directoryName, "amifldrv64.sys"), FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						using (new FileStream(Path.Combine(directoryName, "amigendrv64.sys"), FileMode.Open, FileAccess.Read, FileShare.Read))
						{
							BoosterX.Modules.AppFeatures.Modules.Bios.BiosService.RunAction(Text, Text2);
							if (CancellationToken.IsCancellationRequested)
							{
								SubEntry subEntry = new SubEntry();
								subEntry.SetFlag3(enabled: true);
								return subEntry;
							}
							Process[] processesByName = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Text));
							bool flag = processesByName.Length != 0;
							Process[] array = processesByName;
							for (int i = 0; i < array.Length; i++)
							{
								array[i].Dispose();
							}
							if (!flag)
							{
								closure0.process = new Process
								{
									StartInfo = new ProcessStartInfo
									{
										FileName = Text,
										Arguments = Text3,
										WorkingDirectory = directoryName,
										UseShellExecute = false,
										RedirectStandardOutput = true,
										RedirectStandardError = true,
										StandardOutputEncoding = Encoding.UTF8,
										StandardErrorEncoding = Encoding.UTF8,
										CreateNoWindow = true
									}
								};
								try
								{
									closure0.process.Start();
									Volatile.Write(ref Count, 1);
									Task<string> task = closure0.process.StandardOutput.ReadToEndAsync();
									Task<string> task2 = closure0.process.StandardError.ReadToEndAsync();
									try
									{
										Callback?.Invoke();
									}
									catch (Exception exception)
									{
										AppLogger.WarnString("[BIOS] Process-start evidence could not be persisted", exception);
									}
									await Task.Run(delegate
									{
										closure0.process.WaitForExit();
									}).ConfigureAwait(continueOnCapturedContext: false);
									SubEntry subEntry2 = new SubEntry();
									subEntry2.SetFlag(enabled: true);
									subEntry2.SetFlagBoolean(enabled: true);
									subEntry2.SetNumber(closure0.process.ExitCode);
									SubEntry subEntry3 = subEntry2;
									subEntry3.SetText(await task.ConfigureAwait(continueOnCapturedContext: false));
									SubEntry subEntry4 = subEntry2;
									subEntry4.SetTextString(await task2.ConfigureAwait(continueOnCapturedContext: false));
									return subEntry2;
								}
								finally
								{
									if (closure0.process != null)
									{
										((IDisposable)closure0.process).Dispose();
									}
								}
							}
							SubEntry subEntry5 = new SubEntry();
							subEntry5.SetTextString("SCEWIN process still active; recovery review required.");
							return subEntry5;
						}
					}
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is SecurityException || ex is InvalidOperationException || ex is ArgumentException || ex is Win32Exception) ? 1 : 0) != 0)
			{
				SubEntry subEntry6 = new SubEntry();
				subEntry6.SetFlag(Volatile.Read(ref Count) != 0);
				subEntry6.SetTextString(ex.Message);
				return subEntry6;
			}
			finally
			{
				Interlocked.Exchange(ref _count, 0);
			}
		}
	}

	private static int _count;

	public Task<IsSupportedModel> ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{
		return Task.Run(delegate
		{
			cancellationToken.ThrowIfCancellationRequested();
			IsSupportedModel isSupportedModel = QueryWmi();
			if (!Environment.Is64BitOperatingSystem)
			{
				isSupportedModel.IsSupported = false;
				isSupportedModel.Reason = "64-bit operating system is required.";
				isSupportedModel.SetNotSupportedVendorMode(NotSupportedVendorMode.NotSupportedVendor);
				return isSupportedModel;
			}
			string text = isSupportedModel.GetText();
			if (!ValidateString(text, "American Megatrends") && !ValidateString(text, " AMI ") && !text.Equals("AMI", StringComparison.OrdinalIgnoreCase))
			{
				isSupportedModel.IsSupported = false;
				isSupportedModel.SetText(string.IsNullOrWhiteSpace(text) ? "UNKNOWN" : text);
				isSupportedModel.Reason = "Unsupported BIOS vendor: " + text;
				isSupportedModel.SetNotSupportedVendorMode(NotSupportedVendorMode.NotSupportedVendor);
				return isSupportedModel;
			}
			if (!Validate())
			{
				isSupportedModel.IsSupported = false;
				isSupportedModel.Reason = "Administrator rights are required.";
				isSupportedModel.SetNotSupportedVendorMode(NotSupportedVendorMode.DriverPermissionDenied);
				return isSupportedModel;
			}
			isSupportedModel.IsSupported = true;
			isSupportedModel.Reason = "Supported by AMI/SCEWIN provider.";
			isSupportedModel.SetNotSupportedVendorMode(NotSupportedVendorMode.None);
			return isSupportedModel;
		}, cancellationToken);
	}

	Task<IsSupportedModel> IBios.ResolveIsSupportedModelAsync(CancellationToken cancellationToken)
	{

		return this.ResolveIsSupportedModelAsync(cancellationToken);
	}

	public async Task<ErrorMessageModel2> ResolveErrorMessageModel2Async(FileStreamManager fileStreamManager, CancellationToken cancellationToken)
	{
		string text = fileStreamManager?.GetText();
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new ArgumentException("Output directory is required.", "outputDir");
		}
		string text2 = fileStreamManager.GetText2();
		if (!File.Exists(text2))
		{
			ErrorMessageModel2 errorMessageModel = new ErrorMessageModel2();
			errorMessageModel.SetFlag(enabled: false);
			errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.MissingToolBinary);
			errorMessageModel.ErrorMessage = "SCEWIN binary not found at " + text2;
			return errorMessageModel;
		}
		string text3 = Path.Combine(text, "nvram.txt");
		string text4 = "/V /O /S \"" + text3 + "\"";
		SubEntry subEntry = await CancelOperationAsync(text2, text4, text, cancellationToken, null, null).ConfigureAwait(continueOnCapturedContext: false);
		NotSupportedVendorMode notSupportedVendorMode = ResolveNotSupportedVendorMode(subEntry.GetNumber(), subEntry.GetText(), subEntry.GetText2(), NotSupportedVendorMode.ExportFailed);
		if (subEntry.GetNumber() == 0 && notSupportedVendorMode == NotSupportedVendorMode.None && File.Exists(text3))
		{
			AppLogger.Info("[BIOS] BIOS export completed to " + text3);
			ErrorMessageModel2 errorMessageModel2 = new ErrorMessageModel2();
			errorMessageModel2.SetFlag(enabled: true);
			errorMessageModel2.SetText(text3);
			errorMessageModel2.SetTextString(subEntry.GetText3());
			errorMessageModel2.SetNullable(subEntry.GetNumber());
			errorMessageModel2.SetNotSupportedVendorMode(NotSupportedVendorMode.None);
			return errorMessageModel2;
		}
		ErrorMessageModel2 errorMessageModel3 = new ErrorMessageModel2();
		errorMessageModel3.SetFlag(enabled: false);
		errorMessageModel3.SetNotSupportedVendorMode((notSupportedVendorMode == NotSupportedVendorMode.None) ? NotSupportedVendorMode.ExportFailed : notSupportedVendorMode);
		errorMessageModel3.ErrorMessage = $"SCEWIN export failed with code {subEntry.GetNumber()}";
		errorMessageModel3.SetNullable(subEntry.GetNumber());
		errorMessageModel3.SetTextString(subEntry.GetText3());
		return errorMessageModel3;
	}

	Task<ErrorMessageModel2> IBios.ResolveErrorMessageModel2Async(FileStreamManager fileStreamManager, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel2Async(fileStreamManager, cancellationToken);
	}

	public async Task<ErrorMessageModel3> ResolveErrorMessageModel3Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{
		if (actionManager2 == null)
		{
			throw new ArgumentNullException("request");
		}
		if (actionManager2.GetFileStreamManager() == null)
		{
			throw new ArgumentException("Tool session is required.", "request");
		}
		if (!string.IsNullOrWhiteSpace(actionManager2.GetText()) && File.Exists(actionManager2.GetText()))
		{
			if (!string.IsNullOrWhiteSpace(actionManager2.GetFileStreamManager().GetText2()) && File.Exists(actionManager2.GetFileStreamManager().GetText2()))
			{
				string text = "/I /S \"" + actionManager2.GetText() + "\"";
				SubEntry subEntry = await CancelOperationAsync(actionManager2.GetFileStreamManager().GetText2(), text, actionManager2.GetFileStreamManager().GetText(), cancellationToken, actionManager2.GetAction(), actionManager2.GetTimeSpan()).ConfigureAwait(continueOnCapturedContext: false);
				NotSupportedVendorMode notSupportedVendorMode = ResolveNotSupportedVendorMode(subEntry.GetNumber(), subEntry.GetText(), subEntry.GetText2(), NotSupportedVendorMode.ApplyFailed);
				if (subEntry.GetFlag2() && subEntry.GetNumber() == 0 && notSupportedVendorMode == NotSupportedVendorMode.None)
				{
					AppLogger.Info("[BIOS] BIOS apply completed from " + actionManager2.GetText());
					ErrorMessageModel3 errorMessageModel = new ErrorMessageModel3();
					errorMessageModel.SetFlag(enabled: true);
					errorMessageModel.SetText2(actionManager2.GetText());
					errorMessageModel.SetNotSupportedVendorMode(NotSupportedVendorMode.None);
					errorMessageModel.SetText4(subEntry.GetText3());
					errorMessageModel.SetNullable(subEntry.GetFlag2() ? new int?(subEntry.GetNumber()) : null);
					errorMessageModel.SetNullableBoolean(subEntry.GetFlag());
					errorMessageModel.SetFlagBoolean(subEntry.GetFlag2());
					errorMessageModel.SetFlag2(subEntry.GetFlag3());
					errorMessageModel.SetFlag3(subEntry.GetFlag4());
					errorMessageModel.SetText(subEntry.GetText());
					errorMessageModel.SetTextString(subEntry.GetText2());
					return errorMessageModel;
				}
				ErrorMessageModel3 errorMessageModel2 = new ErrorMessageModel3();
				errorMessageModel2.SetFlag(enabled: false);
				errorMessageModel2.SetText2(actionManager2.GetText());
				errorMessageModel2.SetNotSupportedVendorMode(notSupportedVendorMode);
				errorMessageModel2.ErrorMessage = $"SCEWIN import failed with code {subEntry.GetNumber()}";
				errorMessageModel2.SetText4(subEntry.GetText3());
				errorMessageModel2.SetNullable(subEntry.GetFlag2() ? new int?(subEntry.GetNumber()) : null);
				errorMessageModel2.SetNullableBoolean(subEntry.GetFlag());
				errorMessageModel2.SetFlagBoolean(subEntry.GetFlag2());
				errorMessageModel2.SetFlag2(subEntry.GetFlag3());
				errorMessageModel2.SetFlag3(subEntry.GetFlag4());
				errorMessageModel2.SetText(subEntry.GetText());
				errorMessageModel2.SetTextString(subEntry.GetText2());
				return errorMessageModel2;
			}
			ErrorMessageModel3 errorMessageModel3 = new ErrorMessageModel3();
			errorMessageModel3.SetFlag(enabled: false);
			errorMessageModel3.SetNullableBoolean(false);
			errorMessageModel3.SetNotSupportedVendorMode(NotSupportedVendorMode.MissingToolBinary);
			errorMessageModel3.ErrorMessage = "SCEWIN binary not found: " + actionManager2.GetFileStreamManager().GetText2();
			return errorMessageModel3;
		}
		ErrorMessageModel3 errorMessageModel4 = new ErrorMessageModel3();
		errorMessageModel4.SetFlag(enabled: false);
		errorMessageModel4.SetNullableBoolean(false);
		errorMessageModel4.SetNotSupportedVendorMode(NotSupportedVendorMode.ImportBuildFailed);
		errorMessageModel4.ErrorMessage = "BIOS import file not found: " + actionManager2.GetText();
		return errorMessageModel4;
	}

	Task<ErrorMessageModel3> IBios.ResolveErrorMessageModel3Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel3Async(actionManager2, cancellationToken);
	}

	public async Task<ErrorMessageModel4> ResolveErrorMessageModel4Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{
		ErrorMessageModel3 errorMessageModel = await ResolveErrorMessageModel3Async(actionManager2, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		ErrorMessageModel4 errorMessageModel2 = new ErrorMessageModel4();
		errorMessageModel2.SetFlag(errorMessageModel.GetFlag());
		string text;
		if (actionManager2 != null)
		{
			text = actionManager2.GetText();
			if (text != null)
			{
				goto IL_00b0;
			}
		}
		text = string.Empty;
		goto IL_00b0;
		IL_00b0:
		errorMessageModel2.SetText(text);
		errorMessageModel2.SetNotSupportedVendorMode((!errorMessageModel.GetFlag()) ? ((errorMessageModel.GetNotSupportedVendorMode() == NotSupportedVendorMode.None) ? NotSupportedVendorMode.RestoreFailed : errorMessageModel.GetNotSupportedVendorMode()) : NotSupportedVendorMode.None);
		errorMessageModel2.ErrorMessage = errorMessageModel.ErrorMessage;
		errorMessageModel2.SetTextString(errorMessageModel.GetText5());
		return errorMessageModel2;
	}

	Task<ErrorMessageModel4> IBios.ResolveErrorMessageModel4Async(ActionManager2 actionManager2, CancellationToken cancellationToken)
	{

		return this.ResolveErrorMessageModel4Async(actionManager2, cancellationToken);
	}

	internal static NotSupportedVendorMode ResolveNotSupportedVendorMode(int value, string text, string text2, NotSupportedVendorMode notSupportedVendorMode)
	{
		string value2 = text + Environment.NewLine + text2;
		if (ValidateString(value2, "platform identification failed"))
		{
			return NotSupportedVendorMode.PlatformIdentificationFailed;
		}
		if (!ValidateString(value2, "retrieving hii database") && !ValidateString(value2, "hii data does not have setup question") && !ValidateString(value2, "bios not compatible"))
		{
			if (ValidateString(value2, "not supported on this system"))
			{
				return NotSupportedVendorMode.NotSupportedFirmware;
			}
			if (!ValidateString(value2, "access is denied") && !ValidateString(value2, "administrator"))
			{
				if (!ValidateString(value2, "amifldrv") && !ValidateString(value2, "amigendrv") && (!ValidateString(value2, "driver") || !ValidateString(value2, "failed")))
				{
					if (!ValidateString(value2, "error in writing variable") && !ValidateString(value2, "system configuration not modified"))
					{
						if (value != 0)
						{
							return notSupportedVendorMode;
						}
						return NotSupportedVendorMode.None;
					}
					return NotSupportedVendorMode.VariableWriteProtected;
				}
				return NotSupportedVendorMode.DriverLoadFailed;
			}
			return NotSupportedVendorMode.DriverPermissionDenied;
		}
		return NotSupportedVendorMode.HiiUnavailable;
	}

	private static IsSupportedModel QueryWmi()
	{
		IsSupportedModel isSupportedModel = new IsSupportedModel();
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT Manufacturer, Product, Version FROM Win32_BaseBoard");
			try
			{
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject = (ManagementObject)managementObjectEnumerator.Current;
					isSupportedModel.SetTextString(Convert.ToString(managementObject["Manufacturer"]) ?? string.Empty);
					isSupportedModel.SetText2(Convert.ToString(managementObject["Product"]) ?? string.Empty);
					isSupportedModel.SetText3(Convert.ToString(managementObject["Version"]) ?? string.Empty);
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (Exception ex)
		{
			AppLogger.Warn("[BIOS] Failed to query motherboard identity: " + ex.Message);
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher2 = new ManagementObjectSearcher("SELECT Manufacturer, Model FROM Win32_ComputerSystem");
			try
			{
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher2.Get().GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject2 = (ManagementObject)managementObjectEnumerator.Current;
					isSupportedModel.SetText4(Convert.ToString(managementObject2["Manufacturer"]) ?? string.Empty);
					isSupportedModel.SetText5(Convert.ToString(managementObject2["Model"]) ?? string.Empty);
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher2).Dispose();
			}
		}
		catch (Exception ex2)
		{
			AppLogger.Warn("[BIOS] Failed to query system identity: " + ex2.Message);
		}
		try
		{
			ManagementObjectSearcher managementObjectSearcher3 = new ManagementObjectSearcher("SELECT Manufacturer, SMBIOSBIOSVersion, ReleaseDate FROM Win32_BIOS");
			try
			{
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher3.Get().GetEnumerator();
				if (managementObjectEnumerator.MoveNext())
				{
					ManagementObject managementObject3 = (ManagementObject)managementObjectEnumerator.Current;
					isSupportedModel.SetText(Convert.ToString(managementObject3["Manufacturer"]) ?? string.Empty);
					isSupportedModel.SetText6(Convert.ToString(managementObject3["SMBIOSBIOSVersion"]) ?? string.Empty);
					string text = Convert.ToString(managementObject3["ReleaseDate"]);
					if (!string.IsNullOrWhiteSpace(text))
					{
						try
						{
							isSupportedModel.SetText7(ManagementDateTimeConverter.ToDateTime(text).ToString("yyyy-MM-dd"));
						}
						catch (ArgumentOutOfRangeException)
						{
							isSupportedModel.SetText7(string.Empty);
						}
					}
				}
			}
			finally
			{
				((IDisposable)managementObjectSearcher3).Dispose();
			}
		}
		catch (Exception ex4)
		{
			AppLogger.Warn("[BIOS] Failed to query BIOS identity: " + ex4.Message);
		}
		return isSupportedModel;
	}

	private static bool Validate()
	{
		using WindowsIdentity windowsIdentity = WindowsIdentity.GetCurrent();
		if (windowsIdentity == null)
		{
			return false;
		}
		return new WindowsPrincipal(windowsIdentity).IsInRole(WindowsBuiltInRole.Administrator);
	}

	private async Task<SubEntry> CancelOperationAsync(string value, string text, string text2, CancellationToken cancellationToken, Action callback, TimeSpan? timeout)
	{
		LocalClosure localClosure = new LocalClosure();
		localClosure.Text = value;
		localClosure.Text2 = text2;
		localClosure.CancellationToken = cancellationToken;
		localClosure.Text3 = text;
		localClosure.Callback = callback;
		if (localClosure.CancellationToken.IsCancellationRequested)
		{
			SubEntry subEntry = new SubEntry();
			subEntry.SetFlag3(enabled: true);
			return subEntry;
		}
		if (Interlocked.CompareExchange(ref _count, 1, 0) == 0)
		{
			localClosure.Count = 0;
			Task<SubEntry> task14 = localClosure.LaunchProcessAsync();
			using CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
			Task task15 = Task.Delay(timeout ?? TimeSpan.FromMinutes(2.0), cancellationTokenSource.Token);
			Task task16 = Task.Delay(-1, localClosure.CancellationToken);
			if (await Task.WhenAny(task14, task15, task16).ConfigureAwait(continueOnCapturedContext: false) == task14)
			{
				cancellationTokenSource.Cancel();
				return await task14.ConfigureAwait(continueOnCapturedContext: false);
			}
			task14.ContinueWith(delegate(Task<SubEntry> task13)
			{
				AppLogger.WarnString("[BIOS] Pending process failed", task13.Exception);
			}, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted, TaskScheduler.Default);
			SubEntry subEntry2 = new SubEntry();
			subEntry2.SetFlag(Volatile.Read(ref localClosure.Count) != 0);
			subEntry2.SetFlag2(!localClosure.CancellationToken.IsCancellationRequested);
			subEntry2.SetFlag3(localClosure.CancellationToken.IsCancellationRequested);
			return subEntry2;
		}
		SubEntry subEntry3 = new SubEntry();
		subEntry3.SetTextString("BIOS process still active; recovery review required.");
		return subEntry3;
	}

	private static bool ValidateString(string value, string text)
	{
		if (!string.IsNullOrEmpty(value) && !string.IsNullOrEmpty(text))
		{
			return value.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		return false;
	}
}
