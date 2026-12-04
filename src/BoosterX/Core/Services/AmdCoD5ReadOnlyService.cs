using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.Common.Utils.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Core;

internal sealed class AmdCoD5ReadOnlyService
{
	private readonly Func<uint, BoosterX.Modules.Common.Utils.Hardware.StatusModel> _selector;

	internal AmdCoD5ReadOnlyService(Func<uint, BoosterX.Modules.Common.Utils.Hardware.StatusModel> selector = null)
	{
		_selector = selector;
	}

	internal CpuIdentityModel ResolveCpuIdentityModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, bool flag2)
	{
		using (AmdOperationHelper.RunSynchronizedCancellationToken(default(CancellationToken)))
		{
			return ResolveCpuIdentityModel2(cpuNameModel, input1, flag2, null);
		}
	}

	internal CpuIdentityModel ResolveCpuIdentityModelCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, Func<string> selector)
	{
		using (AmdOperationHelper.RunSynchronizedCancellationToken(default(CancellationToken)))
		{
			return ResolveCpuIdentityModel4(cpuNameModel, input1, selector);
		}
	}

	internal CpuIdentityModel ResolveCpuIdentityModel2(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, bool flag2, Func<string> selector)
	{
		return ResolveCpuIdentityModel5(cpuNameModel, input1, flag2, selector, flag4: false, flag5: false);
	}

	internal CpuIdentityModel ResolveCpuIdentityModel3(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, Func<string> selector)
	{
		return ResolveCpuIdentityModel5(cpuNameModel, input1, flag2: false, selector, flag4: true, flag5: false);
	}

	internal CpuIdentityModel ResolveCpuIdentityModel4(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, Func<string> selector)
	{
		return ResolveCpuIdentityModel5(cpuNameModel, input1, flag2: false, selector, flag4: false, flag5: true);
	}

	private CpuIdentityModel ResolveCpuIdentityModel5(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, bool flag2, Func<string> selector, bool flag4, bool flag5)
	{
		string text = (flag5 ? FormatText(cpuNameModel, input1) : FormatTextCpuNameModel(cpuNameModel, input1, flag2, flag4));
		if (text != null)
		{
			return new CpuIdentityModel
			{
				Failure = text
			};
		}
		if (selector == null)
		{
			selector = AmdPboRecoveryHelper.QueryWmi;
		}
		DateTime utcNow = DateTime.UtcNow;
		string text2 = selector();
		if (flag5 && !AmdPboRecoveryHelper.Matches(text2))
		{
			return new CpuIdentityModel
			{
				Failure = "BootIdentityUnavailable"
			};
		}
		uint num = 213u;
		if (flag5 && BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.FamilyContractsHelper.CreateBoolean(cpuNameModel.GetCSummitCPUMode2(), PptMode.CurveOptimizerReadback, out var pptModeManager))
		{
			num = pptModeManager.GetNullable2().Value;
		}
		RyzenSmu ryzenSmu = null;
		try
		{
			bool num2;
			if (_selector == null)
			{
				ryzenSmu = new RyzenSmu();
				if (!flag5)
				{
					if (ryzenSmu.GetCodeName() == 16L)
					{
						num2 = ryzenSmu.GetSmuVersion() == 72614912;
						goto IL_013b;
					}
				}
				else if (cpuNameModel.GetUInt32Manager().GetNullable5().HasValue && ryzenSmu.GetCodeName() == cpuNameModel.GetUInt32Manager().GetNullable5().Value)
				{
					num2 = ryzenSmu.GetSmuVersion() == cpuNameModel.GetUInt32Manager().GetNullable6();
					goto IL_013b;
				}
				goto IL_013d;
			}
			goto IL_0154;
			IL_0154:
			List<PhysicalCoreIndexModel> list = new List<PhysicalCoreIndexModel>();
			foreach (NormalizedCoreIndexModel item in input1.GetReadOnlyList().OrderBy((NormalizedCoreIndexModel normalizedCore3) => normalizedCore3.NormalizedCoreIndex))
			{
				if (!(flag5 ? TryGetValueCSummitCPUMode(cpuNameModel.GetCSummitCPUMode2(), item, out var count, out var text3) : TryGetValue(item, out count, out text3)))
				{
					list.Add(new PhysicalCoreIndexModel
					{
						PhysicalCoreIndex = item.NormalizedCoreIndex,
						CcdHardwareId = item.CcdIndex,
						LocalCoreSelector = item.SmuCoreSelector,
						CoreWithinCcd = item.CoreIndexWithinCcd,
						TimestampUtc = DateTime.UtcNow,
						SkipReason = text3
					});
					continue;
				}
				BoosterX.Modules.Common.Utils.Hardware.StatusModel statusModel = ((_selector != null) ? _selector(count) : BoosterX.Modules.Common.Utils.Hardware.StatusModel.Create(ryzenSmu.ExecuteCommand(new RyzenSmuCommandRequest(RyzenSmuMailbox.Rsmu, num, count))));
				uint? obj;
				int? num3;
				if (statusModel != null)
				{
					num3 = statusModel.GetReadOnlyList()?.Count;
					int num4 = 0;
					if (num3 > 0)
					{
						obj = statusModel.GetReadOnlyList()[0];
						goto IL_02a4;
					}
				}
				obj = null;
				goto IL_02a4;
				IL_039e:
				object obj2;
				uint[] array;
				((PhysicalCoreIndexModel)obj2).RawOutputArguments = (IReadOnlyList<uint>)array;
				uint? responseArgument;
				((PhysicalCoreIndexModel)obj2).ResponseArgument0 = responseArgument;
				ushort? low;
				((PhysicalCoreIndexModel)obj2).Low16 = low;
				((PhysicalCoreIndexModel)obj2).SignedInt16Interpretation = (low.HasValue ? new short?((short)low.Value) : null);
				((PhysicalCoreIndexModel)obj2).TimestampUtc = DateTime.UtcNow;
				((PhysicalCoreIndexModel)obj2).SkipReason = statusModel?.GetText();
				PhysicalCoreIndexModel physicalCoreIndexModel = (PhysicalCoreIndexModel)obj2;
				list.Add(physicalCoreIndexModel);
				string[] obj3 = new string[8]
				{
					$"[AmdCoD5ReadOnly] core={physicalCoreIndexModel.PhysicalCoreIndex}; selector=0x{count:X8}; mailbox=Rsmu; opcode=0x{num:X2}; ",
					null,
					null,
					null,
					null,
					null,
					null,
					null
				};
				object arg = physicalCoreIndexModel.TransportStatus;
				num3 = physicalCoreIndexModel.NativeStatus;
				object obj4;
				if (num3.HasValue)
				{
					obj4 = num3.GetValueOrDefault().ToString();
					if (obj4 != null)
					{
						goto IL_046c;
					}
				}
				obj4 = "-";
				goto IL_046c;
				IL_049f:
				object obj5;
				obj3[1] = $"transport={arg}; native_status={obj4}; smu_status={obj5}; ";
				obj3[2] = "arg0=";
				obj3[3] = (responseArgument.HasValue ? $"0x{responseArgument.Value:X8}" : "-");
				obj3[4] = "; low16=";
				obj3[5] = (low.HasValue ? $"0x{low.Value:X4}" : "-");
				obj3[6] = "; ";
				short? signedInt16Interpretation = physicalCoreIndexModel.SignedInt16Interpretation;
				object obj6;
				if (signedInt16Interpretation.HasValue)
				{
					obj6 = signedInt16Interpretation.GetValueOrDefault().ToString();
					if (obj6 != null)
					{
						goto IL_0543;
					}
				}
				obj6 = "-";
				goto IL_0543;
				IL_0543:
				obj3[7] = $"signed_i16={obj6}; provenance={physicalCoreIndexModel.Provenance}; hardware_writes=0.";
				AppLogger.Info(string.Concat(obj3));
				continue;
				IL_046c:
				RyzenSmuResponseStatus? smuStatus = physicalCoreIndexModel.SmuStatus;
				if (smuStatus.HasValue)
				{
					obj5 = smuStatus.GetValueOrDefault().ToString();
					if (obj5 != null)
					{
						goto IL_049f;
					}
				}
				obj5 = "-";
				goto IL_049f;
				IL_02a4:
				responseArgument = obj;
				low = (responseArgument.HasValue ? new ushort?((ushort)responseArgument.Value) : null);
				obj2 = new PhysicalCoreIndexModel
				{
					PhysicalCoreIndex = item.NormalizedCoreIndex,
					CcdHardwareId = item.CcdIndex,
					LocalCoreSelector = item.SmuCoreSelector,
					CoreWithinCcd = item.CoreIndexWithinCcd,
					RequestedSelector = count,
					Opcode = num,
					TransportStatus = statusModel?.Status,
					NativeStatus = statusModel?.GetNullable(),
					SmuStatus = statusModel?.GetNullable2(),
					ReturnedSize = (statusModel?.GetUInt32() ?? 0)
				};
				if (statusModel != null)
				{
					IReadOnlyList<uint> readOnlyList = statusModel.GetReadOnlyList();
					if (readOnlyList != null)
					{
						array = readOnlyList.ToArray();
						if (array != null)
						{
							goto IL_039e;
						}
					}
				}
				array = Array.Empty<uint>();
				goto IL_039e;
			}
			CpuIdentityModel cpuIdentityModel = new CpuIdentityModel
			{
				Cores = list,
				StartedUtc = utcNow,
				CompletedUtc = DateTime.UtcNow,
				CpuIdentity = CpuNameModelHelper.FormatText(cpuNameModel),
				TopologyIdentity = CpuNameModelHelper.FormatTextNormalizedCoreIndexModelManager(input1),
				BootIdentity = text2,
				Failure = ((text2 == selector()) ? null : "BootIdentityChangedDuringRead")
			};
			AppLogger.Info($"[AmdCoD5ReadOnly] phase=Summary; cores_attempted={cpuIdentityModel.CoresAttempted}; cores_success={cpuIdentityModel.CoresSucceeded}; " + $"all_zero={cpuIdentityModel.AllZero}; uniform={cpuIdentityModel.Uniform}; varying={cpuIdentityModel.Varying}; transport_failures={cpuIdentityModel.TransportFailures}; " + $"provenance={ProvenanceKind.UnknownFirmwareOrRuntimeState}; hardware_writes=0.");
			return cpuIdentityModel;
			IL_013d:
			return new CpuIdentityModel
			{
				Failure = "RuntimeTargetChanged"
			};
			IL_013b:
			if (!num2)
			{
				goto IL_013d;
			}
			goto IL_0154;
		}
		catch (Exception ex)
		{
			AppLogger.WarnString("[AmdCoD5ReadOnly] Diagnostic failed", ex);
			return new CpuIdentityModel
			{
				Failure = ex.GetType().Name
			};
		}
		finally
		{
			ryzenSmu?.Close();
		}
	}

	internal static bool TryGetValue(NormalizedCoreIndexModel normalizedCoreIndexModel, out uint count, out string text2)
	{
		count = 0u;
		text2 = null;
		if (normalizedCoreIndexModel != null && normalizedCoreIndexModel.SelectorEvidence != 0 && normalizedCoreIndexModel.CcdIndex.HasValue && normalizedCoreIndexModel.SmuCoreSelector.HasValue)
		{
			int value = normalizedCoreIndexModel.CcdIndex.Value;
			bool flag = ((value < 0 || value > 15) ? true : false);
			bool flag2;
			if (!(flag2 = flag))
			{
				int value2 = normalizedCoreIndexModel.SmuCoreSelector.Value;
				bool flag3 = ((value2 < 0 || value2 > 7) ? true : false);
				flag2 = flag3;
			}
			if (flag2)
			{
				text2 = "SelectorOutOfRange";
				return false;
			}
			if (!(flag2 = !normalizedCoreIndexModel.CoreIndexWithinCcd.HasValue))
			{
				value = normalizedCoreIndexModel.CoreIndexWithinCcd.Value;
				flag = ((value < 0 || value > 7) ? true : false);
				flag2 = flag;
			}
			if (!flag2 && normalizedCoreIndexModel.CoreIndexWithinCcd == normalizedCoreIndexModel.SmuCoreSelector)
			{
				count = UInt32Helper2.CalculateValue(0, normalizedCoreIndexModel.CcdIndex.Value, normalizedCoreIndexModel.CoreIndexWithinCcd.Value);
				return true;
			}
			text2 = "CoreWithinCcdUnknown";
			return false;
		}
		text2 = "SelectorEvidenceInsufficient";
		return false;
	}

	internal static bool TryGetValueCSummitCPUMode(CSummitCPUMode cSummitCPUMode, NormalizedCoreIndexModel normalizedCoreIndexModel, out uint count2, out string text3)
	{
		if (!TryGetValue(normalizedCoreIndexModel, out count2, out text3))
		{
			return false;
		}
		if (BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.FamilyContractsHelper.CreateBoolean(cSummitCPUMode, PptMode.CurveOptimizerReadback, out var pptModeManager) && pptModeManager.GetNullable2().HasValue && pptModeManager.GetRsmuMode() == RsmuMode.Rsmu)
		{
			bool flag;
			switch (cSummitCPUMode)
			{
			default:
				flag = false;
				break;
			case CSummitCPUMode.CCezanneCPU:
			case CSummitCPUMode.CRembrandtCPU:
			case CSummitCPUMode.CPhoenixCPU:
				flag = true;
				break;
			}
			if (flag)
			{
				int? ccdIndex = normalizedCoreIndexModel.CcdIndex;
				if (!((ccdIndex.GetValueOrDefault() == 0) & ccdIndex.HasValue))
				{
					text3 = "ReadbackRequiresSingleCcd";
					return false;
				}
				count2 = (uint)normalizedCoreIndexModel.SmuCoreSelector.Value;
			}
			if ((uint)(cSummitCPUMode - 21) <= 1u)
			{
				int? ccdIndex = normalizedCoreIndexModel.CcdIndex;
				if (!((ccdIndex.GetValueOrDefault() == 0) & ccdIndex.HasValue))
				{
					goto IL_00e0;
				}
			}
			if (cSummitCPUMode != CSummitCPUMode.CStrixCPU || !(normalizedCoreIndexModel.CcdIndex > 1))
			{
				return true;
			}
			goto IL_00e0;
		}
		text3 = "ClassReadbackContractMissing";
		return false;
		IL_00e0:
		text3 = "ReadbackSelectorOutsideClassDomain";
		return false;
	}

	private static string FormatText(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		if (cpuNameModel != null && cpuNameModel.GetFlag() && BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.FamilyContractsHelper.CreateBoolean(cpuNameModel.GetCSummitCPUMode2(), PptMode.CurveOptimizerReadback, out var pptModeManager) && pptModeManager.GetNullable2().HasValue && pptModeManager.GetRsmuMode() == RsmuMode.Rsmu)
		{
			ReasonModel21 reasonModel = PackageTypeNotInClassTableHelper.ResolveReasonModel21(cpuNameModel.GetNullable(), cpuNameModel.GetNullable2(), cpuNameModel.GetNullable4());
			if (reasonModel.GetCSummitCPUMode() == cpuNameModel.GetCSummitCPUMode2() && reasonModel.GetFlag2())
			{
				BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
				if (uInt32Manager != null && uInt32Manager.GetNullable3().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable6().HasValue)
				{
					if (!BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.AmdTopologyHelper.ResolveNoActiveCoreInCcdService(input1).GetFlag())
					{
						return "TopologyUnavailable";
					}
					CSummitCPUMode cSummitCPUMode = cpuNameModel.GetCSummitCPUMode2();
					bool flag = ((cSummitCPUMode == CSummitCPUMode.CVermeerCPU || cSummitCPUMode == CSummitCPUMode.CStormPeakCPU) ? true : false);
					if (flag && input1.GetReadOnlyList().Any((NormalizedCoreIndexModel normalizedCore4) => normalizedCore4.SelectorEvidence != FullCcdContiguousMode.ApicAndSmuFuse))
					{
						return "PhysicalCcdMapUnavailable";
					}
					HashSet<uint> hashSet = new HashSet<uint>();
					foreach (NormalizedCoreIndexModel readOnly in input1.GetReadOnlyList())
					{
						if (TryGetValueCSummitCPUMode(cpuNameModel.GetCSummitCPUMode2(), readOnly, out var count, out var text))
						{
							if (!hashSet.Add(count))
							{
								return "DuplicatePhysicalSelector";
							}
							continue;
						}
						return text;
					}
					return null;
				}
				return "SmuPreflightIncomplete";
			}
			return "RuntimeTargetChanged";
		}
		return "UnsupportedCpu";
	}

	private static string FormatTextCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1, bool flag2, bool flag3)
	{
		if (!flag2 && !flag3)
		{
			return "DebugOnly";
		}
		if (cpuNameModel != null && cpuNameModel.GetMatisseMode() == MatisseMode.Raphael && cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97)
		{
			int? nullable = cpuNameModel.GetNullable4();
			if (((nullable.GetValueOrDefault() == 0) & nullable.HasValue) && (cpuNameModel.CpuName ?? string.Empty).IndexOf("7800X3D", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				if (flag3)
				{
					if (cpuNameModel.GetNullable3().GetValueOrDefault() == 2)
					{
						BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel.GetUInt32Manager();
						if (uInt32Manager != null && uInt32Manager.GetNullable4().GetValueOrDefault())
						{
							goto IL_00bf;
						}
					}
					return "QualificationTargetMismatch";
				}
				goto IL_00bf;
			}
		}
		return "UnsupportedCpu";
		IL_00bf:
		BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager2 = cpuNameModel.GetUInt32Manager();
		if (uInt32Manager2 != null && uInt32Manager2.GetNullable3().GetValueOrDefault() && cpuNameModel.GetUInt32Manager().GetNullable6().GetValueOrDefault() == 72614912)
		{
			int? nullable = input1?.GetReadOnlyList()?.Count;
			if (nullable.HasValue && nullable.GetValueOrDefault() > 0)
			{
				return null;
			}
			return "TopologyUnavailable";
		}
		return "SmuPreflightIncomplete";
	}
}
