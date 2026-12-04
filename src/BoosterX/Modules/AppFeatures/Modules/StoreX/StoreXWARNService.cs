using System;
using System.IO;
using System.Linq;
using System.Management.Automation;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.StoreX.Domain.Models;
using Microsoft.Win32;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public sealed class StoreXWARNService : IStoreXWARN4
{
	private object _state;

	private RegistryValueKind _registryValueKind;

	private bool _isEnabled;

	public void WriteRegistryValue()
	{
		try
		{
			if (_isEnabled)
			{
				WriteRegistryValue2();
			}
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\AppModelUnlock");
			_state = registryKey.GetValue("AllowDevelopmentWithoutDevLicense", null);
			_registryValueKind = ((_state == null) ? RegistryValueKind.DWord : registryKey.GetValueKind("AllowDevelopmentWithoutDevLicense"));
			_isEnabled = true;
			registryKey.SetValue("AllowDevelopmentWithoutDevLicense", 1, RegistryValueKind.DWord);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] EnableSideloading failed", exception);
			throw;
		}
	}

	void IStoreXWARN4.WriteRegistryValue()
	{

		this.WriteRegistryValue();
	}

	public void WriteRegistryValue2()
	{
		try
		{
			if (!_isEnabled)
			{
				return;
			}
			using RegistryKey registryKey = Registry.LocalMachine.CreateSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\AppModelUnlock");
			if (_state == null)
			{
				registryKey.DeleteValue("AllowDevelopmentWithoutDevLicense", throwOnMissingValue: false);
			}
			else
			{
				registryKey.SetValue("AllowDevelopmentWithoutDevLicense", _state, _registryValueKind);
			}
			_isEnabled = false;
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[StoreX-WARN] RestoreSideloading failed", exception);
			throw;
		}
	}

	void IStoreXWARN4.WriteRegistryValue2()
	{

		this.WriteRegistryValue2();
	}

	public async Task<MessageModel> ResolveMessageModelAsync(AppXPackage appXPackage, IProgress<double> progress, CancellationToken cancellationToken = default(CancellationToken))
	{
		if (string.IsNullOrWhiteSpace(appXPackage?.LocalPath))
		{
			return MessageModel.Create(CancelledMode.PackagePathInvalid, "Package location is empty", null);
		}
		if (!File.Exists(appXPackage.LocalPath))
		{
			return MessageModel.Create(CancelledMode.PackageNotFound, "Package file was not found: " + appXPackage.LocalPath, null);
		}
		return await Task.Run(delegate
		{
			try
			{
				cancellationToken.ThrowIfCancellationRequested();
				PowerShell powerShell = PowerShell.Create();
				try
				{
					powerShell.AddCommand("Add-AppxPackage").AddParameter("Path", appXPackage.LocalPath).AddParameter("ForceApplicationShutdown");
					powerShell.Streams.Progress.DataAdded += delegate(object value5, DataAddedEventArgs e5P1)
					{
						if (value5 is PSDataCollection<ProgressRecord> pSDataCollection)
						{
							ProgressRecord progressRecord = pSDataCollection[e5P1.Index];
							progress?.Report(progressRecord.PercentComplete);
						}
					};
					using (cancellationToken.Register(delegate
					{
						try
						{
							powerShell.BeginStop(delegate(IAsyncResult asyncResult11)
							{
								try
								{
									powerShell.EndStop(asyncResult11);
								}
								catch (Exception ex4)
								{
									AppLogger.Info("[StoreX] Stop deployment: " + ex4.Message);
								}
							}, null);
						}
						catch (Exception ex3)
						{
							AppLogger.Info("[StoreX] Stop deployment: " + ex3.Message);
						}
					}))
					{
						cancellationToken.ThrowIfCancellationRequested();
						powerShell.Invoke();
						cancellationToken.ThrowIfCancellationRequested();
						if (powerShell.Streams.Error.Count > 0)
						{
							string text = string.Join("; ", powerShell.Streams.Error.Select((System.Management.Automation.ErrorRecord errorRecord8) => errorRecord8.ToString()));
							string text2 = MatchPattern(text);
							return MessageModel.Create(CancelledMode.DeploymentFailed, "PowerShell errors: " + text, text2);
						}
						return MessageModel.GetInstance();
					}
				}
				finally
				{
					if (powerShell != null)
					{
						((IDisposable)powerShell).Dispose();
					}
				}
			}
			catch (Exception ex) when (cancellationToken.IsCancellationRequested || ex is OperationCanceledException)
			{
				return MessageModel.Create(CancelledMode.Cancelled, "Installation cancelled: " + ex.Message, null);
			}
			catch (Exception ex2)
			{
				string text3 = "Installation failed: " + ex2.Message;
				string text4 = MatchPattern(text3);
				return MessageModel.Create(CancelledMode.Unknown, text3, text4);
			}
		}).ConfigureAwait(continueOnCapturedContext: false);
	}

	Task<MessageModel> IStoreXWARN4.ResolveMessageModelAsync(AppXPackage appXPackage, IProgress<double> progress, CancellationToken cancellationToken = default(CancellationToken))
	{

		return this.ResolveMessageModelAsync(appXPackage, progress, cancellationToken);
	}

	private static string MatchPattern(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return null;
		}
		Match match = Regex.Match(value, "0x[0-9A-Fa-f]{8}");
		if (!match.Success)
		{
			return null;
		}
		return match.Value;
	}
}
