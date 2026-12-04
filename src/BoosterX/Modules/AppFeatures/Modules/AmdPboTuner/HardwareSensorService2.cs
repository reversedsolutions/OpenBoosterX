using System;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class HardwareSensorService2
{
	internal Task<SourceModel4> ResolveSourceModel4Async(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, string text2, string text3, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		return Task.Run(() => ResolveSourceModel4(cpuNameModel, amdPboControl, text2, text3, cancellationToken), cancellationToken);
	}

	private static SourceModel4 ResolveSourceModel4(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, string text2, string text3, CancellationToken cancellationToken)
	{
		RyzenSmu ryzenSmu = null;
		checked
		{
			try
			{
				ryzenSmu = new RyzenSmu();
				long? num = cpuNameModel?.GetUInt32Manager()?.GetNullable5();
				SourceModel4 sourceModel2;
				object obj;
				if (num.HasValue)
				{
					long valueOrDefault = num.GetValueOrDefault();
					uint? nullable = cpuNameModel.GetUInt32Manager().GetNullable6();
					if (nullable.HasValue)
					{
						uint valueOrDefault2 = nullable.GetValueOrDefault();
						if (ryzenSmu.GetCodeName() == valueOrDefault && ryzenSmu.GetSmuVersion() == valueOrDefault2)
						{
							ryzenSmu.ResolvePmTable(out var version, out var tableBase);
							if (!TryGetValue(cpuNameModel, version, out var versionModel))
							{
								return ResolveSourceModel4AmdPboControl(amdPboControl, text2, text3, $"PM table 0x{version:X8} is not proven for {cpuNameModel.GetCSummitCPUMode2()}.");
							}
							cancellationToken.ThrowIfCancellationRequested();
							RyzenSmuPmTableUpdateResult ryzenSmuPmTableUpdateResult = ryzenSmu.TryUpdatePmTable();
							if (ryzenSmuPmTableUpdateResult != null && ryzenSmuPmTableUpdateResult.Status == RyzenSmuPmTableUpdateStatus.Success)
							{
								cancellationToken.ThrowIfCancellationRequested();
								long[] int64Array = ryzenSmu.ReadPmTable((int)unchecked(checked(versionModel.GetUInt32() + 8 - 1) / 8));
								if (!CryptoHelper6.ComputeHash(versionModel, int64Array, out var valuesModel))
								{
									return ResolveSourceModel4AmdPboControl(amdPboControl, text2, text3, "The canonical PM snapshot could not be parsed.");
								}
								cancellationToken.ThrowIfCancellationRequested();
								SourceModel4 sourceModel = new SourceModel4();
								sourceModel.SetAmdPboControl(amdPboControl);
								sourceModel.SetText(text2);
								sourceModel.Source = "HardwareRuntime";
								sourceModel.SetTextString(text3);
								sourceModel.SetNumber(version);
								sourceModel.SetNumberUInt64(tableBase);
								sourceModel.SetDateTime(DateTime.UtcNow);
								sourceModel.SetFlag(enabled: true);
								sourceModel.SetFlagBoolean(enabled: true);
								sourceModel.SetText2(ryzenSmuPmTableUpdateResult.Status.ToString());
								sourceModel.SetSingle(valuesModel.ResolveSingle(PptLimitMode.EdcLimit));
								sourceModel.SetSingle2(valuesModel.ResolveSingle(PptLimitMode.PptLimit));
								sourceModel.SetSingle3(valuesModel.ResolveSingle(PptLimitMode.TdcLimit));
								sourceModel.SetSingle4(valuesModel.ResolveSingle(PptLimitMode.ThermalLimit));
								sourceModel.SetSingle5(valuesModel.ResolveSingle(PptLimitMode.Tctl));
								sourceModel.SetText3(valuesModel.GetText());
								return sourceModel;
							}
							sourceModel2 = new SourceModel4();
							sourceModel2.SetAmdPboControl(amdPboControl);
							sourceModel2.SetText(text2);
							sourceModel2.Source = "HardwareRuntime";
							sourceModel2.SetTextString(text3);
							sourceModel2.SetNumber(version);
							sourceModel2.SetNumberUInt64(tableBase);
							sourceModel2.SetDateTime(DateTime.UtcNow);
							sourceModel2.SetFlag(enabled: true);
							sourceModel2.SetFlagBoolean(enabled: false);
							if (ryzenSmuPmTableUpdateResult != null)
							{
								obj = ryzenSmuPmTableUpdateResult.Status.ToString();
								if (obj != null)
								{
									goto IL_025e;
								}
							}
							obj = "Unavailable";
							goto IL_025e;
						}
					}
				}
				return ResolveSourceModel4AmdPboControl(amdPboControl, text2, text3, "The runtime RyzenSMU target changed after preflight.");
				IL_025e:
				sourceModel2.SetText2((string)obj);
				sourceModel2.SetText4("The canonical PM refresh did not complete.");
				return sourceModel2;
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception ex2)
			{
				return ResolveSourceModel4AmdPboControl(amdPboControl, text2, text3, "The canonical PM direct read failed: " + ex2.GetType().Name + ".");
			}
			finally
			{
				ryzenSmu?.Close();
			}
		}
	}

	internal static bool TryGetValue(CpuNameModel cpuNameModel, uint count, out VersionModel6 versionModel6)
	{
		versionModel6 = null;
		if (cpuNameModel != null && cpuNameModel.GetFlag() && CryptoHelper6.IsValidUInt32(count, cpuNameModel.GetCSummitCPUMode2()))
		{
			return CryptoHelper6.TryGetValueCSummitCPUMode(cpuNameModel.GetCSummitCPUMode2(), count, out versionModel6);
		}
		return false;
	}

	private static SourceModel4 ResolveSourceModel4AmdPboControl(AmdPboControl amdPboControl, string text, string text2, string text3)
	{
		SourceModel4 sourceModel = new SourceModel4();
		sourceModel.SetAmdPboControl(amdPboControl);
		sourceModel.SetText(text);
		sourceModel.Source = "HardwareRuntime";
		sourceModel.SetTextString(text2);
		sourceModel.SetDateTime(DateTime.UtcNow);
		sourceModel.SetFlag(enabled: false);
		sourceModel.SetFlagBoolean(enabled: false);
		sourceModel.SetText2("Failed");
		sourceModel.SetText4(text3);
		return sourceModel;
	}
}
