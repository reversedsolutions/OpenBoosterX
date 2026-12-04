using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdPboControlQualificationService
{
	internal sealed class SubEntry
	{
		private readonly bool _flag;

		private readonly RyzenSmuCommandResult _ryzenSmuCommandResult;

		internal SubEntry(bool enabled, RyzenSmuCommandResult ryzenSmuCommandResult)
		{
			_flag = enabled;
			_ryzenSmuCommandResult = ryzenSmuCommandResult;
		}

		internal bool GetFlag()
		{
			return _flag;
		}

		internal RyzenSmuCommandResult GetRyzenSmuCommandResult()
		{
			return _ryzenSmuCommandResult;
		}
	}

	private readonly MarkerService _markerService;

	private readonly Func<string> _factory;

	private readonly Func<CpuNameModel, CancellationToken, Task<SourceModel7>> _factory2;

	private readonly Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> _factory3;

	private readonly Func<string> _factory4;

	private readonly bool _isEnabled;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly Func<SourceModel7, bool> _factory5;

	private readonly Func<CpuNameModel, bool> _factory6;

	private readonly Func<CpuNameModel, AmdPboControl, string, string, CancellationToken, Task<SourceModel4>> _factory7;

	private readonly Func<CpuNameModel, AmdPboControl, bool> _factory8;

	internal AmdPboControlQualificationService()
		: this(new MarkerService(), (CpuNameModel cpuNameModel9, CancellationToken cancellationTo9P1) => new AmdPboPmLayoutService().ResolveSourceModel7AsyncCpuNameModel(cpuNameModel9, cancellationTo9P1, null, null), AmdPboControlQualificationHelper.ResolveRyzenSmuCommandResultRyzenSmuCommandRequest, AmdPboRecoveryHelper.QueryWmi, AmdPboHardwareQualificationService.Validate(), ExceptionHandler._exceptionHandler, AmdPboControlQualificationHelper.Matches, () => FirmwareIntentServiceHelper.ResolveCoreController36(AmdPboRecoveryHelper.QueryWmi(), null).GetText(), AmdRuntimeHelper.IsValidCpuNameModel, new HardwareSensorService2().ResolveSourceModel4Async)
	{
	}

	internal AmdPboControlQualificationService(MarkerService markerService, Func<CpuNameModel, CancellationToken, Task<SourceModel7>> selector, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector2, Func<string> selector3, bool flag4, ExceptionHandler exceptionHandler, Func<SourceModel7, bool> selector4, Func<string> selector5 = null, Func<CpuNameModel, bool> selector6 = null, Func<CpuNameModel, AmdPboControl, string, string, CancellationToken, Task<SourceModel4>> selector7 = null, Func<CpuNameModel, AmdPboControl, bool> selector8 = null)
	{
		_factory = selector5;
		_factory6 = selector6;
		_markerService = markerService;
		_factory2 = selector;
		_factory3 = selector2;
		_factory4 = selector3;
		_isEnabled = flag4;
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		_factory5 = selector4 ?? throw new ArgumentNullException("validateTelemetryIdentity");
		_factory7 = selector7;
		_factory8 = selector8 ?? new Func<CpuNameModel, AmdPboControl, bool>(CpuNameModelHelper.IsValidCpuNameModel);
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2> ResolveReasonModel2Async(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, bool flag2, Func<BoosterX.Core.CpuNameModel, bool> selector, CancellationToken cancellationToken)
	{
		using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken))
		{
			return await ResolveReasonModel2AsyncCpuNameModel(cpuNameModel, amdPboControl, flag2, selector, cancellationToken);
		}
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2> ResolveReasonModel2AsyncCpuNameModel(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, bool flag2, Func<BoosterX.Core.CpuNameModel, bool> selector, CancellationToken cancellationToken)
	{
		if (!flag2)
		{
			return CreateReasonModel2(amdPboControl, "Explicit user confirmation is required.", null);
		}
		string text = _factory?.Invoke();
		if (text != null)
		{
			return CreateReasonModel2(amdPboControl, text, null);
		}
		bool flag3;
		try
		{
			flag3 = _markerService.GetVersionModel2() != null;
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString($"[AmdPboControlQualification] control={amdPboControl}; phase=JournalRead; marker_read_failed=true; command_attempted=false", exception);
			return CreateReasonModel2(amdPboControl, "The qualification marker could not be read; no command was sent.", null);
		}
		bool flag4 = (uint)(amdPboControl - 2) <= 1u;
		SourceModel7 sourceModel;
		float? num;
		string text4;
		ExceptionHandler exceptionHandler;
		object obj;
		if (!flag4 || _factory7 == null)
		{
			if (amdPboControl == AmdPboControl.Tdc && _factory8(cpuNameModel, amdPboControl))
			{
				return CreateReasonModel2(amdPboControl, "ReviewedQualificationInForce: the exact-hardware TDC write (RSMU 0x57 plus the direct +0x20 limit readback) is already qualified on this CPU, so no repeat qualification write is required. The retired +0x50 secondary observation was reclassified as CPU/package power and does not affect this evidence.", null);
			}
			string text2 = ((amdPboControl == AmdPboControl.Tdc) ? CpuNameModelHelper.FormatText4(cpuNameModel, _isEnabled, flag3) : CpuNameModelHelper.FormatText(cpuNameModel, amdPboControl, flag2, _isEnabled, flag3, null));
			if (text2 != null)
			{
				return CreateReasonModel2(amdPboControl, text2, null);
			}
			try
			{
				sourceModel = await _factory2(cpuNameModel, cancellationToken);
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception exception2)
			{
				_exceptionHandler.RunActionString($"[AmdPboControlQualification] source=HardwareRuntime; control={amdPboControl}; prewrite_failed=true; command_attempted=false", exception2);
				return CreateReasonModel2(amdPboControl, "Prewrite telemetry failed. No command was sent.", null);
			}
			string text3 = CpuNameModelHelper.FormatTextCpuNameModel(cpuNameModel, amdPboControl, flag2, _isEnabled, flag3, sourceModel, _factory8);
			if (text3 != null)
			{
				return CreateReasonModel2(amdPboControl, text3, sourceModel);
			}
			num = CpuNameModelHelper.ResolveSingle(amdPboControl, sourceModel);
			text4 = _factory4();
			exceptionHandler = _exceptionHandler;
			if (sourceModel != null)
			{
				obj = sourceModel.GetText();
				if (obj != null)
				{
					goto IL_0383;
				}
			}
			obj = "-";
			goto IL_0383;
		}
		return await ResolveReasonModel2Async2(cpuNameModel, amdPboControl, flag2, selector, flag3, cancellationToken);
		IL_112c:
		object obj2;
		object obj3;
		((object[])obj2)[3] = obj3;
		((object[])obj2)[4] = "; live_validated=";
		SourceModel7 sourceModel2;
		SourceModel7 sourceModel3 = sourceModel2;
		object obj4;
		if (sourceModel3 != null)
		{
			obj4 = sourceModel3.GetFlag().ToString();
			if (obj4 != null)
			{
				goto IL_115d;
			}
		}
		obj4 = "-";
		goto IL_115d;
		IL_039f:
		object obj5;
		exceptionHandler.RunAction($"[AmdPboControlQualification] transaction={obj}; source={obj5}; phase=Baseline; control={amdPboControl}; " + $"pm_table=0x{sourceModel?.GetUInt32():X8}; telemetry_mode={sourceModel?.GetExplicitLiveMode()}; refresh_mode={sourceModel?.GetExplicitMode()}; live_validated={sourceModel?.GetFlag()}; observed_peak_a={FormatTextSingle(num)}.");
		VersionModel2 versionModel;
		RyzenSmuCommandResult ryzenSmuCommandResult;
		bool flag7;
		ExceptionHandler exceptionHandler3;
		if (string.Equals(sourceModel.Source, "HardwareRuntime", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(sourceModel.GetText()) && sourceModel.GetUInt64() != 0L && string.Equals(sourceModel.GetText2(), text4, StringComparison.Ordinal) && CpuNameModelHelper.TryGetValue(amdPboControl, num, out var count) && BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValue6(cpuNameModel.GetMatisseMode(), amdPboControl, count, out var ryzenSmuCommandRequest))
		{
			BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueAm4V2Mode(cpuNameModel.GetAm4V2Mode(), amdPboControl, out var stateModel);
			uint num2 = ((amdPboControl == AmdPboControl.ThermalLimit) ? count : checked(count * 1000));
			if (ryzenSmuCommandRequest.Mailbox == RyzenSmuMailbox.Rsmu && ryzenSmuCommandRequest.CommandId == stateModel.GetNullable() && ryzenSmuCommandRequest.Arguments.Count == 1 && ryzenSmuCommandRequest.Arguments[0] == num2)
			{
				_exceptionHandler.RunAction($"[AmdPboControlQualification] transaction={sourceModel.GetText()}; source=HardwareRuntime; phase=Prepared; control={amdPboControl}; " + $"observed_peak_a={FormatTextSingle(num)}; requested_a={count}; group={cpuNameModel.GetAm4V2Mode()}; mailbox={stateModel.GetRsmuMode()}; command=0x{ryzenSmuCommandRequest.CommandId:X2}; encoded={ryzenSmuCommandRequest.Arguments[0]}; pbo_writes=0.");
				BoosterX.Core.CpuNameModel cpuNameModel2 = new BoosterX.Core.CpuNameModel();
				cpuNameModel2.CpuName = cpuNameModel.CpuName;
				cpuNameModel2.SetAm4V2Mode(cpuNameModel.GetAm4V2Mode());
				cpuNameModel2.SetAmdPboControl(amdPboControl);
				cpuNameModel2.SetAmount(num.Value);
				cpuNameModel2.SetNumber(count);
				cpuNameModel2.SetText(stateModel.GetText2());
				cpuNameModel2.SetRsmuMode(stateModel.GetRsmuMode());
				cpuNameModel2.SetNumberUInt32(ryzenSmuCommandRequest.CommandId);
				cpuNameModel2.SetNumber2(ryzenSmuCommandRequest.Arguments[0]);
				cpuNameModel2.SetNumber3(sourceModel.GetUInt32());
				cpuNameModel2.SetNumberUInt64(sourceModel.GetUInt64());
				cpuNameModel2.SetTextString(text4);
				BoosterX.Core.CpuNameModel arg = cpuNameModel2;
				if (selector == null || !selector(arg))
				{
					return CreateReasonModel2(amdPboControl, "Final user confirmation was declined.", sourceModel);
				}
				if (!_factory5(sourceModel))
				{
					return CreateReasonModel2(amdPboControl, "The current boot or PM table identity changed after live telemetry validation.", sourceModel);
				}
				if (_factory6 != null && !_factory6(cpuNameModel))
				{
					return CreateReasonModel2(amdPboControl, "The live CPU or SMU identity changed before dispatch.", sourceModel);
				}
				if (!string.IsNullOrWhiteSpace(text4) && !string.Equals(text4, "unknown", StringComparison.OrdinalIgnoreCase))
				{
					versionModel = new VersionModel2
					{
						TransactionId = sourceModel.GetText(),
						BootIdentity = text4,
						CpuName = cpuNameModel.CpuName,
						Family = cpuNameModel.GetNullable().Value,
						Model = cpuNameModel.GetNullable2().Value,
						Stepping = cpuNameModel.GetNullable3().Value,
						PackageType = cpuNameModel.GetNullable4().Value,
						CodeName = cpuNameModel.GetMatisseMode(),
						ProtocolGroup = cpuNameModel.GetAm4V2Mode(),
						SmuVersion = cpuNameModel.GetUInt32Manager().GetNullable6().Value,
						PmTableVersion = sourceModel.GetUInt32(),
						PmTableBase = sourceModel.GetUInt64(),
						ObservedBaseline = num.Value,
						RequestedValue = count,
						Control = amdPboControl,
						Mailbox = stateModel.GetRsmuMode(),
						CommandId = ryzenSmuCommandRequest.CommandId,
						EncodedValue = ryzenSmuCommandRequest.Arguments[0],
						TimestampUtc = DateTime.UtcNow,
						Phase = "Applying",
						CommandAttempted = true,
						RebootRequired = true,
						PreviousResult = "None",
						Result = "Pending"
					};
					try
					{
						_markerService.EnsureDirectory(versionModel);
					}
					catch (Exception exception3)
					{
						_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={versionModel.TransactionId}; source=HardwareRuntime; phase=JournalIntent; control={amdPboControl}; " + "marker_write_failed=true; command_attempted=false; reboot_required=false", exception3);
						return CreateReasonModel2(amdPboControl, "The qualification journal could not be persisted; no command was sent.", sourceModel);
					}
					try
					{
						ryzenSmuCommandResult = _factory3(ryzenSmuCommandRequest);
						ExceptionHandler exceptionHandler2 = _exceptionHandler;
						string[] obj6 = new string[8]
						{
							$"[AmdPboControlQualification] transaction={versionModel.TransactionId}; source=HardwareRuntime; phase=Write; control={amdPboControl}; ",
							"transport=",
							null,
							null,
							null,
							null,
							null,
							null
						};
						object obj7;
						if (ryzenSmuCommandResult != null)
						{
							obj7 = ryzenSmuCommandResult.Status.ToString();
							if (obj7 != null)
							{
								goto IL_0a3a;
							}
						}
						obj7 = "-";
						goto IL_0a3a;
						IL_0acc:
						object obj8;
						obj6[6] = (string)obj8;
						obj6[7] = "; marker_flushed=true; reboot_required=true.";
						exceptionHandler2.RunAction(string.Concat(obj6));
						goto end_IL_09c2;
						IL_0a86:
						object obj9;
						obj6[4] = (string)obj9;
						obj6[5] = "; native_status=";
						if (ryzenSmuCommandResult != null)
						{
							int? nativeStatus = ryzenSmuCommandResult.NativeStatus;
							if (nativeStatus.HasValue)
							{
								obj8 = nativeStatus.GetValueOrDefault().ToString();
								if (obj8 != null)
								{
									goto IL_0acc;
								}
							}
						}
						obj8 = "-";
						goto IL_0acc;
						IL_0a3a:
						obj6[2] = (string)obj7;
						obj6[3] = "; smu_status=";
						if (ryzenSmuCommandResult != null)
						{
							RyzenSmuResponseStatus? smuStatus = ryzenSmuCommandResult.SmuStatus;
							if (smuStatus.HasValue)
							{
								obj9 = smuStatus.GetValueOrDefault().ToString();
								if (obj9 != null)
								{
									goto IL_0a86;
								}
							}
						}
						obj9 = "-";
						goto IL_0a86;
						end_IL_09c2:;
					}
					catch (Exception exception4)
					{
						_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={versionModel.TransactionId}; source=HardwareRuntime; phase=Write; control={amdPboControl}; transport=exception; reboot_required=true", exception4);
						return ResolveReasonModel2VersionModel2(versionModel, sourceModel, null, null, BlockedMode2.TransportAmbiguous, flag5: false);
					}
					if (ryzenSmuCommandResult == null || !ryzenSmuCommandResult.Success)
					{
						BlockedMode2 blockedMode = ((ryzenSmuCommandResult == null || ryzenSmuCommandResult.Status != RyzenSmuCommandStatus.SmuResponseFailure || !ryzenSmuCommandResult.SmuStatus.HasValue) ? BlockedMode2.TransportAmbiguous : BlockedMode2.CommandRejected);
						return ResolveReasonModel2VersionModel2(versionModel, sourceModel, null, ryzenSmuCommandResult, blockedMode, flag5: false);
					}
					versionModel.Phase = "Applied";
					versionModel.Result = "CommandAccepted";
					IsValidVersionModel22(versionModel, "AppliedJournal");
					sourceModel2 = null;
					bool flag5 = false;
					try
					{
						sourceModel2 = await _factory2(cpuNameModel, cancellationToken);
					}
					catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
					{
						flag5 = true;
						_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={versionModel.TransactionId}; source=HardwareRuntime; phase=PostWrite; control={amdPboControl}; postwrite_cancelled=true; command_attempted=true; reboot_required=true", null);
					}
					catch (Exception exception5)
					{
						flag5 = true;
						_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={versionModel.TransactionId}; source=HardwareRuntime; phase=PostWrite; control={amdPboControl}; postwrite_telemetry_failed=true; command_attempted=true; reboot_required=true", exception5);
					}
					float? num3 = CpuNameModelHelper.ResolveSingle(amdPboControl, sourceModel2);
					bool flag6;
					flag7 = (flag6 = !flag5 && CpuNameModelHelper.IsValidAmdPboControl(amdPboControl, sourceModel2) && (sourceModel2?.GetFlag2() ?? false) && string.Equals(sourceModel2.Source, "HardwareRuntime", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(sourceModel2.GetText()) && !string.Equals(sourceModel2.GetText(), sourceModel.GetText(), StringComparison.Ordinal) && string.Equals(sourceModel2.GetText2(), text4, StringComparison.Ordinal) && string.Equals(_factory4(), text4, StringComparison.Ordinal) && sourceModel2.GetUInt32() == sourceModel.GetUInt32() && sourceModel2.GetUInt64() == sourceModel.GetUInt64() && sourceModel2.GetMinimumModelManager().GetDateTime() >= versionModel.TimestampUtc && sourceModel2.GetMinimumModelManager4().GetNullable22() >= versionModel.TimestampUtc && sourceModel2.GetMinimumModelManager4().GetNullable22() <= DateTime.UtcNow && DateTime.UtcNow - sourceModel2.GetMinimumModelManager4().GetNullable22().Value <= TimeSpan.FromMinutes(5.0) && sourceModel2.GetMinimumModelManager4().GetNullable27().GetValueOrDefault() && sourceModel2.GetMinimumModelManager4().GetNullable28().GetValueOrDefault() && sourceModel2.GetMinimumModelManager4().GetNullable16() > sourceModel2.GetMinimumModelManager4().GetNullable15() && sourceModel2.GetMinimumModelManager4().GetNullable3().HasValue && Math.Abs(sourceModel2.GetMinimumModelManager4().GetNullable3().Value - (float)count) <= Math.Max(1f, (float)count * 0.02f) && _factory5(sourceModel2)) && CpuNameModelHelper.IsValidAmdPboControl2(amdPboControl, num.Value, num3, count);
					exceptionHandler3 = _exceptionHandler;
					obj2 = new string[11]
					{
						$"[AmdPboControlQualification] transaction={versionModel.TransactionId}; source=HardwareRuntime; phase=PostWrite; control={amdPboControl}; ",
						$"observed_peak_a={FormatTextSingle(num3)}; requested_a={count}; tdc_limit_after={FormatTextSingle(sourceModel2?.GetMinimumModelManager4()?.GetNullable3())}; telemetry_valid={flag6}; ",
						"telemetry_mode=",
						null,
						null,
						null,
						null,
						null,
						null,
						null,
						null
					};
					SourceModel7 sourceModel4 = sourceModel2;
					if (sourceModel4 != null)
					{
						obj3 = sourceModel4.GetExplicitLiveMode().ToString();
						if (obj3 != null)
						{
							goto IL_112c;
						}
					}
					obj3 = "-";
					goto IL_112c;
				}
				return CreateReasonModel2(amdPboControl, "Boot identity is unavailable; no command was sent.", sourceModel);
			}
			return CreateReasonModel2(amdPboControl, "The generic AM5_V1 mapping did not pass the qualification assertion.", sourceModel);
		}
		object obj10;
		if (sourceModel != null)
		{
			obj10 = sourceModel.GetText3();
			if (obj10 != null)
			{
				goto IL_0c3b;
			}
		}
		obj10 = "A safe reduction could not be derived from the observed baseline.";
		goto IL_0c3b;
		IL_0c3b:
		return CreateReasonModel2(amdPboControl, (string)obj10, sourceModel);
		IL_0383:
		if (sourceModel != null)
		{
			obj5 = sourceModel.Source;
			if (obj5 != null)
			{
				goto IL_039f;
			}
		}
		obj5 = "-";
		goto IL_039f;
		IL_118e:
		object obj11;
		((object[])obj2)[7] = obj11;
		((object[])obj2)[8] = "; effect=";
		((object[])obj2)[9] = (flag7 ? "observed" : "inconclusive");
		((object[])obj2)[10] = "; reboot_required=true.";
		exceptionHandler3.RunAction(string.Concat((string[])obj2));
		return ResolveReasonModel2VersionModel2(versionModel, sourceModel, sourceModel2, ryzenSmuCommandResult, flag7 ? BlockedMode2.AcceptedAndEffectObserved : BlockedMode2.AcceptedButEffectUnclear, flag7);
		IL_115d:
		((object[])obj2)[5] = obj4;
		((object[])obj2)[6] = "; workload_valid=";
		SourceModel7 sourceModel5 = sourceModel2;
		if (sourceModel5 != null)
		{
			obj11 = sourceModel5.GetFlag2().ToString();
			if (obj11 != null)
			{
				goto IL_118e;
			}
		}
		obj11 = "-";
		goto IL_118e;
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel2> ResolveReasonModel2Async2(CpuNameModel cpuNameModel, AmdPboControl amdPboControl, bool flag2, Func<BoosterX.Core.CpuNameModel, bool> selector, bool flag4, CancellationToken cancellationToken)
	{
		string text = CpuNameModelHelper.FormatText2(cpuNameModel, amdPboControl, flag2, flag4);
		if (text != null)
		{
			return CreateReasonModel2(amdPboControl, text, null);
		}
		string text2;
		try
		{
			text2 = _factory4();
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString($"[AmdPboControlQualification] control={amdPboControl}; phase=DirectBaselineIdentity; command_attempted=false", exception);
			return CreateReasonModel2(amdPboControl, "Boot identity is unavailable; no command was sent.", null);
		}
		object obj5;
		if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(text2, "unknown", StringComparison.OrdinalIgnoreCase))
		{
			string text3 = Guid.NewGuid().ToString("N");
			SourceModel4 sourceModel;
			try
			{
				sourceModel = await _factory7(cpuNameModel, amdPboControl, text3, text2, cancellationToken);
			}
			catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
			{
				throw;
			}
			catch (Exception exception2)
			{
				_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={text3}; source=HardwareRuntime; phase=DirectBaseline; control={amdPboControl}; " + "direct_read_failed=true; command_attempted=false", exception2);
				return CreateReasonModel2(amdPboControl, "Direct PM limit preflight failed. No command was sent.", null);
			}
			if (Matches(sourceModel, amdPboControl, text3, text2, sourceModel.GetUInt64()) && sourceModel.Validate())
			{
				float? num = sourceModel.ResolveSingle(amdPboControl);
				if (!CpuNameModelHelper.TryGetValueAmdPboControl(amdPboControl, num, sourceModel.GetNullable5(), out var count))
				{
					return CreateReasonModel2(amdPboControl, "A safe distinct direct-limit candidate could not be derived from the current PM state.", null);
				}
				if (BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueAm4V2Mode(cpuNameModel.GetAm4V2Mode(), amdPboControl, out var stateModel) && BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValue6(cpuNameModel.GetMatisseMode(), amdPboControl, count, out var ryzenSmuCommandRequest) && ryzenSmuCommandRequest.Mailbox == RyzenSmuMailbox.Rsmu && ryzenSmuCommandRequest.CommandId == stateModel.GetNullable() && ryzenSmuCommandRequest.Arguments.Count == 1)
				{
					_exceptionHandler.RunAction($"[AmdPboControlQualification] transaction={text3}; source=HardwareRuntime; phase=DirectBaseline; control={amdPboControl}; " + $"pm_table=0x{sourceModel.GetUInt32():X8}; pm_base=0x{sourceModel.GetUInt64():X16}; refresh={sourceModel.GetText3()}; " + $"direct_limit_before={FormatTextSingle(num)}; tctl_before={FormatTextSingle(sourceModel.GetNullable5())}; requested={count}; " + $"unit={stateModel.GetText2()}; mailbox={stateModel.GetRsmuMode()}; command=0x{ryzenSmuCommandRequest.CommandId:X2}; encoded={ryzenSmuCommandRequest.Arguments[0]}; workload=false; pbo_writes=0.");
					BoosterX.Core.CpuNameModel cpuNameModel2 = new BoosterX.Core.CpuNameModel();
					cpuNameModel2.CpuName = cpuNameModel.CpuName;
					cpuNameModel2.SetAm4V2Mode(cpuNameModel.GetAm4V2Mode());
					cpuNameModel2.SetAmdPboControl(amdPboControl);
					cpuNameModel2.SetAmount(num.Value);
					cpuNameModel2.SetNumber(count);
					cpuNameModel2.SetText(stateModel.GetText2());
					cpuNameModel2.SetRsmuMode(stateModel.GetRsmuMode());
					cpuNameModel2.SetNumberUInt32(ryzenSmuCommandRequest.CommandId);
					cpuNameModel2.SetNumber2(ryzenSmuCommandRequest.Arguments[0]);
					cpuNameModel2.SetNumber3(sourceModel.GetUInt32());
					cpuNameModel2.SetNumberUInt64(sourceModel.GetUInt64());
					cpuNameModel2.SetTextString(text2);
					cpuNameModel2.SetFlag(enabled: true);
					cpuNameModel2.SetSingle(num);
					cpuNameModel2.SetSingle2(sourceModel.GetNullable5());
					BoosterX.Core.CpuNameModel arg = cpuNameModel2;
					if (selector == null || !selector(arg))
					{
						return CreateReasonModel2(amdPboControl, "Final user confirmation was declined.", null);
					}
					if (!Matches(sourceModel, amdPboControl, text3, text2, sourceModel.GetUInt64()))
					{
						return CreateReasonModel2(amdPboControl, "The current boot or PM table identity changed after direct readback.", null);
					}
					if (_factory6 != null && !_factory6(cpuNameModel))
					{
						return CreateReasonModel2(amdPboControl, "The live CPU or SMU identity changed before dispatch.", null);
					}
					string text4 = _factory?.Invoke();
					if (text4 != null)
					{
						return CreateReasonModel2(amdPboControl, text4, null);
					}
					cancellationToken.ThrowIfCancellationRequested();
					VersionModel2 versionModel = new VersionModel2
					{
						TransactionId = text3,
						BootIdentity = text2,
						CpuName = cpuNameModel.CpuName,
						Family = cpuNameModel.GetNullable().Value,
						Model = cpuNameModel.GetNullable2().Value,
						Stepping = cpuNameModel.GetNullable3().Value,
						PackageType = cpuNameModel.GetNullable4().Value,
						CodeName = cpuNameModel.GetMatisseMode(),
						ProtocolGroup = cpuNameModel.GetAm4V2Mode(),
						SmuVersion = cpuNameModel.GetUInt32Manager().GetNullable6().Value,
						PmTableVersion = sourceModel.GetUInt32(),
						PmTableBase = sourceModel.GetUInt64(),
						ObservedBaseline = num.Value,
						RequestedValue = count,
						Control = amdPboControl,
						Mailbox = stateModel.GetRsmuMode(),
						CommandId = ryzenSmuCommandRequest.CommandId,
						EncodedValue = ryzenSmuCommandRequest.Arguments[0],
						TimestampUtc = DateTime.UtcNow,
						Phase = "Applying",
						CommandAttempted = true,
						RebootRequired = true,
						PreviousResult = "None",
						Result = "Pending",
						DirectLimitBefore = num,
						DirectTctlBefore = sourceModel.GetNullable5()
					};
					try
					{
						_markerService.EnsureDirectory(versionModel);
					}
					catch (Exception exception3)
					{
						_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={text3}; source=HardwareRuntime; phase=DirectJournalIntent; control={amdPboControl}; " + "marker_write_failed=true; command_attempted=false; reboot_required=false", exception3);
						return CreateReasonModel2(amdPboControl, "The qualification journal could not be persisted; no command was sent.", null);
					}
					RyzenSmuCommandResult ryzenSmuCommandResult;
					try
					{
						SubEntry subEntry = await Task.Run(() => cancellationToken.IsCancellationRequested ? new SubEntry(enabled: false, null) : new SubEntry(enabled: true, _factory3(ryzenSmuCommandRequest)));
						if (!subEntry.GetFlag())
						{
							return ResolveReasonModel2(versionModel, sourceModel, null, null, TransportRejectedMode.Cancelled, BlockedMode2.Blocked, flag6: false, flag7: false, flag8: false);
						}
						ryzenSmuCommandResult = subEntry.GetRyzenSmuCommandResult();
						ExceptionHandler exceptionHandler = _exceptionHandler;
						string[] obj = new string[8]
						{
							$"[AmdPboControlQualification] transaction={text3}; source=HardwareRuntime; phase=DirectWrite; control={amdPboControl}; ",
							"transport=",
							null,
							null,
							null,
							null,
							null,
							null
						};
						object obj2;
						if (ryzenSmuCommandResult != null)
						{
							obj2 = ryzenSmuCommandResult.Status.ToString();
							if (obj2 != null)
							{
								goto IL_09aa;
							}
						}
						obj2 = "-";
						goto IL_09aa;
						IL_09f6:
						object obj3;
						obj[4] = (string)obj3;
						obj[5] = "; native_status=";
						object obj4;
						if (ryzenSmuCommandResult != null)
						{
							int? nativeStatus = ryzenSmuCommandResult.NativeStatus;
							if (nativeStatus.HasValue)
							{
								obj4 = nativeStatus.GetValueOrDefault().ToString();
								if (obj4 != null)
								{
									goto IL_0a3c;
								}
							}
						}
						obj4 = "-";
						goto IL_0a3c;
						IL_09aa:
						obj[2] = (string)obj2;
						obj[3] = "; smu_status=";
						if (ryzenSmuCommandResult != null)
						{
							RyzenSmuResponseStatus? smuStatus = ryzenSmuCommandResult.SmuStatus;
							if (smuStatus.HasValue)
							{
								obj3 = smuStatus.GetValueOrDefault().ToString();
								if (obj3 != null)
								{
									goto IL_09f6;
								}
							}
						}
						obj3 = "-";
						goto IL_09f6;
						IL_0a3c:
						obj[6] = (string)obj4;
						obj[7] = "; parameter_writes=1; workload=false; marker_flushed=true; reboot_required=true.";
						exceptionHandler.RunAction(string.Concat(obj));
					}
					catch (Exception exception4)
					{
						_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={text3}; source=HardwareRuntime; phase=DirectWrite; control={amdPboControl}; " + "transport=exception; parameter_writes=1; reboot_required=true", exception4);
						return ResolveReasonModel2(versionModel, sourceModel, null, null, TransportRejectedMode.Error, BlockedMode2.TransportAmbiguous, flag6: false, flag7: true, flag8: true);
					}
					if (ryzenSmuCommandResult == null || !ryzenSmuCommandResult.Success)
					{
						return ResolveReasonModel2(versionModel, sourceModel, null, ryzenSmuCommandResult, TransportRejectedMode.TransportRejected, (ryzenSmuCommandResult == null || ryzenSmuCommandResult.Status != RyzenSmuCommandStatus.SmuResponseFailure || !ryzenSmuCommandResult.SmuStatus.HasValue) ? BlockedMode2.TransportAmbiguous : BlockedMode2.CommandRejected, flag6: false, flag7: true, flag8: true);
					}
					versionModel.Phase = "Applied";
					versionModel.Result = "CommandAccepted";
					IsValidVersionModel22(versionModel, "DirectAppliedJournal");
					SourceModel4 sourceModel2 = null;
					TransportRejectedMode transportRejectedMode;
					try
					{
						sourceModel2 = await _factory7(cpuNameModel, amdPboControl, text3, text2, cancellationToken);
						cancellationToken.ThrowIfCancellationRequested();
						transportRejectedMode = ((sourceModel2 == null || !sourceModel2.GetFlag() || !sourceModel2.GetFlag2() || !sourceModel2.Validate()) ? TransportRejectedMode.AcceptedButReadbackUnavailable : ((!Matches(sourceModel2, amdPboControl, text3, text2, sourceModel.GetUInt64()) || sourceModel2.GetDateTime() < versionModel.TimestampUtc) ? TransportRejectedMode.IdentityChanged : (IsValidSingle(sourceModel2.ResolveSingle(amdPboControl), count, amdPboControl) ? TransportRejectedMode.AcceptedAndLimitReadbackObserved : ((!IsValidSingle(sourceModel2.ResolveSingle(amdPboControl), num, amdPboControl)) ? TransportRejectedMode.TelemetryInsufficient : TransportRejectedMode.AcceptedButLimitUnchanged))));
					}
					catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
					{
						transportRejectedMode = TransportRejectedMode.Cancelled;
					}
					catch (Exception exception5)
					{
						transportRejectedMode = TransportRejectedMode.Error;
						_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={text3}; source=HardwareRuntime; phase=DirectPostReadback; control={amdPboControl}; " + "direct_read_failed=true; command_attempted=true; reboot_required=true", exception5);
					}
					bool flag5;
					BlockedMode2 blockedMode = ((flag5 = transportRejectedMode == TransportRejectedMode.AcceptedAndLimitReadbackObserved) ? BlockedMode2.AcceptedAndEffectObserved : BlockedMode2.AcceptedButEffectUnclear);
					_exceptionHandler.RunAction($"[AmdPboControlQualification] transaction={text3}; source=HardwareRuntime; phase=DirectPostReadback; control={amdPboControl}; " + "direct_limit_before=" + FormatTextSingle(num) + "; direct_limit_after=" + FormatTextSingle(sourceModel2?.ResolveSingle(amdPboControl)) + "; " + $"tctl_before={FormatTextSingle(sourceModel.GetNullable5())}; tctl_after={FormatTextSingle(sourceModel2?.GetNullable5())}; requested={count}; " + $"classification={transportRejectedMode}; readback_observed={flag5}; workload=false; reboot_required=true.");
					return ResolveReasonModel2(versionModel, sourceModel, sourceModel2, ryzenSmuCommandResult, transportRejectedMode, blockedMode, flag5, flag7: true, flag8: true);
				}
				return CreateReasonModel2(amdPboControl, "The exact direct-limit mapping did not pass the qualification assertion.", null);
			}
			if (sourceModel != null)
			{
				obj5 = sourceModel.GetText5();
				if (obj5 != null)
				{
					goto IL_0893;
				}
			}
			obj5 = "The direct PM limit readback is unavailable. No command was sent.";
			goto IL_0893;
		}
		return CreateReasonModel2(amdPboControl, "Boot identity is unavailable; no command was sent.", null);
		IL_0893:
		return CreateReasonModel2(amdPboControl, (string)obj5, null);
	}

	private bool Matches(SourceModel4 sourceModel4, AmdPboControl amdPboControl, string text2, string text3, ulong count4)
	{
		if (sourceModel4 != null && sourceModel4.GetAmdPboControl() == amdPboControl && string.Equals(sourceModel4.Source, "HardwareRuntime", StringComparison.Ordinal) && string.Equals(sourceModel4.GetText(), text2, StringComparison.Ordinal) && string.Equals(sourceModel4.GetText2(), text3, StringComparison.Ordinal) && sourceModel4.GetUInt32() == 5505284 && sourceModel4.GetUInt64() != 0L && sourceModel4.GetUInt64() == count4 && sourceModel4.GetFlag() && !string.IsNullOrWhiteSpace(sourceModel4.GetText4()))
		{
			try
			{
				return string.Equals(_factory4(), text3, StringComparison.Ordinal);
			}
			catch
			{
				return false;
			}
		}
		return false;
	}

	private static bool IsValidSingle(float? value, float? amount, AmdPboControl amdPboControl)
	{
		if (value.HasValue && amount.HasValue && !float.IsNaN(value.Value) && !float.IsInfinity(value.Value) && !float.IsNaN(amount.Value) && !float.IsInfinity(amount.Value))
		{
			float num = ((amdPboControl == AmdPboControl.ThermalLimit) ? Math.Max(0.5f, amount.Value * 0.01f) : Math.Max(1f, amount.Value * 0.02f));
			return Math.Abs(value.Value - amount.Value) <= num;
		}
		return false;
	}

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 ResolveReasonModel2(VersionModel2 versionModel2, SourceModel4 sourceModel4, SourceModel4 sourceModel42, RyzenSmuCommandResult ryzenSmuCommandResult, TransportRejectedMode transportRejectedMode, BlockedMode2 blockedMode2, bool flag6, bool flag7, bool flag8)
	{
		versionModel2.Phase = (flag7 ? "CompletedRebootRequired" : "CancelledBeforeDispatch");
		versionModel2.Result = FormatText(blockedMode2);
		versionModel2.DirectClassification = transportRejectedMode.ToString();
		versionModel2.DirectLimitAfter = sourceModel42?.ResolveSingle(versionModel2.Control);
		versionModel2.DirectTctlAfter = sourceModel42?.GetNullable5();
		versionModel2.CommandAttempted = flag7;
		versionModel2.RebootRequired = flag8;
		bool flag9 = IsValidVersionModel22(versionModel2, "DirectResultJournal");
		bool flag10 = IsValidVersionModel2(versionModel2, sourceModel4, sourceModel42, ryzenSmuCommandResult, blockedMode2, transportRejectedMode, flag6);
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] obj = new string[10]
		{
			$"[AmdPboQualification] session=DirectLimit; control={versionModel2.Control}; transaction={versionModel2.TransactionId}; cpu={versionModel2.CpuName}; ",
			$"smu=0x{versionModel2.SmuVersion:X8}; mailbox={versionModel2.Mailbox}; opcode=0x{versionModel2.CommandId:X2}; encoded_args=[{versionModel2.EncodedValue}]; ",
			$"requested={versionModel2.RequestedValue}; before_direct_limit={FormatTextSingle(sourceModel4?.ResolveSingle(versionModel2.Control))}; ",
			"after_direct_limit=",
			FormatTextSingle(sourceModel42?.ResolveSingle(versionModel2.Control)),
			"; transport=",
			null,
			null,
			null,
			null
		};
		object obj2;
		if (ryzenSmuCommandResult != null)
		{
			obj2 = ryzenSmuCommandResult.Status.ToString();
			if (obj2 != null)
			{
				goto IL_01ab;
			}
		}
		obj2 = "-";
		goto IL_01ab;
		IL_01ab:
		obj[6] = (string)obj2;
		obj[7] = "; ";
		object obj3;
		if (sourceModel42 != null)
		{
			obj3 = sourceModel42.GetText3();
			if (obj3 != null)
			{
				goto IL_01d0;
			}
		}
		obj3 = "-";
		goto IL_01d0;
		IL_01d0:
		obj[8] = $"readback={obj3}; verification={flag6}; classification={transportRejectedMode}; ";
		obj[9] = $"parameter_writes={(flag7 ? 1 : 0)}; reboot_required={flag8}.";
		exceptionHandler.RunAction(string.Concat(obj));
		ExceptionHandler exceptionHandler2 = _exceptionHandler;
		string text = $"[AmdPboControlQualification] transaction={versionModel2.TransactionId}; source=HardwareRuntime; phase=DirectResult; control={versionModel2.Control}; ";
		object obj4;
		if (ryzenSmuCommandResult != null)
		{
			obj4 = ryzenSmuCommandResult.Status.ToString();
			if (obj4 != null)
			{
				goto IL_0258;
			}
		}
		obj4 = "-";
		goto IL_0258;
		IL_0258:
		exceptionHandler2.RunAction(text + $"transport={obj4}; classification={transportRejectedMode}; readback_observed={flag6}; " + $"marker_saved={flag9}; evidence_saved={flag10}; parameter_writes={(flag7 ? 1 : 0)}; reboot_required={flag8}.");
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel2();
		reasonModel.Status = blockedMode2;
		reasonModel.Reason = transportRejectedMode.ToString();
		reasonModel.SetAmdPboControl(versionModel2.Control);
		reasonModel.SetUInt322(versionModel2.RequestedValue);
		reasonModel.SetFlag(ryzenSmuCommandResult?.Success ?? false);
		reasonModel.SetFlagBoolean(flag7);
		reasonModel.SetFlag2(flag6);
		reasonModel.SetFlag3(flag8);
		reasonModel.SetFlag4(!flag9 || !flag10);
		reasonModel.SetRyzenSmuCommandStatus(ryzenSmuCommandResult?.Status);
		reasonModel.SetInt32(ryzenSmuCommandResult?.NativeStatus);
		reasonModel.SetNumber(ryzenSmuCommandResult?.ReturnedSize ?? 0);
		reasonModel.SetRyzenSmuResponseStatus(ryzenSmuCommandResult?.SmuStatus);
		reasonModel.SetTransportRejectedMode(transportRejectedMode);
		reasonModel.SetSourceModel4(sourceModel4);
		reasonModel.SetSourceModel42(sourceModel42);
		reasonModel.SetFlag5(flag6);
		reasonModel.SetUInt32(null);
		return reasonModel;
	}

	private bool IsValidVersionModel2(VersionModel2 versionModel2, SourceModel4 sourceModel4, SourceModel4 sourceModel42, RyzenSmuCommandResult ryzenSmuCommandResult, BlockedMode2 blockedMode2, TransportRejectedMode transportRejectedMode, bool flag6)
	{
		try
		{
			_markerService.EnsureDirectory2(new
			{
				TransactionId = versionModel2.TransactionId,
				BootIdentity = versionModel2.BootIdentity,
				CpuName = versionModel2.CpuName,
				CodeName = versionModel2.CodeName,
				ProtocolGroup = versionModel2.ProtocolGroup,
				Control = versionModel2.Control,
				RequestedValue = versionModel2.RequestedValue,
				EncodedValue = versionModel2.EncodedValue,
				SmuVersion = versionModel2.SmuVersion,
				PmTableVersion = versionModel2.PmTableVersion,
				PmTableBase = versionModel2.PmTableBase,
				ObservedBaseline = versionModel2.ObservedBaseline,
				DirectLimitBefore = sourceModel4?.ResolveSingle(versionModel2.Control),
				DirectLimitAfter = sourceModel42?.ResolveSingle(versionModel2.Control),
				DirectTctlBefore = sourceModel4?.GetNullable5(),
				DirectTctlAfter = sourceModel42?.GetNullable5(),
				BeforeRefresh = sourceModel4?.GetText3(),
				AfterRefresh = sourceModel42?.GetText3(),
				BeforeSha256 = sourceModel4?.GetText4(),
				AfterSha256 = sourceModel42?.GetText4(),
				Transport = ryzenSmuCommandResult?.Status.ToString(),
				SmuStatus = ryzenSmuCommandResult?.SmuStatus?.ToString(),
				Classification = transportRejectedMode.ToString(),
				ReadbackObserved = flag6,
				Status = FormatText(blockedMode2),
				CommandAttempted = versionModel2.CommandAttempted,
				RebootRequired = versionModel2.RebootRequired,
				PreviousResult = versionModel2.PreviousResult,
				Result = versionModel2.Result
			});
			return true;
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={versionModel2.TransactionId}; phase=DirectEvidence; control={versionModel2.Control}; " + "evidence_write_failed=true; marker_preserved=true", exception);
			return false;
		}
	}

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 ResolveReasonModel2VersionModel2(VersionModel2 versionModel2, SourceModel7 sourceModel7, SourceModel7 sourceModel72, RyzenSmuCommandResult ryzenSmuCommandResult, BlockedMode2 blockedMode2, bool flag5)
	{
		versionModel2.Phase = "CompletedRebootRequired";
		versionModel2.Result = FormatText(blockedMode2);
		versionModel2.RebootRequired = true;
		float? num = CpuNameModelHelper.ResolveSingle(versionModel2.Control, sourceModel72);
		bool flag6 = IsValidVersionModel22(versionModel2, "ResultJournal");
		bool flag7 = IsValidVersionModel23(versionModel2, sourceModel7, sourceModel72, ryzenSmuCommandResult, blockedMode2, flag5, num);
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] obj = new string[11]
		{
			$"[AmdPboControlQualification] transaction={versionModel2.TransactionId}; source=HardwareRuntime; phase=Result; control={versionModel2.Control}; baseline={FormatTextSingle(versionModel2.ObservedBaseline)}; proposed={versionModel2.RequestedValue}; ",
			"transport=",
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
		object obj2;
		if (ryzenSmuCommandResult != null)
		{
			obj2 = ryzenSmuCommandResult.Status.ToString();
			if (obj2 != null)
			{
				goto IL_00d2;
			}
		}
		obj2 = "-";
		goto IL_00d2;
		IL_00d2:
		obj[2] = (string)obj2;
		obj[3] = "; post=";
		obj[4] = FormatTextSingle(num);
		obj[5] = "; tdc_limit_after=";
		obj[6] = FormatTextSingle(sourceModel72?.GetMinimumModelManager4()?.GetNullable3());
		obj[7] = "; effect=";
		obj[8] = (flag5 ? "observed" : "inconclusive");
		obj[9] = "; ";
		obj[10] = $"result={versionModel2.Result}; marker_saved={flag6}; evidence_saved={flag7}; reboot_required=true.";
		exceptionHandler.RunAction(string.Concat(obj));
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel2();
		reasonModel.Status = blockedMode2;
		reasonModel.Reason = versionModel2.Result;
		reasonModel.SetAmdPboControl(versionModel2.Control);
		reasonModel.SetUInt322(versionModel2.RequestedValue);
		reasonModel.SetFlag(ryzenSmuCommandResult?.Success ?? false);
		reasonModel.SetFlagBoolean(enabled: true);
		reasonModel.SetFlag2(flag5);
		reasonModel.SetFlag3(enabled: true);
		reasonModel.SetFlag4(!flag6 || !flag7);
		reasonModel.Before = sourceModel7;
		reasonModel.After = sourceModel72;
		reasonModel.SetRyzenSmuCommandStatus(ryzenSmuCommandResult?.Status);
		reasonModel.SetInt32(ryzenSmuCommandResult?.NativeStatus);
		reasonModel.SetNumber(ryzenSmuCommandResult?.ReturnedSize ?? 0);
		reasonModel.SetRyzenSmuResponseStatus(ryzenSmuCommandResult?.SmuStatus);
		return reasonModel;
	}

	private bool IsValidVersionModel22(VersionModel2 versionModel2, string text)
	{
		try
		{
			_markerService.EnsureDirectory(versionModel2);
			return true;
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={versionModel2.TransactionId}; phase={text}; control={versionModel2.Control}; " + $"marker_write_failed=true; command_attempted={versionModel2.CommandAttempted}; reboot_required={versionModel2.RebootRequired}", exception);
			return false;
		}
	}

	private bool IsValidVersionModel23(VersionModel2 versionModel2, SourceModel7 sourceModel7, SourceModel7 sourceModel72, RyzenSmuCommandResult ryzenSmuCommandResult, BlockedMode2 blockedMode2, bool flag5, float? amount6)
	{
		try
		{
			_markerService.EnsureDirectory2(new
			{
				TransactionId = versionModel2.TransactionId,
				BootIdentity = versionModel2.BootIdentity,
				CpuName = versionModel2.CpuName,
				CodeName = versionModel2.CodeName,
				ProtocolGroup = versionModel2.ProtocolGroup,
				Control = versionModel2.Control,
				RequestedValue = versionModel2.RequestedValue,
				EncodedValue = versionModel2.EncodedValue,
				SmuVersion = versionModel2.SmuVersion,
				PmTableVersion = versionModel2.PmTableVersion,
				PmTableBase = versionModel2.PmTableBase,
				ObservedBaseline = versionModel2.ObservedBaseline,
				Post = amount6,
				PostTdcLimit = sourceModel72?.GetMinimumModelManager4()?.GetNullable3(),
				PostTelemetryMode = sourceModel72?.GetExplicitLiveMode().ToString(),
				PostLiveTelemetryValidated = sourceModel72?.GetFlag(),
				PostWorkloadValid = sourceModel72?.GetFlag2(),
				Transport = ryzenSmuCommandResult?.Status.ToString(),
				SmuStatus = ryzenSmuCommandResult?.SmuStatus?.ToString(),
				Effect = flag5,
				Status = FormatText(blockedMode2),
				BaselineSource = sourceModel7?.Source,
				CommandAttempted = versionModel2.CommandAttempted,
				RebootRequired = versionModel2.RebootRequired,
				PreviousResult = versionModel2.PreviousResult,
				Result = versionModel2.Result
			});
			return true;
		}
		catch (Exception exception)
		{
			_exceptionHandler.RunActionString($"[AmdPboControlQualification] transaction={versionModel2.TransactionId}; phase=Evidence; control={versionModel2.Control}; " + "evidence_write_failed=true; marker_preserved=true", exception);
			return false;
		}
	}

	private static string FormatText(BlockedMode2 blockedMode2)
	{
		if (blockedMode2 != BlockedMode2.AcceptedButEffectUnclear)
		{
			return blockedMode2.ToString();
		}
		return "Inconclusive";
	}

	private static BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 CreateReasonModel2(AmdPboControl amdPboControl, string text, SourceModel7 sourceModel7)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel2 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel2();
		reasonModel.Status = BlockedMode2.Blocked;
		reasonModel.SetAmdPboControl(amdPboControl);
		reasonModel.Reason = text;
		reasonModel.Before = sourceModel7;
		return reasonModel;
	}

	private static string FormatTextSingle(float? value)
	{
		object obj;
		if (value.HasValue)
		{
			obj = value.GetValueOrDefault().ToString("F2", CultureInfo.InvariantCulture);
			if (obj != null)
			{
				goto IL_0030;
			}
		}
		obj = "-";
		goto IL_0030;
		IL_0030:
		return (string)obj;
	}
}
