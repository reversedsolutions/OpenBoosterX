using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.Bios;

namespace BoosterX.Core;

internal sealed class AmdFirmwareSaveService
{
	private readonly IAmdFirmwareSave _amdFirmwareSave;

	private readonly SchemaVersionService _schemaVersionService;

	private readonly CoreController42 _coreController42;

	private readonly Func<string> _selector;

	private readonly AmdFirmwareSnapshotMissingService __value = new AmdFirmwareSnapshotMissingService();

	private readonly AmdFirmwareExportEmptyService __value2 = new AmdFirmwareExportEmptyService();

	internal AmdFirmwareSaveService(IAmdFirmwareSave amdFirmwareSave, SchemaVersionService schemaVersionService, CoreController42 coreController42 = null, Func<string> selector = null)
	{
		_amdFirmwareSave = amdFirmwareSave ?? AmdFirmwareRunnerNotAvailableService.GetInstance();
		_schemaVersionService = schemaVersionService ?? throw new ArgumentNullException("journal");
		_selector = selector;
		_coreController42 = coreController42 ?? CoreController42.GetInstance();
	}

	internal CoreController14 ResolveCoreController14(CoreController coreController)
	{
		return AmdFirmwareRunnerNotAvailableHelper.ResolveCoreController14(coreController);
	}

	internal StateModel13 ResolveStateModel13(ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, ScalarModel scalarModel)
	{
		return __value.ResolveStateModel13(scalarModel2, catalogIdModel, scalarModel, null);
	}

