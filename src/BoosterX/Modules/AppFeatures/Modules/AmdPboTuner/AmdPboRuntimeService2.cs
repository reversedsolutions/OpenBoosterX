using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class AmdPboRuntimeService2
{
	private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

	private readonly RuntimeSessionService _runtimeSessionService;

	private readonly Func<string> _factory;

	private readonly Func<IReadOnlyList<RyzenSmuCommandRequest>, IReadOnlyList<RyzenSmuCommandResult>> _factory2;

	private readonly Func<CpuNameModel, AmdPboControl, bool> _factory3;

	private readonly Func<CpuNameModel, bool> _factory4;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly FirmwareIntentService _firmwareIntentService;

	private readonly AmdPboRuntimeService _amdPboRuntimeService;

	private readonly Func<uint> _factory5;

	private readonly bool _isEnabled;

	private readonly Action<string> _callback;

	internal AmdPboRuntimeService2(RuntimeSessionService runtimeSessionService = null, Func<string> selector = null, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector2 = null, Func<CpuNameModel, AmdPboControl, bool> selector3 = null, Func<IReadOnlyList<RyzenSmuCommandRequest>, IReadOnlyList<RyzenSmuCommandResult>> selector4 = null, ExceptionHandler exceptionHandler = null, Func<CpuNameModel, bool> selector5 = null, FirmwareIntentService firmwareIntentService = null, AmdPboRuntimeService amdPboRuntimeService = null, Func<uint> selector6 = null, Action<string> callback = null)
	{
		_runtimeSessionService = runtimeSessionService ?? new RuntimeSessionService();
		_factory = selector ?? new Func<string>(AmdPboRecoveryHelper.QueryWmi);
		_factory2 = selector4 ?? ((selector2 == null) ? new Func<IReadOnlyList<RyzenSmuCommandRequest>, IReadOnlyList<RyzenSmuCommandResult>>(HardwareSensorHelper.ResolveRyzenSmuCommandResultRyzenSmuCommandRequest) : ((Func<IReadOnlyList<RyzenSmuCommandRequest>, IReadOnlyList<RyzenSmuCommandResult>>)((IReadOnlyList<RyzenSmuCommandRequest> items37) => ResolveRyzenSmuCommandResult(items37, selector2))));
		_factory3 = selector3 ?? new Func<CpuNameModel, AmdPboControl, bool>(BoosterX.Core.CpuNameModelHelper2.IsValidCpuNameModel3);
		_exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		_factory4 = selector5 ?? ((selector2 != null || selector4 != null) ? null : new Func<CpuNameModel, bool>(AmdRuntimeHelper.IsValidCpuNameModel));
		_firmwareIntentService = firmwareIntentService ?? ((runtimeSessionService == null) ? FirmwareIntentService.Create() : null);
		_amdPboRuntimeService = amdPboRuntimeService ?? ((selector2 != null || selector4 != null) ? new AmdPboRuntimeService((CSummitCPUMode cSummitCPUMode13, AmdPboControl amdPboControl13P1, uint count213P2) => DetailModel2.Create(amdPboControl13P1)) : new AmdPboRuntimeService());
		_factory5 = selector6;
		_isEnabled = selector2 == null && selector4 == null;
		_callback = callback;
	}

	internal VersionModel9 ResolveVersionModel9(CpuNameModel cpuNameModel)
	{
		VersionModel9 versionModel = _runtimeSessionService.GetVersionModel9();
		if (versionModel == null)
		{
			return null;
		}
		string text = _factory();
		if (AmdPboRecoveryHelper.Matches(text) && !string.IsNullOrWhiteSpace(versionModel.BootIdentity))
		{
			bool flag = string.Equals(versionModel.BootIdentity, text, StringComparison.Ordinal);
			bool flag2 = string.Equals(versionModel.CpuKey, BoosterX.Core.CpuNameModelHelper2.FormatText(cpuNameModel), StringComparison.Ordinal);
			if (flag && flag2)
			{
				return versionModel;
			}
			try
			{
				_runtimeSessionService.RunAction(new
				{
					RecoveredTimestampUtc = DateTime.UtcNow,
					Classification = (flag ? "PlatformIdentityMismatch" : "InvalidatedByNewBoot"),
					PreviousBootIdentity = versionModel.BootIdentity,
					CurrentBootIdentity = text,
					CpuKey = versionModel.CpuKey,
					LastAcceptedValues = versionModel.LastAcceptedValues,
					PendingValues = versionModel.PendingValues,
					LastAttemptedValues = versionModel.LastAttemptedValues,
					BoostBaseMhz = versionModel.BoostBaseMhz,
					FirmwareValuesUnknown = true,
					CurveOptimizerZeroAssumed = false,
					GuessedWrites = 0,
					StartupWrites = 0
				});
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				_exceptionHandler.RunActionString("[AmdPboRuntime] journal invalidation archive failed; original journal preserved", ex);
			}
			return null;
		}
		return null;
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> ResolveReasonModel4Async(CpuNameModel cpuNameModel, uint count, CancellationToken cancellationToken)
	{
		return await ResolveReasonModel4Async2(cpuNameModel, new Dictionary<AmdPboControl, int> { [AmdPboControl.Ppt] = checked((int)count) }, cancellationToken);
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> ResolveReasonModel4AsyncCpuNameModel(CpuNameModel cpuNameModel, IReadOnlyDictionary<AmdPboControl, uint> map, CancellationToken cancellationToken)
	{
		return await ResolveReasonModel4Async2(cpuNameModel, map?.ToDictionary((KeyValuePair<AmdPboControl, uint> keyValuePair14) => keyValuePair14.Key, (KeyValuePair<AmdPboControl, uint> keyValuePair15) => checked((int)keyValuePair15.Value)), cancellationToken);
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> ResolveReasonModel4Async2(CpuNameModel cpuNameModel, IReadOnlyDictionary<AmdPboControl, int> map, CancellationToken cancellationToken)
	{
		return await ResolveReasonModel4Async3(cpuNameModel, map, cancellationToken, null);
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> ResolveReasonModel4Async3(CpuNameModel cpuNameModel, IReadOnlyDictionary<AmdPboControl, int> map, CancellationToken cancellationToken, string text3)
	{
		return await ResolveReasonModel4Async4(cpuNameModel, map, cancellationToken, text3, null, null);
	}

	internal async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> ResolveReasonModel4Async4(CpuNameModel cpuNameModel, IReadOnlyDictionary<AmdPboControl, int> map, CancellationToken cancellationToken, string text3, uint? count4, string text5)
	{
		text3 = (string.IsNullOrWhiteSpace(text3) ? Guid.NewGuid().ToString("N") : text3);
		map = map?.ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair16) => keyValuePair16.Key, (KeyValuePair<AmdPboControl, int> keyValuePair17) => keyValuePair17.Value);
		bool isEnabled = false;
		int count5 = 0;
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel;
		try
		{
			reasonModel = await RunSynchronizedAsync(cpuNameModel, map, cancellationToken, text3, count4, text5, delegate(int value45)
			{
				isEnabled = true;
				count5 = value45;
			});
		}
		catch (Exception ex)
		{
			_exceptionHandler.RunActionString("[AmdApplyException] tx_id=" + text3 + "; stage=runtime; type=" + ex.GetType().Name + ";", ex);
			BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel2 = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel4();
			reasonModel2.SetText(text3);
			reasonModel2.SetTextString(text5 ?? ComputeHash(map, count4.GetValueOrDefault()));
			BlockedMode3 status;
			if (isEnabled)
			{
				status = BlockedMode3.TransportAmbiguous;
			}
			else
			{
				BlockedMode3 blockedMode;
				if (ex is OperationCanceledException)
				{
					blockedMode = BlockedMode3.Cancelled;
				}
				else
				{
					bool flag = ((ex is IOException || ex is UnauthorizedAccessException) ? true : false);
					blockedMode = ((!flag) ? BlockedMode3.FailedBeforeDispatch : BlockedMode3.Blocked);
				}
				status = blockedMode;
			}
			reasonModel2.Status = status;
			reasonModel2.Reason = ex.GetType().Name;
			reasonModel2.SetFlag(isEnabled);
			reasonModel = reasonModel2;
		}
		string text6 = reasonModel.Status switch
		{
			BlockedMode3.Cancelled => "Cancelled", 
			BlockedMode3.Blocked => "Blocked", 
			BlockedMode3.Applied => "Applied", 
			BlockedMode3.PartiallyApplied => "PartiallyApplied", 
			_ => "Failed", 
		};
		_exceptionHandler.RunAction($"[AmdApplyResult] tx_id={text3}; plan_hash={reasonModel.GetText2()}; result={text6}; status={reasonModel.Status}; reason={reasonModel.Reason}; command_attempted={reasonModel.GetFlag()}; write_count_upper_bound={count5};");
		return reasonModel;
	}

	private async Task<BoosterX.Modules.Common.Utils.Hardware.ReasonModel4> RunSynchronizedAsync(CpuNameModel cpuNameModel, IReadOnlyDictionary<AmdPboControl, int> map, CancellationToken cancellationToken, string text3, uint? count4, string text5, Action<int> callback)
	{
		cancellationToken.ThrowIfCancellationRequested();
		string text6 = ComputeHash(map, 0u);
		VersionModel9 versionModel;
		try
		{
			versionModel = _runtimeSessionService.GetVersionModel9();
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return ResolveReasonModel4(map, null, text3, text6, "JournalReadFailed");
		}
		bool flag = versionModel != null && string.Equals(versionModel.BootIdentity, _factory(), StringComparison.Ordinal) && string.Equals(versionModel.CpuKey, BoosterX.Core.CpuNameModelHelper2.FormatText(cpuNameModel), StringComparison.Ordinal);
		if (versionModel != null && !flag)
		{
			versionModel = null;
		}
		if ((map?.ContainsKey(AmdPboControl.BoostOverride) ?? false) && versionModel != null && !versionModel.BoostBaseMhz.HasValue && versionModel.LastAcceptedValues.ContainsKey(AmdPboControl.BoostOverride))
		{
			return ResolveReasonModel4(map, versionModel, text3, text6, "OriginalBoostBaselineUnknown");
		}
		uint count5 = count4 ?? versionModel?.BoostBaseMhz ?? _factory5?.Invoke() ?? 0;
		if (count5 == 0 && _isEnabled)
		{
			AmdPboRuntimeService.TryGetValue(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, out count5);
		}
		text6 = ComputeHash(map, count5);
		if (!string.IsNullOrWhiteSpace(text5) && !string.Equals(text5, text6, StringComparison.Ordinal))
		{
			return ResolveReasonModel4(map, versionModel, text3, text6, "FrozenPlanHashMismatch");
		}
		ExceptionHandler exceptionHandler = _exceptionHandler;
		string[] obj = new string[15]
		{
			"[AmdApplyFreeze] tx_id=",
			text3,
			"; plan_hash=",
			text6,
			"; semantic_plan=",
			FormatText(map),
			"; ",
			$"wire_plan={FormatTextReadOnlyDictionary(map, count5)}; boost_base_mhz={count5}; ",
			"baseline_provenance=",
			(versionModel != null && versionModel.BoostBaseMhz.HasValue) ? "PersistedCurrentBootReference" : (count4.HasValue ? "FrozenClickReference" : "ObservedActiveReference"),
			"; fused_base_known=false; ",
			$"code_name={cpuNameModel?.GetMatisseMode()}; protocol={cpuNameModel?.GetAm4V2Mode()}; device_class={cpuNameModel?.GetCSummitCPUMode2()}; ",
			"capability_raw=",
			null,
			null
		};
		CpuNameModel cpuNameModel2 = cpuNameModel;
		object obj2;
		if (cpuNameModel2 != null)
		{
			BoosterX.Modules.Common.Utils.Hardware.UInt32Manager uInt32Manager = cpuNameModel2.GetUInt32Manager();
			if (uInt32Manager != null)
			{
				uint? nullable = uInt32Manager.GetNullable9();
				if (nullable.HasValue)
				{
					obj2 = nullable.GetValueOrDefault().ToString("X");
					if (obj2 != null)
					{
						goto IL_042c;
					}
				}
			}
		}
		obj2 = "-";
		goto IL_042c;
		IL_042c:
		obj[13] = (string)obj2;
		obj[14] = ";";
		exceptionHandler.RunAction(string.Concat(obj));
		if (map != null && map.Count != 0 && !map.Any((KeyValuePair<AmdPboControl, int> keyValuePair39) => !_factory3(cpuNameModel, keyValuePair39.Key) || !BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCpuNameModel(cpuNameModel, keyValuePair39.Key, keyValuePair39.Value, count5, out var _)))
		{
			List<(AmdPboControl, int, RyzenSmuCommandRequest)> list2 = map.OrderBy((KeyValuePair<AmdPboControl, int> keyValuePair18) => keyValuePair18.Key).Select(delegate(KeyValuePair<AmdPboControl, int> keyValuePair40)
			{
				BoosterX.Modules.Common.Utils.Hardware.HardwareSensorHelper.TryGetValueCpuNameModel(cpuNameModel, keyValuePair40.Key, keyValuePair40.Value, count5, out var ryzenSmuCommandRequest);
				return (keyValuePair40.Key, keyValuePair40.Value, ryzenSmuCommandRequest);
			}).ToList();
			_callback?.Invoke("Preflight");
			using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken))
			{
				await _semaphore.WaitAsync(cancellationToken);
				try
				{
					using (_runtimeSessionService.EnsureDirectory())
					{
						_callback?.Invoke("OperationLockAcquired");
						cancellationToken.ThrowIfCancellationRequested();
						string text7 = _factory();
						VersionModel9 versionModel2;
						try
						{
							versionModel2 = _runtimeSessionService.GetVersionModel9();
						}
						catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException) ? 1 : 0) != 0)
						{
							return ResolveReasonModel4(map, null, text3, text6, "JournalReadFailedUnderLock");
						}
						if (string.Equals(versionModel2?.TransactionId, text3, StringComparison.Ordinal))
						{
							return ResolveReasonModel4(map, versionModel2, text3, text6, "TransactionAlreadyRecorded");
						}
						if (map.ContainsKey(AmdPboControl.BoostOverride))
						{
							uint? nullable = versionModel2?.BoostBaseMhz;
							if (nullable.HasValue)
							{
								uint valueOrDefault = nullable.GetValueOrDefault();
								if (string.Equals(versionModel2.BootIdentity, text7, StringComparison.Ordinal) && valueOrDefault != count5)
								{
									return ResolveReasonModel4(map, versionModel2, text3, text6, "BoostBaselineChanged");
								}
							}
						}
						if ((versionModel2 == null || !versionModel2.ResumeRequired) && (versionModel2 == null || !(versionModel2.PendingValues?.Count > 0)) && !string.Equals(versionModel2?.LastResult, "Pending", StringComparison.Ordinal) && !string.Equals(versionModel2?.LastResult, "TransportAmbiguous", StringComparison.Ordinal) && (_firmwareIntentService == null || !FirmwareIntentServiceHelper.ResolveCoreController36(text7, _firmwareIntentService).Validate()) && !map.Any((KeyValuePair<AmdPboControl, int> keyValuePair41) => !_factory3(cpuNameModel, keyValuePair41.Key)))
						{
							if (!string.IsNullOrWhiteSpace(text7) && !string.Equals(text7, "unknown", StringComparison.OrdinalIgnoreCase))
							{
								if (_factory4 != null && !_factory4(cpuNameModel))
								{
									_exceptionHandler.RunActionString("[AmdPboRuntime] live SMU identity verification failed; no command was sent", null);
									return ResolveReasonModel4(map, ResolveVersionModel9(cpuNameModel), text3, text6, "LiveIdentityMismatch");
								}
								_exceptionHandler.RunAction("[AmdApplyGate] tx_id=" + text3 + "; result=passed; plan_hash=" + text6 + ";");
								_callback?.Invoke("IdentityRevalidated");
								VersionModel9 versionModel3 = ResolveVersionModel9(cpuNameModel) ?? new VersionModel9
								{
									BootIdentity = text7,
									CpuKey = BoosterX.Core.CpuNameModelHelper2.FormatText(cpuNameModel)
								};
								if (map.ContainsKey(AmdPboControl.BoostOverride) && !versionModel3.BoostBaseMhz.HasValue)
								{
									versionModel3.BoostBaseMhz = count5;
								}
								versionModel3.PendingValues = map.ToDictionary((KeyValuePair<AmdPboControl, int> keyValuePair19) => keyValuePair19.Key, (KeyValuePair<AmdPboControl, int> keyValuePair20) => keyValuePair20.Value);
								versionModel3.LastResult = "Pending";
								versionModel3.TransactionId = text3;
								versionModel3.PlanHash = text6;
								try
								{
									_callback?.Invoke("BeforePendingSave");
									_runtimeSessionService.EnsureDirectoryVersionModel9(versionModel3);
									_exceptionHandler.RunAction("[AmdJournal] tx_id=" + text3 + "; stage=pending; durable=true;");
								}
								catch (Exception ex3) when (((ex3 is IOException || ex3 is UnauthorizedAccessException) ? 1 : 0) != 0)
								{
									_exceptionHandler.RunActionString("[AmdPboRuntime] pending journal write failed; no command was sent", ex3);
									return ResolveReasonModel4(map, versionModel3, text3, text6, "PendingJournalWriteFailed");
								}
								_callback?.Invoke("AfterPendingSave");
								List<BoosterX.Modules.Common.Utils.Hardware.StatusModel2> list3 = new List<BoosterX.Modules.Common.Utils.Hardware.StatusModel2>(list2.Count);
								_callback?.Invoke("BeforeDispatch");
								cancellationToken.ThrowIfCancellationRequested();
								IReadOnlyList<RyzenSmuCommandResult> readOnlyList;
								try
								{
									IReadOnlyList<RyzenSmuCommandRequest> list = list2.Select(((AmdPboControl, int, RyzenSmuCommandRequest) valueTuple21) => valueTuple21.Item3).ToArray();
									_exceptionHandler.RunAction($"[AmdSmuDispatch] tx_id={text3}; commands={list.Count}; parameter_writes_before={AmdRuntimeSessionSummaryHelper.CalculateValue()};");
									callback(list.Count);
									readOnlyList = await Task.Run(() => _factory2(list));
									if (readOnlyList == null || readOnlyList.Count == 0)
									{
										readOnlyList = new RyzenSmuCommandResult[1];
									}
								}
								catch (Exception exception)
								{
									_exceptionHandler.RunActionString("[AmdPboRuntime] transaction outcome is ambiguous", exception);
									readOnlyList = new RyzenSmuCommandResult[1];
								}
								AmdRuntimeSessionSummaryHelper.AddEntry(Math.Min(list2.Count, readOnlyList.Count));
								_callback?.Invoke("AfterTransport");
								for (int num = 0; num < list2.Count; num++)
								{
									(AmdPboControl, int, RyzenSmuCommandRequest) tuple = list2[num];
									AmdPboControl item = tuple.Item1;
									int item2 = tuple.Item2;
									RyzenSmuCommandResult ryzenSmuCommandResult = ((readOnlyList == null || num >= readOnlyList.Count) ? null : readOnlyList[num]);
									BlockedMode3 blockedMode = ((num < (readOnlyList?.Count ?? 0)) ? ResolveBlockedMode3(ryzenSmuCommandResult) : BlockedMode3.NotAttempted);
									ExceptionHandler exceptionHandler2 = _exceptionHandler;
									object[] obj3 = new object[5] { text3, item, blockedMode, null, null };
									object obj4;
									if (ryzenSmuCommandResult != null)
									{
										obj4 = ryzenSmuCommandResult.Status.ToString();
										if (obj4 != null)
										{
											goto IL_0d47;
										}
									}
									obj4 = "unknown";
									goto IL_0d47;
									IL_0d47:
									obj3[3] = obj4;
									object obj5;
									if (ryzenSmuCommandResult != null)
									{
										obj5 = ryzenSmuCommandResult.SmuStatus.ToString();
										if (obj5 != null)
										{
											goto IL_0d71;
										}
									}
									obj5 = "unknown";
									goto IL_0d71;
									IL_0d71:
									obj3[4] = obj5;
									exceptionHandler2.RunAction(string.Format("[AmdSmuTransport] tx_id={0}; control={1}; status={2}; transport={3}; smu={4};", obj3));
									DetailModel2 detailModel = null;
									if (blockedMode == BlockedMode3.Applied && BoosterX.Core.CpuNameModelHelper2.IsValidCpuNameModel4(cpuNameModel, item))
									{
										uint num2 = ((list2[num].Item3.Arguments.Count > 0) ? list2[num].Item3.Arguments[0] : checked((uint)Math.Max(0, item2)));
										_callback?.Invoke("BeforeReadback");
										detailModel = _amdPboRuntimeService.ResolveDetailModel2(cpuNameModel?.GetCSummitCPUMode2() ?? CSummitCPUMode.Unknown, item, num2, count5);
										_callback?.Invoke("AfterReadback");
										if (detailModel == null)
										{
											detailModel = DetailModel2.CreateAmdPboControl(item, "NullReadback");
										}
										if (!detailModel.Validate())
										{
											blockedMode = BlockedMode3.EffectNotVerified;
										}
										RunAction(text3, item, item2, num2, detailModel);
									}
									list3.Add(ResolveStatusModel2(item, item2, ryzenSmuCommandResult, blockedMode, detailModel));
									if (blockedMode != BlockedMode3.NotAttempted)
									{
										versionModel3.LastAttemptedValues[item] = item2;
										if (blockedMode == BlockedMode3.Applied)
										{
											versionModel3.LastAcceptedValues[item] = item2;
											versionModel3.LastAppliedUtc = DateTime.UtcNow;
										}
									}
								}
								BlockedMode3 blockedMode2 = ((list3.All((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel222) => statusModel222.Status == BlockedMode3.Applied) && list3.Count == list2.Count) ? BlockedMode3.Applied : (list3.Any((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel223) => statusModel223.Status == BlockedMode3.Applied) ? BlockedMode3.PartiallyApplied : list3.First((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel224) => statusModel224.Status != BlockedMode3.NotAttempted).Status));
								foreach (BoosterX.Modules.Common.Utils.Hardware.StatusModel2 item3 in list3)
								{
									versionModel3.LastControlResults[item3.GetAmdPboControl()] = item3.Status.ToString();
								}
								if (!list3.Any(delegate(BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel225)
								{
									BlockedMode3 status = statusModel225.Status;
									return (status == BlockedMode3.TransportAmbiguous || status == BlockedMode3.EffectNotVerified) ? true : false;
								}))
								{
									versionModel3.PendingValues.Clear();
								}
								versionModel3.LastResult = blockedMode2.ToString();
								try
								{
									_callback?.Invoke("BeforeResultSave");
									_runtimeSessionService.EnsureDirectoryVersionModel9(versionModel3);
									_exceptionHandler.RunAction($"[AmdRuntimeCommit] tx_id={text3}; durable=true; result={blockedMode2}; accepted={FormatText(versionModel3.LastAcceptedValues)};");
								}
								catch (Exception ex4) when (((ex4 is IOException || ex4 is UnauthorizedAccessException) ? 1 : 0) != 0)
								{
									_exceptionHandler.RunActionString("[AmdPboRuntime] result journal write failed after dispatch; pending journal preserved", ex4);
									blockedMode2 = BlockedMode3.TransportAmbiguous;
								}
								_callback?.Invoke("AfterResultSave");
								_exceptionHandler.RunAction(string.Format("[AmdPboRuntime] controls={0}; result={1}; reboot_restores_firmware=true.", string.Join(",", list3.Select((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel226) => $"{statusModel226.GetAmdPboControl()}:{statusModel226.Status}")), blockedMode2));
								BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel4();
								reasonModel.SetText(text3);
								reasonModel.SetTextString(text6);
								reasonModel.Status = blockedMode2;
								reasonModel.SetNumber((map.TryGetValue(AmdPboControl.Ppt, out var value) && value >= 0) ? checked((uint)value) : 0u);
								reasonModel.SetUInt32(versionModel3.UInt32);
								reasonModel.SetRyzenSmuCommandStatus(list3.LastOrDefault((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel227) => statusModel227.Status != BlockedMode3.NotAttempted)?.GetNullable());
								reasonModel.SetRyzenSmuResponseStatus(list3.LastOrDefault((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel228) => statusModel228.Status != BlockedMode3.NotAttempted)?.GetNullable2());
								reasonModel.SetFlag(list3.Any((BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel229) => statusModel229.Status != BlockedMode3.NotAttempted));
								reasonModel.SetStatusModel2(list3);
								return reasonModel;
							}
							return ResolveReasonModel4(map, ResolveVersionModel9(cpuNameModel), text3, text6, "UnknownBootIdentity");
						}
						return ResolveReasonModel4(map, versionModel2, text3, text6, "RuntimeGateRejected");
					}
				}
				finally
				{
					_semaphore.Release();
				}
			}
		}
		return ResolveReasonModel4(map, versionModel, text3, text6, "PreflightRejected");
	}

	private static BlockedMode3 ResolveBlockedMode3(RyzenSmuCommandResult ryzenSmuCommandResult)
	{
		if (ryzenSmuCommandResult != null && ryzenSmuCommandResult.Success)
		{
			return BlockedMode3.Applied;
		}
		if (ryzenSmuCommandResult != null && ryzenSmuCommandResult.Status == RyzenSmuCommandStatus.SmuResponseFailure && ryzenSmuCommandResult.SmuStatus.HasValue)
		{
			return BlockedMode3.CommandRejected;
		}
		return BlockedMode3.TransportAmbiguous;
	}

	private static BoosterX.Modules.Common.Utils.Hardware.StatusModel2 ResolveStatusModel2(AmdPboControl amdPboControl, int count, RyzenSmuCommandResult ryzenSmuCommandResult, BlockedMode3 blockedMode3, DetailModel2 detailModel2)
	{
		BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel = new BoosterX.Modules.Common.Utils.Hardware.StatusModel2();
		statusModel.SetAmdPboControl(amdPboControl);
		statusModel.SetNumber(count);
		statusModel.Status = blockedMode3;
		statusModel.SetRyzenSmuCommandStatus(ryzenSmuCommandResult?.Status);
		statusModel.SetRyzenSmuResponseStatus(ryzenSmuCommandResult?.SmuStatus);
		statusModel.SetNotApplicableMode2(detailModel2?.GetNotApplicableMode2() ?? NotApplicableMode2.NotApplicable);
		statusModel.SetText(detailModel2?.Detail);
		return statusModel;
	}

	private void RunAction(string value, AmdPboControl amdPboControl, int count2, uint count3, DetailModel2 detailModel2)
	{
		string text = amdPboControl switch
		{
			AmdPboControl.BoostOverride => "[AmdBoost]", 
			AmdPboControl.Scalar => "[AmdScalar]", 
			_ => "[AmdEffect]", 
		};
		_exceptionHandler.RunAction(string.Format("[AmdReadback] tx_id={0}; control={1}; requested_wire={2}; value={3}; provenance={4};", value, amdPboControl, count3, detailModel2.GetNullable3().HasValue ? detailModel2.GetNullable3().Value.ToString("0.####") : "-", detailModel2.GetText() ?? "-"));
		_exceptionHandler.RunAction(string.Format("[AmdEffectVerification] tx_id={0}; control={1}; result={2}; verification={3};", value, amdPboControl, detailModel2.Validate() ? "confirmed" : "not_confirmed", detailModel2.GetNotApplicableMode2()));
		_exceptionHandler.RunAction($"{text} tx_id={value}; {detailModel2.Detail}; verification={detailModel2.GetNotApplicableMode2()}; requested_semantic={count2}; requested_wire={count3}; " + "readback=" + (detailModel2.GetNullable3().HasValue ? detailModel2.GetNullable3().Value.ToString("0.####") : "-") + "; result=" + (detailModel2.Validate() ? "confirmed" : "not_confirmed") + ";");
	}

	private static IReadOnlyList<RyzenSmuCommandResult> ResolveRyzenSmuCommandResult(IReadOnlyList<RyzenSmuCommandRequest> items, Func<RyzenSmuCommandRequest, RyzenSmuCommandResult> selector)
	{
		List<RyzenSmuCommandResult> list = new List<RyzenSmuCommandResult>(items.Count);
		foreach (RyzenSmuCommandRequest item in items)
		{
			RyzenSmuCommandResult ryzenSmuCommandResult = selector(item);
			list.Add(ryzenSmuCommandResult);
			if (ryzenSmuCommandResult == null || !ryzenSmuCommandResult.Success)
			{
				break;
			}
		}
		return list;
	}

	private BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 ResolveReasonModel4(IReadOnlyDictionary<AmdPboControl, int> map, VersionModel9 versionModel9, string text2, string text3, string text4)
	{
		BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel = new BoosterX.Modules.Common.Utils.Hardware.ReasonModel4();
		reasonModel.SetText(text2);
		reasonModel.SetTextString(text3);
		reasonModel.Reason = text4;
		reasonModel.Status = BlockedMode3.Blocked;
		reasonModel.SetNumber((map != null && map.TryGetValue(AmdPboControl.Ppt, out var value) && value >= 0) ? checked((uint)value) : 0u);
		reasonModel.SetUInt32(versionModel9?.UInt32);
		reasonModel.SetFlag(enabled: false);
		return reasonModel;
	}

	private static string FormatText(IReadOnlyDictionary<AmdPboControl, int> map)
	{
		if (map != null)
		{
			return string.Join(",", map.OrderBy((KeyValuePair<AmdPboControl, int> keyValuePair30) => keyValuePair30.Key).Select((KeyValuePair<AmdPboControl, int> keyValuePair31) => $"{keyValuePair31.Key}:{keyValuePair31.Value}"));
		}
		return "-";
	}

	private static string FormatTextReadOnlyDictionary(IReadOnlyDictionary<AmdPboControl, int> map, uint count)
	{
		uint count2;
		if (map != null)
		{
			return string.Join(",", map.OrderBy((KeyValuePair<AmdPboControl, int> keyValuePair32) => keyValuePair32.Key).Select((KeyValuePair<AmdPboControl, int> keyValuePair35) => (!BoosterX.Core.CpuNameModelHelper2.TryGetValue2(keyValuePair35.Key, keyValuePair35.Value, count, out count2)) ? $"{keyValuePair35.Key}:invalid" : $"{keyValuePair35.Key}:{count2}"));
		}
		return "-";
	}

	internal static string ComputeHash(IReadOnlyDictionary<AmdPboControl, int> map, uint count)
	{
		string s = $"boost_base={count};{FormatText(map)}";
		using SHA256 sHA = SHA256.Create();
		return string.Concat(sHA.ComputeHash(Encoding.UTF8.GetBytes(s)).Select((byte data33) => data33.ToString("x2")));
	}
}
