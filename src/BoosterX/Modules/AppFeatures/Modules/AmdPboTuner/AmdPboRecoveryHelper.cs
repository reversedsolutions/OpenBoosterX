using System;
using System.IO;
using System.Management;
using System.Runtime.InteropServices;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class AmdPboRecoveryHelper
{
	internal static AmdPboRecoveryResult ResolveAmdPboRecoveryResult(MarkerService markerService, Func<string> selector, Action<string> callback)
	{
		if (markerService == null)
		{
			markerService = new MarkerService();
		}
		if (selector == null)
		{
			selector = QueryWmi;
		}
		if (callback == null)
		{
			callback = AppLogger.InfoInternal;
		}
		VersionModel2 versionModel;
		try
		{
			versionModel = markerService.GetVersionModel2();
		}
		catch (Exception ex)
		{
			callback("[AmdPboRecovery] result=Failed; reason=marker_read:" + ex.GetType().Name + "; marker_preserved=True");
			return (AmdPboRecoveryResult)3;
		}
		if (versionModel == null)
		{
			callback("[AmdPboRecovery] marker=none");
			return (AmdPboRecoveryResult)0;
		}
		string text = versionModel.BootIdentity ?? versionModel.BootId;
		string text2;
		try
		{
			text2 = selector();
		}
		catch (Exception ex2)
		{
			callback("[AmdPboRecovery] result=Failed; reason=boot_identity:" + ex2.GetType().Name + "; marker_preserved=True");
			return (AmdPboRecoveryResult)3;
		}
		callback($"[AmdPboRecovery] marker_found transaction={versionModel.TransactionId}; command_attempted={versionModel.CommandAttempted}; " + $"reboot_required={versionModel.RebootRequired}; old_boot={text}; current_boot={text2}");
		if (versionModel.CommandAttempted && versionModel.RebootRequired)
		{
			if (!string.IsNullOrWhiteSpace(text) && !string.IsNullOrWhiteSpace(text2) && Matches(text) && Matches(text2))
			{
				if (string.Equals(text, text2, StringComparison.Ordinal))
				{
					callback("[AmdPboRecovery] result=InterruptedCurrentBoot; smu_writes=0; marker_preserved=True");
					return (AmdPboRecoveryResult)1;
				}
				try
				{
					markerService.EnsureDirectory2(new
					{
						RecoveredTimestampUtc = DateTime.UtcNow,
						TransactionId = versionModel.TransactionId,
						PreviousBootIdentity = text,
						CurrentBootIdentity = text2,
						CpuName = versionModel.CpuName,
						CodeName = versionModel.CodeName,
						ProtocolGroup = versionModel.ProtocolGroup,
						SmuVersion = versionModel.SmuVersion,
						PmTableVersion = versionModel.PmTableVersion,
						RequestedPptWatts = versionModel.RequestedPptWatts,
						Control = versionModel.Control,
						RequestedValue = versionModel.RequestedValue,
						EncodedValue = versionModel.EncodedValue,
						Result = "RecoveredByReboot",
						PreviousPhase = versionModel.Phase,
						PreviousResult = versionModel.Result,
						FirmwareAuthorityRestored = true,
						FirmwareValuesUnknown = true,
						CurveOptimizerZeroAssumed = false,
						StartupWrites = 0
					});
					callback("[AmdPboRecovery] evidence_flushed=True; marker_deleted=False");
					markerService.DeletePath();
					callback("[AmdPboRecovery] result=RecoveredByReboot; smu_writes=0");
					callback("[AmdPboRecovery] evidence_flushed=True; marker_deleted=True");
					return (AmdPboRecoveryResult)2;
				}
				catch (Exception ex3)
				{
					callback($"[AmdPboRecovery] result=Failed; reason={ex3.GetType().Name}; marker_preserved={File.Exists(markerService.GetText())}");
					return (AmdPboRecoveryResult)3;
				}
			}
			callback("[AmdPboRecovery] result=Failed; reason=boot_identity_unavailable; marker_preserved=True");
			return (AmdPboRecoveryResult)3;
		}
		try
		{
			markerService.DeletePath();
			callback("[AmdPboRecovery] result=NoHardwareWrite; smu_writes=0; marker_deleted=True");
			return (AmdPboRecoveryResult)0;
		}
		catch (Exception ex4)
		{
			callback("[AmdPboRecovery] result=Failed; reason=marker_delete:" + ex4.GetType().Name + "; marker_preserved=True");
			return (AmdPboRecoveryResult)3;
		}
	}

	internal static string QueryWmi()
	{
		try
		{
			ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("SELECT LastBootUpTime FROM Win32_OperatingSystem");
			try
			{
				using ManagementObjectCollection.ManagementObjectEnumerator managementObjectEnumerator = managementObjectSearcher.Get().GetEnumerator();
				object obj2;
				if (managementObjectEnumerator.MoveNext())
				{
					object obj = ((ManagementObject)managementObjectEnumerator.Current)["LastBootUpTime"];
					if (obj != null)
					{
						obj2 = obj.ToString();
						if (obj2 != null)
						{
							goto IL_004e;
						}
					}
					obj2 = "unknown";
					goto IL_004e;
				}
				goto end_IL_0018;
				IL_004e:
				return (string)obj2;
				end_IL_0018:;
			}
			finally
			{
				((IDisposable)managementObjectSearcher).Dispose();
			}
		}
		catch (ManagementException)
		{
			return "unknown";
		}
		catch (UnauthorizedAccessException)
		{
			return "unknown";
		}
		catch (Exception ex3) when (((ex3 is COMException || ex3 is InvalidOperationException) ? 1 : 0) != 0)
		{
			return "unknown";
		}
		return "unknown";
	}

	internal static bool Matches(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return !string.Equals(value, "unknown", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