	internal async Task<AmdFirmwareSaveService2> ResolveAmdFirmwareSaveService2Async(StateModel13 stateModel13, StateModelManager stateModelManager, CancellationToken cancellationToken)
	{
		if (stateModel13 == null)
		{
			return AmdFirmwareSaveService2.Create("AmdFirmwarePlanMissing", null);
		}
		object obj;
		if (stateModel13.State != (State9)2 || stateModel13.GetReadOnlyList().Count != 0)
		{
			if (stateModel13.State == (State9)1 && stateModel13.GetReadOnlyList().Count != 0)
			{
				if (stateModelManager?.GetCatalogIdModel() == null)
				{
					return AmdFirmwareSaveService2.Create("AmdFirmwareMappingUnknown", stateModel13);
				}
				if (!stateModelManager.GetCatalogIdModel().IsSyntheticFixture)
				{
					CatalogIdModelManager catalogIdModelManager = stateModel13.GetCatalogIdModelManager();
					if (catalogIdModelManager == null || !catalogIdModelManager.Validate2() || stateModel13.GetCatalogIdModelManager().GetText3() != stateModelManager.GetCatalogIdModel().BuildText() || !stateModel13.GetCatalogIdModelManager().GetVendorModel().Matches(stateModelManager.GetVendorModel()) || !stateModel13.GetCatalogIdModelManager().GetToolNameModel().MatchesToolNameModel(stateModelManager.GetToolNameModel()) || !stateModel13.GetCatalogIdModelManager().CreateBoolean(stateModel13.GetReadOnlyList()))
					{
						CatalogIdModelManager catalogIdModelManager2 = stateModel13.GetCatalogIdModelManager();
						if (catalogIdModelManager2 != null)
						{
							obj = catalogIdModelManager2.GetText5();
							if (obj != null)
							{
								goto IL_01f8;
							}
						}
						obj = "AmdFirmwareMappingQualificationRequired";
						goto IL_01f8;
					}
				}
				CoreController coreController = new CoreController();
				coreController.SetCoreController42(_coreController42);
				coreController.SetFlag(_amdFirmwareSave.CanExecute());
				coreController.SetFlagBoolean(enabled: true);
				coreController.SetFlag2(enabled: true);
				coreController.SetFlag3(stateModelManager.GetToolNameModel()?.IntegrityVerified ?? false);
				ToolNameModel toolNameModel = stateModelManager.GetToolNameModel();
				coreController.SetFlag4(toolNameModel != null && toolNameModel.LicenseStatus == NotVerifiedMode.Verified);
				coreController.SetFlag5(!string.IsNullOrWhiteSpace(stateModelManager.GetText2()));
				coreController.SetFlag6(enabled: true);
				coreController.SetFlag7(stateModelManager.GetFlag());
				CoreController14 coreController2 = AmdFirmwareRunnerNotAvailableHelper.ResolveCoreController14(coreController);
				if (!coreController2.GetFlag3())
				{
					return AmdFirmwareSaveService2.Create(coreController2.GetText3(), stateModel13);
				}
				cancellationToken.ThrowIfCancellationRequested();
				if (!string.Equals(stateModelManager.GetCatalogIdModel().BuildText(), stateModel13.GetText3(), StringComparison.OrdinalIgnoreCase))
				{
					return AmdFirmwareSaveService2.Create("AmdFirmwareMappingDrift", stateModel13);
				}
				if (stateModel13.GetToolNameModel().Validate() && !stateModel13.GetToolNameModel().MatchesToolNameModel(stateModelManager.GetToolNameModel()))
				{
					return AmdFirmwareSaveService2.Create("AmdFirmwareToolIdentityDrift", stateModel13);
				}
				using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
				{
					using IDisposable disposable = GetDisposable();
					if (disposable == null)
					{
						return AmdFirmwareSaveService2.Create("AmdFirmwarePendingIntentReviewRequired", stateModel13);
					}
					AmdFirmwareSaveService2 amdFirmwareSaveService = ResolveAmdFirmwareSaveService2(stateModel13);
					if (amdFirmwareSaveService != null)
					{
						return amdFirmwareSaveService;
					}
					ReasonModel19 reasonModel;
					try
					{
						IAmdFirmwareSave amdFirmwareSave = _amdFirmwareSave;
						CoreController19 coreController3 = new CoreController19();
						coreController3.SetBoosterXOptionKind21((BoosterXOptionKind21)2);
						coreController3.SetCatalogIdModelManager(stateModel13.GetCatalogIdModelManager());
						coreController3.SetText(stateModelManager.GetText() ?? string.Empty);
						coreController3.SetTextString(stateModel13.GetSnapshot());
						reasonModel = await amdFirmwareSave.ResolveReasonModel19Async(coreController3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (OperationCanceledException)
					{
						throw;
					}
					catch (Exception ex2) when (((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is TimeoutException || ex2 is InvalidOperationException) ? 1 : 0) != 0)
					{
						return AmdFirmwareSaveService2.Create("AmdFirmwarePreCommitReadFailed", stateModel13);
					}
					if (!reasonModel.GetFlag())
					{
						return AmdFirmwareSaveService2.Create("AmdFirmwarePreCommitReadUnavailable", stateModel13);
					}
					if (!stateModelManager.GetCatalogIdModel().IsSyntheticFixture && string.IsNullOrWhiteSpace(reasonModel.GetText4()))
					{
						return AmdFirmwareSaveService2.Create("AmdFirmwareProviderIdentityUnknown", stateModel13);
					}
					if (!string.IsNullOrWhiteSpace(stateModel13.GetProvider()) && !string.IsNullOrWhiteSpace(reasonModel.GetText4()) && !string.Equals(stateModel13.GetProvider(), reasonModel.GetText4(), StringComparison.OrdinalIgnoreCase))
					{
						return AmdFirmwareSaveService2.Create("AmdFirmwareProviderIdentityDrift", stateModel13);
					}
					ReasonModel10 reasonModel2 = __value2.MatchPattern(reasonModel.GetText(), stateModelManager.GetCatalogIdModel(), reasonModel.GetVendorModel().Validate() ? reasonModel.GetVendorModel() : stateModelManager.GetVendorModel(), reasonModel.GetToolNameModel().Validate() ? reasonModel.GetToolNameModel() : stateModelManager.GetToolNameModel(), reasonModel.GetText4());
					if (!reasonModel2.GetFlag())
					{
						return AmdFirmwareSaveService2.Create(reasonModel2.Reason, stateModel13);
					}
					ScalarModel2 scalarModel = reasonModel2.GetScalarModel2();
					if (scalarModel.GetVendorModel().Validate() && stateModel13.GetVendorModel().Validate() && stateModel13.GetVendorModel().Matches(scalarModel.GetVendorModel()))
					{
						if (!scalarModel.GetToolNameModel().MatchesToolNameModel(stateModelManager.GetToolNameModel()))
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwareToolIdentityDrift", stateModel13);
						}
						if (!stateModelManager.GetCatalogIdModel().MatchesVendorModel(scalarModel.GetVendorModel(), scalarModel.GetToolNameModel(), scalarModel.GetProvider()) && (!(stateModel13.GetCatalogIdModelManager()?.Validate2() ?? false) || !stateModel13.GetCatalogIdModelManager().IsValidScalarModel2(scalarModel, stateModelManager.GetCatalogIdModel())))
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwareMappingIdentityMismatch", stateModel13);
						}
						if (!stateModelManager.GetCatalogIdModel().IsSyntheticFixture)
						{
							try
							{
								AmdFirmwareExportEmptyService.MatchPattern2(reasonModel.GetText(), stateModel13.GetReadOnlyList());
							}
							catch (InvalidOperationException)
							{
								return AmdFirmwareSaveService2.Create("AmdFirmwareFieldIdentityMismatch", stateModel13);
							}
						}
						if (!string.Equals(scalarModel.GetText3(), stateModel13.GetSnapshot(), StringComparison.OrdinalIgnoreCase))
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwareStaleSnapshot", stateModel13);
						}
						string text;
						try
						{
							text = ReadFile(reasonModel.GetText(), stateModelManager.GetText2());
						}
						catch (Exception ex4) when (((ex4 is IOException || ex4 is UnauthorizedAccessException || ex4 is ArgumentException || ex4 is NotSupportedException) ? 1 : 0) != 0)
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwareBackupFailed", stateModel13);
						}
						string text2 = StateModelHelper.BuildText(stateModel13);
						if (stateModelManager.GetFunc() != null && !stateModelManager.GetFunc()(stateModel13))
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwareExplicitActionRequired", stateModel13);
						}
						if (text2 != StateModelHelper.BuildText(stateModel13))
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwarePlanChangedDuringConsent", stateModel13);
						}
						if (stateModel13.GetCatalogIdModelManager() != null && !stateModel13.GetCatalogIdModelManager().IsValidScalarModel2(scalarModel, stateModelManager.GetCatalogIdModel()))
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwareMappingDrift", stateModel13);
						}
						SchemaVersionModel2 schemaVersionModel2 = new SchemaVersionModel2
						{
							IntentId = Guid.NewGuid().ToString("N"),
							PlanFingerprint = StateModelHelper.BuildText(stateModel13),
							SnapshotHash = stateModel13.GetSnapshot(),
							CatalogFingerprint = stateModel13.GetText3(),
							ProviderId = stateModel13.GetProvider(),
							Board = stateModel13.GetVendorModel(),
							Tool = (stateModelManager.GetToolNameModel() ?? ToolNameModel.GetInstance()),
							Patches = stateModel13.GetReadOnlyList(),
							BackupPath = text,
							BackupExportHash = CryptoHelper12.ComputeHash(reasonModel.GetText()),
							CreatedUtc = DateTime.UtcNow,
							State = IntentRecordedMode.IntentRecorded
						};
						try
						{
							_schemaVersionService.ApplySchemaVersionModel2(schemaVersionModel2);
						}
						catch (Exception ex5) when (((ex5 is IOException || ex5 is UnauthorizedAccessException) ? 1 : 0) != 0)
						{
							return AmdFirmwareSaveService2.Create("AmdFirmwareIntentWriteFailed", stateModel13);
						}
						bool flag = false;
						bool isEnabled = false;
						bool isEnabled3 = false;
						bool isEnabled2 = false;
						object state = new object();
						try
						{
							cancellationToken.ThrowIfCancellationRequested();
							_schemaVersionService.ApplySchemaVersionModel22(schemaVersionModel2, IntentRecordedMode.DispatchStarting, "AmdFirmwareDispatchStarting");
							flag = true;
							IAmdFirmwareSave amdFirmwareSave2 = _amdFirmwareSave;
							ActionManager actionManager = new ActionManager();
							actionManager.SetText(reasonModel.GetText2());
							actionManager.SetTextString(CryptoHelper12.ComputeHash(reasonModel.GetText()));
							actionManager.SetText2(stateModel13.GetSnapshot());
							actionManager.SetText3(stateModel13.GetText3());
							actionManager.SetText4(reasonModel.GetText4());
							actionManager.SetFieldModel(stateModel13.GetReadOnlyList());
							actionManager.SetText5(stateModelManager.GetText() ?? string.Empty);
							actionManager.SetCatalogIdModelManager(stateModel13.GetCatalogIdModelManager());
							actionManager.SetAction(delegate
							{
								lock (state)
								{
									isEnabled = true;
									if (!isEnabled2)
									{
										try
										{
											_schemaVersionService.ApplySchemaVersionModel22(schemaVersionModel2, IntentRecordedMode.ProcessStarted, "AmdFirmwareProcessStarted");
											return;
										}
										catch (Exception ex7) when (((ex7 is IOException || ex7 is UnauthorizedAccessException) ? 1 : 0) != 0)
										{
											isEnabled3 = true;
											AppLogger.WarnString("[AmdFirmwareSave] Process-start journal failed", ex7);
											return;
										}
									}
								}
							});
							SuccessModel2 successModel = await amdFirmwareSave2.ResolveSuccessModel2Async(actionManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
							lock (state)
							{
								isEnabled2 = true;
							}
							schemaVersionModel2.ProviderResult = successModel;
							if (successModel != null && successModel.ProcessStarted == false)
							{
								return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.NotAttempted, successModel.Reason, text, schemaVersionModel2.BackupExportHash);
							}
							if (successModel != null && successModel.ProcessCompleted)
							{
								_schemaVersionService.ApplySchemaVersionModel22(schemaVersionModel2, IntentRecordedMode.ProcessCompleted, "AmdFirmwareProcessCompleted");
							}
							if (successModel != null && !successModel.TimedOut && !successModel.Cancelled && successModel.ProcessCompleted)
							{
								if (isEnabled3)
								{
									return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.CommitUncertain, "AmdFirmwareJournalUnavailable", text, schemaVersionModel2.BackupExportHash);
								}
								_schemaVersionService.ApplySchemaVersionModel22(schemaVersionModel2, IntentRecordedMode.VerificationStarted, "AmdFirmwareVerificationStarted");
								return await ResolveAmdFirmwareSaveService2AsyncStateModel13(stateModel13, schemaVersionModel2, stateModelManager, text, successModel.Success ? cancellationToken : CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
							}
							return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.CommitUncertain, string.IsNullOrWhiteSpace(successModel?.Reason) ? "AmdFirmwareUncertainPersistentState" : successModel.Reason, text, schemaVersionModel2.BackupExportHash);
						}
						catch (Exception ex6)
						{
							lock (state)
							{
								isEnabled2 = true;
							}
							SchemaVersionModel2 schemaVersionModel3 = schemaVersionModel2;
							if (schemaVersionModel3.ProviderResult == null)
							{
								schemaVersionModel3.ProviderResult = new SuccessModel2
								{
									ProcessStarted = (isEnabled ? new bool?(true) : (flag ? null : new bool?(false))),
									ProviderId = stateModel13.GetProvider(),
									Reason = ex6.GetType().Name,
									TimedOut = (ex6 is TimeoutException),
									Cancelled = (ex6 is OperationCanceledException)
								};
							}
							return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, (!flag) ? BlockedMode.NotAttempted : BlockedMode.CommitUncertain, flag ? "AmdFirmwareUncertainPersistentState" : "AmdFirmwareCancelledBeforeDispatch", text, schemaVersionModel2.BackupExportHash);
						}
					}
					return AmdFirmwareSaveService2.Create("AmdFirmwareBiosIdentityDrift", stateModel13);
				}
			}
			return AmdFirmwareSaveService2.Create(stateModel13.GetText() ?? "AmdFirmwarePlanNotReady", stateModel13);
		}
		using (await AmdOperationHelper.RunSynchronizedAsync(cancellationToken).ConfigureAwait(continueOnCapturedContext: false))
		{
			using IDisposable disposable3 = GetDisposable();
			if (disposable3 == null)
			{
				return AmdFirmwareSaveService2.Create("AmdFirmwarePendingIntentReviewRequired", stateModel13);
			}
			AmdFirmwareSaveService2 amdFirmwareSaveService2 = ResolveAmdFirmwareSaveService2(stateModel13);
			if (amdFirmwareSaveService2 == null)
			{
				amdFirmwareSaveService2 = new AmdFirmwareSaveService2();
				amdFirmwareSaveService2.SetBlockedMode(BlockedMode.NoChanges);
				amdFirmwareSaveService2.SetText("Admission");
				amdFirmwareSaveService2.Reason = "AmdFirmwareNoChanges";
			}
			return amdFirmwareSaveService2;
		}
		IL_01f8:
		return AmdFirmwareSaveService2.Create((string)obj, stateModel13);
	}

	private AmdFirmwareSaveService2 ResolveAmdFirmwareSaveService2(StateModel13 stateModel13)
	{
		try
		{
			string text = _selector?.Invoke();
			if (text != null)
			{
				return AmdFirmwareSaveService2.Create(text, stateModel13);
			}
			return _schemaVersionService.Validate() ? AmdFirmwareSaveService2.Create("AmdFirmwarePendingIntentReviewRequired", stateModel13) : null;
		}
		catch (Exception ex) when (((ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return AmdFirmwareSaveService2.Create("AmdFirmwareJournalUnreadable", stateModel13);
		}
	}

	private IDisposable GetDisposable()
	{
		try
		{
			return _schemaVersionService.EnsureDirectory();
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return null;
		}
	}

	private async Task<AmdFirmwareSaveService2> ResolveAmdFirmwareSaveService2AsyncStateModel13(StateModel13 stateModel13, SchemaVersionModel2 schemaVersionModel2, StateModelManager stateModelManager, string text3, CancellationToken cancellationToken)
	{
		ReasonModel19 reasonModel;
		try
		{
			IAmdFirmwareSave amdFirmwareSave = _amdFirmwareSave;
			CoreController19 coreController = new CoreController19();
			coreController.SetBoosterXOptionKind21((BoosterXOptionKind21)3);
			coreController.SetCatalogIdModelManager(stateModel13.GetCatalogIdModelManager());
			coreController.SetText(stateModelManager.GetText() ?? string.Empty);
			coreController.SetTextString(stateModel13.GetSnapshot());
			reasonModel = await amdFirmwareSave.ResolveReasonModel19Async(coreController, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex) when (((ex is TimeoutException || ex is IOException || ex is OperationCanceledException) ? 1 : 0) != 0)
		{
			return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.NotVerified, "AmdFirmwareVerificationReadbackUnavailable", text3, schemaVersionModel2.BackupExportHash);
		}
		if (!reasonModel.GetFlag())
		{
			return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.NotVerified, "AmdFirmwareVerificationReadbackUnavailable", text3, schemaVersionModel2.BackupExportHash);
		}
		ReasonModel10 reasonModel2 = __value2.MatchPattern(reasonModel.GetText(), stateModelManager.GetCatalogIdModel(), reasonModel.GetVendorModel().Validate() ? reasonModel.GetVendorModel() : stateModelManager.GetVendorModel(), reasonModel.GetToolNameModel().Validate() ? reasonModel.GetToolNameModel() : stateModelManager.GetToolNameModel(), reasonModel.GetText4());
		if (!reasonModel2.GetFlag())
		{
			return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.NotVerified, reasonModel2.Reason, text3, schemaVersionModel2.BackupExportHash);
		}
		if (reasonModel2.GetScalarModel2().GetVendorModel().Matches(stateModel13.GetVendorModel()) && reasonModel2.GetScalarModel2().GetToolNameModel().MatchesToolNameModel(stateModel13.GetToolNameModel()) && (string.IsNullOrWhiteSpace(stateModel13.GetProvider()) || string.Equals(reasonModel2.GetScalarModel2().GetProvider(), stateModel13.GetProvider(), StringComparison.OrdinalIgnoreCase)))
		{
			List<string> list = ResolveString(stateModel13.GetReadOnlyList(), reasonModel2.GetScalarModel2());
			if (list.Count > 0)
			{
				AmdFirmwareSaveService2 amdFirmwareSaveService = ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.NotVerified, "AmdFirmwareVerificationDiffMismatch", text3, schemaVersionModel2.BackupExportHash);
				AmdFirmwareSaveService2 amdFirmwareSaveService2 = new AmdFirmwareSaveService2();
				amdFirmwareSaveService2.SetBlockedMode(amdFirmwareSaveService.GetBlockedMode());
				amdFirmwareSaveService2.SetText(amdFirmwareSaveService.GetText());
				amdFirmwareSaveService2.SetSuccessModel2(schemaVersionModel2.ProviderResult);
				amdFirmwareSaveService2.Reason = amdFirmwareSaveService.Reason;
				amdFirmwareSaveService2.SetIntentRecordedMode(amdFirmwareSaveService.GetNullable());
				amdFirmwareSaveService2.SetFlag(amdFirmwareSaveService.GetFlag());
				amdFirmwareSaveService2.SetFlagBoolean(amdFirmwareSaveService.GetFlag2());
				amdFirmwareSaveService2.SetTextString(text3);
				amdFirmwareSaveService2.SetText2(schemaVersionModel2.BackupExportHash);
				amdFirmwareSaveService2.SetFieldModel(stateModel13.GetReadOnlyList());
				amdFirmwareSaveService2.SetFieldModel2(Array.Empty<FieldModel>());
				amdFirmwareSaveService2.SetString(list);
				amdFirmwareSaveService2.SetText3(reasonModel2.GetScalarModel2().GetText3());
				return amdFirmwareSaveService2;
			}
			AmdFirmwareSaveService amdFirmwareSaveService3 = this;
			SuccessModel2 providerResult = schemaVersionModel2.ProviderResult;
			int blockedMode = ((providerResult != null && !providerResult.Success) ? 3 : 5);
			SuccessModel2 providerResult2 = schemaVersionModel2.ProviderResult;
			AmdFirmwareSaveService2 amdFirmwareSaveService4 = amdFirmwareSaveService3.ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, (BlockedMode)blockedMode, (providerResult2 != null && !providerResult2.Success) ? "AmdFirmwareProviderFailedButFieldsMatched" : "AmdFirmwareVerificationPerFieldDiffMatched", text3, schemaVersionModel2.BackupExportHash);
			AmdFirmwareSaveService2 amdFirmwareSaveService5 = new AmdFirmwareSaveService2();
			amdFirmwareSaveService5.SetBlockedMode(amdFirmwareSaveService4.GetBlockedMode());
			amdFirmwareSaveService5.SetText(amdFirmwareSaveService4.GetText());
			amdFirmwareSaveService5.SetSuccessModel2(schemaVersionModel2.ProviderResult);
			amdFirmwareSaveService5.Reason = amdFirmwareSaveService4.Reason;
			amdFirmwareSaveService5.SetIntentRecordedMode(amdFirmwareSaveService4.GetNullable());
			amdFirmwareSaveService5.SetFlag(amdFirmwareSaveService4.GetFlag());
			amdFirmwareSaveService5.SetFlagBoolean(amdFirmwareSaveService4.GetFlag2());
			amdFirmwareSaveService5.SetTextString(text3);
			amdFirmwareSaveService5.SetText2(schemaVersionModel2.BackupExportHash);
			amdFirmwareSaveService5.SetFieldModel(stateModel13.GetReadOnlyList());
			amdFirmwareSaveService5.SetFieldModel2(stateModel13.GetReadOnlyList());
			amdFirmwareSaveService5.SetString(Array.Empty<string>());
			amdFirmwareSaveService5.SetText3(reasonModel2.GetScalarModel2().GetText3());
			return amdFirmwareSaveService5;
		}
		return ResolveAmdFirmwareSaveService2StateModel13(stateModel13, schemaVersionModel2, BlockedMode.CommitUncertain, "AmdFirmwareReadbackIdentityDrift", text3, schemaVersionModel2.BackupExportHash);
	}

	private AmdFirmwareSaveService2 ResolveAmdFirmwareSaveService2StateModel13(StateModel13 stateModel13, SchemaVersionModel2 schemaVersionModel2, BlockedMode blockedMode, string text3, string text4, string text5)
	{
		IntentRecordedMode intentRecordedMode = blockedMode switch
		{
			BlockedMode.NotAttempted => IntentRecordedMode.IntentRecorded, 
			BlockedMode.CommitUncertain => IntentRecordedMode.CommitUncertain, 
			BlockedMode.Verified => IntentRecordedMode.Verified, 
			_ => IntentRecordedMode.NotVerified, 
		};
		bool flag = false;
		try
		{
			_schemaVersionService.ApplySchemaVersionModel22(schemaVersionModel2, intentRecordedMode, text3);
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			flag = true;
		}
		if (flag && blockedMode == BlockedMode.Verified)
		{
			blockedMode = BlockedMode.VerifiedButRecoveryStateUncertain;
			text3 = "AmdFirmwarePendingIntentReviewRequired";
		}
		object[] obj = new object[7]
		{
			schemaVersionModel2.State,
			blockedMode,
			text3,
			schemaVersionModel2.ProviderResult?.ExitCode,
			null,
			null,
			null
		};
		SuccessModel2 providerResult = schemaVersionModel2.ProviderResult;
		object obj2;
		if (providerResult != null)
		{
			bool? processStarted = providerResult.ProcessStarted;
			if (processStarted.HasValue)
			{
				obj2 = processStarted.GetValueOrDefault().ToString();
				if (obj2 != null)
				{
					goto IL_010b;
				}
			}
		}
		obj2 = "unknown";
		goto IL_010b;
		IL_010b:
		obj[4] = obj2;
		obj[5] = intentRecordedMode;
		obj[6] = (flag ? "failed-pending" : schemaVersionModel2.State.ToString());
		AppLogger.Info(string.Format("[AmdFirmwareSave] phase={0}; result={1}; reason={2}; exit_code={3}; dispatched={4}; verification={5}; journal={6}", obj));
		AmdFirmwareSaveService2 amdFirmwareSaveService = new AmdFirmwareSaveService2();
		amdFirmwareSaveService.SetBlockedMode(blockedMode);
		amdFirmwareSaveService.SetText(schemaVersionModel2.State.ToString());
		amdFirmwareSaveService.SetSuccessModel2(schemaVersionModel2.ProviderResult);
		amdFirmwareSaveService.Reason = text3;
		amdFirmwareSaveService.SetIntentRecordedMode(schemaVersionModel2.State);
		amdFirmwareSaveService.SetFlag(flag);
		amdFirmwareSaveService.SetFlagBoolean(flag || intentRecordedMode != IntentRecordedMode.Verified);
		amdFirmwareSaveService.SetTextString(text4);
		amdFirmwareSaveService.SetText2(text5);
		amdFirmwareSaveService.SetFieldModel(stateModel13.GetReadOnlyList());
		return amdFirmwareSaveService;
	}

	private static string ReadFile(string value, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			throw new InvalidOperationException("A firmware backup directory is required.");
		}
		string fullPath = Path.GetFullPath(text);
		Directory.CreateDirectory(fullPath);
		string path = $"firmware-backup-{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Guid.NewGuid():N}.txt";
		string text2 = Path.Combine(fullPath, path);
		string text3 = text2 + ".tmp";
		string text4 = value ?? string.Empty;
		string b = CryptoHelper12.ComputeHash(text4);
		bool flag = false;
		bool flag2 = false;
		try
		{
			byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(text4);
			FileStream fileStream = new FileStream(text3, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
			try
			{
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			if (!string.Equals(CryptoHelper12.ComputeHash(File.ReadAllText(text3, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))), b, StringComparison.OrdinalIgnoreCase))
			{
				throw new IOException("Firmware backup hash verification failed before publish.");
			}
			File.SetAttributes(text3, File.GetAttributes(text3) | FileAttributes.ReadOnly);
			File.Move(text3, text2);
			flag = true;
			if ((File.GetAttributes(text2) & FileAttributes.ReadOnly) == 0)
			{
				throw new IOException("Firmware backup could not be made immutable.");
			}
			if (!string.Equals(CryptoHelper12.ComputeHash(File.ReadAllText(text2, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))), b, StringComparison.OrdinalIgnoreCase))
			{
				throw new IOException("Firmware backup hash verification failed after publish.");
			}
			flag2 = true;
			return text2;
		}
		finally
		{
			if (File.Exists(text3))
			{
				try
				{
					File.SetAttributes(text3, FileAttributes.Normal);
					File.Delete(text3);
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
			if (flag && !flag2 && File.Exists(text2))
			{
				try
				{
					File.SetAttributes(text2, FileAttributes.Normal);
					File.Delete(text2);
				}
				catch (IOException)
				{
				}
				catch (UnauthorizedAccessException)
				{
				}
			}
		}
	}

	internal static List<string> ResolveString(IReadOnlyList<FieldModel> items, ScalarModel2 scalarModel2)
	{
		List<string> list = new List<string>();
		foreach (FieldModel item in items)
		{
			switch (item.Field)
			{
			case PboModeMode.CoPerCoreSign:
			case PboModeMode.CoPerCoreMagnitude:
			{
				if (!((item.Field == PboModeMode.CoPerCoreSign) ? scalarModel2.GetReadOnlyDictionary() : scalarModel2.GetReadOnlyDictionary2()).TryGetValue(item.CoreKey, out var value) || !IsValidFieldModel2(item, value))
				{
					list.Add(item.Field.ToString() + ":" + item.CoreKey);
				}
				continue;
			}
			case PboModeMode.CoPerCoreMargin:
			{
				if (!scalarModel2.GetReadOnlyDictionary3().TryGetValue(item.CoreKey, out var value2) || !IsValidFieldModel(item, value2))
				{
					list.Add("CoPerCoreMargin:" + item.CoreKey);
				}
				continue;
			}
			case PboModeMode.CoAllCoreMargin:
				if (!IsValidFieldModel(item, scalarModel2.GetStateModel11()))
				{
					list.Add("CoAllCoreMargin");
				}
				continue;
			}
			GuidModel3 guidModel = scalarModel2.ResolveGuidModel3(item.Field);
			if (!IsValidFieldModel2(item, guidModel))
			{
				list.Add(item.Field.ToString());
			}
		}
		return list;
	}

	private static bool IsValidFieldModel(FieldModel fieldModel, StateModel11 stateModel11)
	{
		if (stateModel11 != null && stateModel11.GetNullable().HasValue && fieldModel.NewSignedMargin.HasValue)
		{
			return stateModel11.GetNullable().Value == fieldModel.NewSignedMargin.Value;
		}
		return false;
	}

	private static bool IsValidFieldModel2(FieldModel fieldModel, GuidModel3 guidModel3)
	{
		return AmdFirmwareCoModeRequiredHelper.Matches(fieldModel, guidModel3);
	}
}
