using System;
using System.IO;
using System.Management;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class AmdCpuStabilityHelper
{
	internal static AmdCpuStabilityResult ResolveAmdCpuStabilityResult(ActiveSessionService activeSessionService, Func<string> selector, Action<string> callback)
	{
		if (activeSessionService == null)
		{
			activeSessionService = new ActiveSessionService();
		}
		if (selector == null)
		{
			selector = QueryWmi;
		}
		if (callback == null)
		{
			callback = AppLogger.InfoInternal;
		}
		VersionModel8 versionModel;
		try
		{
			versionModel = activeSessionService.GetVersionModel8();
		}
		catch (Exception ex)
		{
			callback("[AmdCpuStability] recovery=Failed; reason=journal_read:" + ex.GetType().Name + "; journal_preserved=True; hardware_writes=0");
			return (AmdCpuStabilityResult)3;
		}
		if (versionModel == null)
		{
			callback("[AmdCpuStability] recovery=None; marker=none; hardware_writes=0");
			return (AmdCpuStabilityResult)0;
		}
		string text;
		try
		{
			text = selector();
		}
		catch (Exception ex2)
		{
			callback("[AmdCpuStability] recovery=Failed; reason=boot_identity:" + ex2.GetType().Name + "; journal_preserved=True; hardware_writes=0");
			return (AmdCpuStabilityResult)3;
		}
		if (Matches(versionModel.BootIdentity) && Matches(text))
		{
			if (string.Equals(versionModel.BootIdentity, text, StringComparison.Ordinal))
			{
				callback($"[AmdCpuStability] recovery=ActiveSameBoot; session={versionModel.SessionId}; journal_preserved=True; hardware_writes=0");
				return (AmdCpuStabilityResult)1;
			}
			try
			{
				activeSessionService.ApplyRecoveredUtcModel(new RecoveredUtcModel
				{
					RecoveredUtc = DateTime.UtcNow,
					SessionId = versionModel.SessionId,
					PreviousBootIdentity = versionModel.BootIdentity,
					CurrentBootIdentity = text,
					Status = PassedMode2.InterruptedByReboot,
					Classification = "UnexpectedRebootDuringStabilityTest",
					Causality = "TemporalCorrelationOnly",
					Session = versionModel,
					HardwareWrites = 0
				});
				activeSessionService.DeletePath();
				Action<string> action = callback;
				string[] obj = new string[20]
				{
					$"[AmdCpuStability] recovery=InterruptedByReboot; session={versionModel.SessionId}; ",
					"profile_session=",
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				Guid? profileSessionId = versionModel.ProfileSessionId;
				object obj2;
				if (profileSessionId.HasValue)
				{
					obj2 = profileSessionId.GetValueOrDefault().ToString();
					if (obj2 != null)
					{
						goto IL_01d5;
					}
				}
				obj2 = "-";
				goto IL_01d5;
				IL_0357:
				object obj3;
				obj[18] = (string)obj3;
				obj[19] = "; journal_deleted=True; hardware_writes=0";
				action(string.Concat(obj));
				return (AmdCpuStabilityResult)2;
				IL_0225:
				object obj4;
				obj[6] = (string)obj4;
				obj[7] = "; ccd=";
				int? ccdIndex = versionModel.CcdIndex;
				object obj5;
				if (ccdIndex.HasValue)
				{
					obj5 = ccdIndex.GetValueOrDefault().ToString();
					if (obj5 != null)
					{
						goto IL_025b;
					}
				}
				obj5 = "-";
				goto IL_025b;
				IL_01d5:
				obj[2] = (string)obj2;
				obj[3] = "; profile=";
				obj[4] = versionModel.Profile ?? "-";
				obj[5] = "; core=";
				ccdIndex = versionModel.PhysicalCoreIndex;
				if (ccdIndex.HasValue)
				{
					obj4 = ccdIndex.GetValueOrDefault().ToString();
					if (obj4 != null)
					{
						goto IL_0225;
					}
				}
				obj4 = "-";
				goto IL_0225;
				IL_025b:
				obj[8] = (string)obj5;
				obj[9] = "; core_in_ccd=";
				ccdIndex = versionModel.CoreIndexWithinCcd;
				object obj6;
				if (ccdIndex.HasValue)
				{
					obj6 = ccdIndex.GetValueOrDefault().ToString();
					if (obj6 != null)
					{
						goto IL_0293;
					}
				}
				obj6 = "-";
				goto IL_0293;
				IL_0293:
				obj[10] = (string)obj6;
				obj[11] = "; smu_core=";
				ccdIndex = versionModel.SmuCoreSelector;
				object obj7;
				if (ccdIndex.HasValue)
				{
					obj7 = ccdIndex.GetValueOrDefault().ToString();
					if (obj7 != null)
					{
						goto IL_02cb;
					}
				}
				obj7 = "-";
				goto IL_02cb;
				IL_031f:
				object obj8;
				obj[16] = (string)obj8;
				obj[17] = "/";
				ccdIndex = versionModel.TotalStages;
				if (ccdIndex.HasValue)
				{
					obj3 = ccdIndex.GetValueOrDefault().ToString();
					if (obj3 != null)
					{
						goto IL_0357;
					}
				}
				obj3 = "-";
				goto IL_0357;
				IL_02cb:
				obj[12] = (string)obj7;
				obj[13] = "; stage=";
				obj[14] = versionModel.Stage ?? "-";
				obj[15] = "; stage_index=";
				ccdIndex = versionModel.StageIndex;
				if (ccdIndex.HasValue)
				{
					obj8 = ccdIndex.GetValueOrDefault().ToString();
					if (obj8 != null)
					{
						goto IL_031f;
					}
				}
				obj8 = "-";
				goto IL_031f;
			}
			catch (Exception ex3)
			{
				callback($"[AmdCpuStability] recovery=Failed; reason=evidence_flush:{ex3.GetType().Name}; journal_preserved={File.Exists(activeSessionService.GetText())}; hardware_writes=0");
				return (AmdCpuStabilityResult)3;
			}
		}
		callback("[AmdCpuStability] recovery=Failed; reason=boot_identity_unavailable; journal_preserved=True; hardware_writes=0");
		return (AmdCpuStabilityResult)3;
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
							goto IL_004b;
						}
					}
					obj2 = "unknown";
					goto IL_004b;
				}
				goto end_IL_0017;
				IL_004b:
				return (string)obj2;
				end_IL_0017:;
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
		return "unknown";
	}

	private static bool Matches(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return !string.Equals(value, "unknown", StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}
}
