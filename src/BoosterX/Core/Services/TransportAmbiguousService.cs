using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class TransportAmbiguousService
{
	private Guid _guid;

	private bool _flag;

	private IReadOnlyList<KeyModel> _items = Array.Empty<KeyModel>();

	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public IReadOnlyList<KeyModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetKeyModel(IReadOnlyList<KeyModel> items)
	{
		_items = items;
	}

	internal bool Validate()
	{
		return false;
	}

	internal bool CreateBoolean()
	{
		return GetReadOnlyList().Any((KeyModel keyModel5) => keyModel5.GetKeyKind() != (KeyKind)0);
	}

	internal bool CreateBoolean2()
	{
		return GetReadOnlyList().Any((KeyModel keyModel6) => keyModel6.GetKeyKind() == (KeyKind)1);
	}

	internal bool Validate2()
	{
		if (GetReadOnlyList().Count > 0)
		{
			return GetReadOnlyList().All(delegate(KeyModel keyModel7)
			{
				KeyKind keyKind = keyModel7.GetKeyKind();
				return (keyKind == (KeyKind)3 || keyKind == (KeyKind)5) ? true : false;
			});
		}
		return false;
	}

	internal bool Validate3()
	{
		if (GetReadOnlyList().Count > 0)
		{
			return GetReadOnlyList().All((KeyModel keyModel8) => keyModel8.GetKeyKind() == (KeyKind)5);
		}
		return false;
	}

	internal TransportAmbiguousService ResolveTransportAmbiguousService(Func<KeyModel, bool> selector)
	{
		if (selector == null)
		{
			return this;
		}
		TransportAmbiguousService transportAmbiguousService = new TransportAmbiguousService();
		transportAmbiguousService.SetGuid(GetGuid());
		transportAmbiguousService.SetFlag(GetFlag());
		transportAmbiguousService.SetKeyModel(GetReadOnlyList().Select(delegate(KeyModel keyModel2)
		{
			if (keyModel2.GetKeyKind() == (KeyKind)3)
			{
				KeyModel keyModel3 = new KeyModel();
				keyModel3.Key = keyModel2.Key;
				keyModel3.SetAmdPboControl(keyModel2.GetNullable());
				keyModel3.SetInt32(keyModel2.GetNullable2());
				keyModel3.SetKeyKind(selector(keyModel2) ? ((KeyKind)5) : ((KeyKind)4));
				keyModel3.Detail = keyModel2.Detail;
				return keyModel3;
			}
			return keyModel2;
		}).ToArray());
		return transportAmbiguousService;
	}

	internal static TransportAmbiguousService Create(BoosterX.Modules.Common.Utils.Hardware.ReasonModel4 reasonModel4)
	{
		if (reasonModel4 == null)
		{
			return new TransportAmbiguousService();
		}
		TransportAmbiguousService transportAmbiguousService = new TransportAmbiguousService();
		transportAmbiguousService.SetFlag(reasonModel4.GetFlag());
		transportAmbiguousService.SetKeyModel((reasonModel4.GetReadOnlyList() ?? Array.Empty<BoosterX.Modules.Common.Utils.Hardware.StatusModel2>()).Select(delegate(BoosterX.Modules.Common.Utils.Hardware.StatusModel2 statusModel29)
		{
			KeyModel keyModel = new KeyModel();
			keyModel.Key = statusModel29.GetAmdPboControl().ToString();
			keyModel.SetAmdPboControl(statusModel29.GetAmdPboControl());
			keyModel.SetInt32(statusModel29.GetNumber());
			keyModel.SetKeyKind(ResolveKeyKind(statusModel29.Status));
			keyModel.Detail = statusModel29.Status.ToString();
			return keyModel;
		}).ToArray());
		return transportAmbiguousService;
	}

	internal static TransportAmbiguousService CreateGuidManager(GuidManager guidManager)
	{
		if (guidManager == null)
		{
			return new TransportAmbiguousService();
		}
		TransportAmbiguousService transportAmbiguousService = new TransportAmbiguousService();
		transportAmbiguousService.SetGuid(guidManager.GetGuid());
		transportAmbiguousService.SetFlag(guidManager.GetFlag());
		transportAmbiguousService.SetKeyModel((guidManager.GetReadOnlyList() ?? Array.Empty<StatusModel2>()).Select(delegate(StatusModel2 statusModel210)
		{
			KeyModel keyModel = new KeyModel();
			keyModel.Key = FormatText(statusModel210.GetControlModel());
			keyModel.SetInt32(statusModel210.GetControlModel()?.Margin);
			keyModel.SetKeyKind(ResolveKeyKindBlockedMode(statusModel210.Status));
			keyModel.Detail = statusModel210.GetText();
			return keyModel;
		}).ToArray());
		return transportAmbiguousService;
	}

	internal static KeyKind ResolveKeyKind(BlockedMode3 blockedMode3)
	{
		return blockedMode3 switch
		{
			BlockedMode3.Applied => (KeyKind)3, 
			BlockedMode3.CommandRejected => (KeyKind)2, 
			BlockedMode3.TransportAmbiguous => (KeyKind)1, 
			_ => (KeyKind)0, 
		};
	}

	internal static KeyKind ResolveKeyKindBlockedMode(BoosterX.UI.BlockedMode blockedMode)
	{
		return blockedMode switch
		{
			BoosterX.UI.BlockedMode.Failed => (KeyKind)1, 
			BoosterX.UI.BlockedMode.Accepted => (KeyKind)3, 
			_ => (KeyKind)0, 
		};
	}

	internal static bool IsValidVersionModel9(VersionModel9 versionModel9)
	{
		if (versionModel9 == null)
		{
			return false;
		}
		Dictionary<AmdPboControl, int> pendingValues = versionModel9.PendingValues;
		if (pendingValues != null && pendingValues.Count > 0)
		{
			return true;
		}
		if (versionModel9.ResumeRequired)
		{
			return true;
		}
		switch (versionModel9.LastResult)
		{
		default:
			return false;
		case "Pending":
		case "TransportAmbiguous":
		case "PartiallyApplied":
			return true;
		}
	}

	internal static ReasonKind3 ResolveReasonKind3(VersionModel9 versionModel9, SessionIdModel sessionIdModel)
	{
		bool num = IsValidVersionModel9(versionModel9) || (sessionIdModel?.PendingTransactionId.HasValue ?? false);
		int num2 = (versionModel9?.LastAcceptedValues?.Count).GetValueOrDefault() + (sessionIdModel?.AcceptedValues?.Count).GetValueOrDefault();
		if (num)
		{
			if (num2 <= 0)
			{
				return (ReasonKind3)0;
			}
			return (ReasonKind3)1;
		}
		if (versionModel9 == null)
		{
			if (num2 <= 0)
			{
				return (ReasonKind3)0;
			}
			return (ReasonKind3)1;
		}
		Dictionary<AmdPboControl, int> lastAttemptedValues = versionModel9.LastAttemptedValues;
		if (lastAttemptedValues != null && lastAttemptedValues.Count > 0)
		{
			if (num2 == 0)
			{
				return (ReasonKind3)0;
			}
			if (!versionModel9.LastAttemptedValues.All((KeyValuePair<AmdPboControl, int> keyValuePair12) => versionModel9.LastAcceptedValues.TryGetValue(keyValuePair12.Key, out var value) && value == keyValuePair12.Value))
			{
				return (ReasonKind3)1;
			}
			return (ReasonKind3)2;
		}
		if (num2 <= 0)
		{
			return (ReasonKind3)0;
		}
		return (ReasonKind3)2;
	}

	private static string FormatText(ControlModel controlModel)
	{
		if (controlModel != null && controlModel.Control == (MarginKind)0)
		{
			return "all";
		}
		return $"{controlModel?.CcdIndex}:{controlModel?.CoreWithinCcd}";
	}
}
