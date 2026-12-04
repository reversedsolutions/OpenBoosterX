using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal static class FirmwareIntentServiceHelper
{
	internal static CoreController36 ResolveCoreController36(string value, FirmwareIntentService firmwareIntentService)
	{
		if (firmwareIntentService == null)
		{
			firmwareIntentService = FirmwareIntentService.Create();
		}
		List<string> list = new List<string>();
		AddEntry(firmwareIntentService.GetMarkerService(), value, list);
		AddEntryRuntimeSessionService(firmwareIntentService.GetRuntimeSessionService(), value, list);
		AddEntryCoRuntimeSessionService(firmwareIntentService.GetCoRuntimeSessionService(), list);
		AddEntrySessionService(firmwareIntentService.GetSessionService(), list);
		AddEntryActiveSessionService(firmwareIntentService.GetActiveSessionService(), list);
		try
		{
			if (firmwareIntentService.GetMarker()?.GetVersionModel12() != null || firmwareIntentService.GetMarker2()?.GetVersionModel12() != null)
			{
				goto IL_008a;
			}
			SchemaVersionService schemaVersionService = firmwareIntentService.GetSchemaVersionService();
			if (schemaVersionService != null && schemaVersionService.Validate())
			{
				goto IL_008a;
			}
			goto end_IL_004e;
			IL_008a:
			list.Add("AmdPboProductStartupQualificationPendingReview");
			end_IL_004e:;
		}
		catch (Exception)
		{
			list.Add("AmdPboProductStartupJournalUnreadable");
		}
		if (list.Count != 0)
		{
			CoreController36 coreController = new CoreController36();
			coreController.SetString(list);
			return coreController;
		}
		return CoreController36.GetInstance();
	}

	private static void AddEntry(MarkerService markerService, string text, List<string> items)
	{
		try
		{
			VersionModel2 versionModel = markerService.GetVersionModel2();
			if (versionModel != null)
			{
				bool flag = string.Equals(versionModel.BootIdentity ?? versionModel.BootId, text, StringComparison.Ordinal);
				if (versionModel.CommandAttempted && versionModel.RebootRequired)
				{
					items.Add(flag ? "AmdPboProductStartupQualificationInterrupted" : "AmdPboProductStartupRebootRequired");
				}
				else if (versionModel.CommandAttempted)
				{
					items.Add("AmdPboProductStartupQualificationUnreviewed");
				}
				else
				{
					items.Add("AmdPboProductStartupQualificationPendingReview");
				}
			}
		}
		catch (Exception)
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
		}
	}

	private static void AddEntryRuntimeSessionService(RuntimeSessionService runtimeSessionService, string text, List<string> items)
	{
		BoosterX.Core.ReasonModel6<VersionModel9> reasonModel;
		try
		{
			reasonModel = runtimeSessionService.ReadFile();
		}
		catch (Exception)
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
			return;
		}
		if (!reasonModel.Validate())
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
			return;
		}
		VersionModel9 value4 = reasonModel.Value;
		if (value4 == null)
		{
			return;
		}
		if (value4.PendingValues != null && value4.LastControlResults != null)
		{
			Dictionary<AmdPboControl, int> pendingValues = value4.PendingValues;
			if ((pendingValues != null && pendingValues.Count > 0) || string.Equals(value4.LastResult, "Pending", StringComparison.Ordinal))
			{
				items.Add("AmdPboProductStartupRuntimePending");
			}
			else if (value4.ResumeRequired)
			{
				items.Add("AmdPboProductStartupRuntimeResumeRequired");
			}
			else if (value4.LastControlResults.Values.Any((string value3) => string.Equals(value3, "TransportAmbiguous", StringComparison.Ordinal) || string.Equals(value3, "NotAttempted", StringComparison.Ordinal)))
			{
				items.Add("AmdPboProductStartupRuntimeUncertain");
			}
			else if (!string.IsNullOrWhiteSpace(text) && !string.Equals(value4.BootIdentity, text, StringComparison.Ordinal))
			{
				items.Add("AmdPboProductStartupRuntimeJournalStale");
			}
		}
		else
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
		}
	}

	private static void AddEntryCoRuntimeSessionService(CoRuntimeSessionService coRuntimeSessionService, List<string> items)
	{
		BoosterX.Core.ReasonModel6<SessionIdModel> reasonModel;
		try
		{
			reasonModel = coRuntimeSessionService.ReadFile();
		}
		catch (Exception)
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
			return;
		}
		if (!reasonModel.Validate())
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
			return;
		}
		SessionIdModel value = reasonModel.Value;
		if (value == null || !value.Active)
		{
			SessionIdModel value2 = reasonModel.Value;
			if (value2 == null || !value2.PendingTransactionId.HasValue)
			{
				SessionIdModel value3 = reasonModel.Value;
				if (value3 == null || !value3.RebootRequired)
				{
					return;
				}
			}
		}
		items.Add("AmdPboProductStartupCurveOptimizerPending");
	}

	private static void AddEntrySessionService(SessionService sessionService, List<string> items)
	{
		try
		{
			VerifiedComputationFailuModel verifiedComputationFailuModel = sessionService.GetVerifiedComputationFailuModel();
			if (verifiedComputationFailuModel != null)
			{
				int num;
				if (verifiedComputationFailuModel.SessionId != Guid.Empty)
				{
					Guid sessionId = verifiedComputationFailuModel.SessionId;
					Guid? value = AmdOperationHelper._asyncLocal.Value;
					num = ((sessionId == value) ? 1 : 0);
				}
				else
				{
					num = 0;
				}
				bool flag = (byte)num != 0;
				if (num == 0 && verifiedComputationFailuModel.Active)
				{
					items.Add("AmdPboProductStartupAutoCoActive");
				}
				else if (!flag && AmdAutoCoHelper.IsValidVerifiedComputationFailuModel(verifiedComputationFailuModel))
				{
					items.Add("AmdPboProductStartupAutoCoResumeRequired");
				}
			}
		}
		catch (Exception)
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
		}
	}

	private static void AddEntryActiveSessionService(ActiveSessionService activeSessionService, List<string> items)
	{
		try
		{
			if (activeSessionService.GetVersionModel8() != null)
			{
				items.Add("AmdPboProductStartupStabilitySessionUnreviewed");
			}
		}
		catch (Exception)
		{
			items.Add("AmdPboProductStartupJournalUnreadable");
		}
	}
}
