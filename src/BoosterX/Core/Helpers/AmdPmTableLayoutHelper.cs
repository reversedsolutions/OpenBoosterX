using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal static class AmdPmTableLayoutHelper
{
	internal static UnknownNoReliableReaderServiceManager ResolveUnknownNoReliableReaderServiceManager(VersionModel9 versionModel9, SingleManager5 singleManager5, SessionIdModel sessionIdModel)
	{
		UnknownNoReliableReaderServiceManager unknownNoReliableReaderServiceManager = new UnknownNoReliableReaderServiceManager();
		object obj;
		if (versionModel9 != null)
		{
			obj = versionModel9.BootIdentity;
			if (obj != null)
			{
				goto IL_0023;
			}
		}
		obj = sessionIdModel?.BootIdentity;
		goto IL_0023;
		IL_0111:
		Dictionary<string, int> dictionary;
		unknownNoReliableReaderServiceManager.SetReadOnlyDictionary((IReadOnlyDictionary<string, int>)dictionary);
		unknownNoReliableReaderServiceManager.SetDouble(singleManager5?.GetNullable8());
		return unknownNoReliableReaderServiceManager;
		IL_0023:
		unknownNoReliableReaderServiceManager.SetText((string)obj);
		unknownNoReliableReaderServiceManager.SetUnknownNoReliableReaderService(new BoosterX.Core.ArrayReadOnlyList<UnknownNoReliableReaderService>(new UnknownNoReliableReaderService[6]
		{
			ResolveUnknownNoReliableReaderService(AmdPboControl.Ppt, versionModel9, singleManager5?.GetNullable5(), FormatText(AmdPboControl.Ppt)),
			ResolveUnknownNoReliableReaderService(AmdPboControl.Tdc, versionModel9, singleManager5?.GetNullable6(), FormatText(AmdPboControl.Tdc)),
			ResolveUnknownNoReliableReaderService(AmdPboControl.Edc, versionModel9, singleManager5?.GetNullable7(), FormatText(AmdPboControl.Edc)),
			ResolveUnknownNoReliableReaderService(AmdPboControl.ThermalLimit, versionModel9, singleManager5?.GetNullable9(), "SensorPackageTemperature"),
			ResolveUnknownNoReliableReaderService(AmdPboControl.BoostOverride, versionModel9, null, "Unavailable"),
			ResolveUnknownNoReliableReaderService(AmdPboControl.Scalar, versionModel9, null, "Unavailable")
		}));
		if (sessionIdModel != null)
		{
			dictionary = sessionIdModel.AcceptedValues;
			if (dictionary != null)
			{
				goto IL_0111;
			}
		}
		dictionary = new Dictionary<string, int>();
		goto IL_0111;
	}

	internal static string FormatText(AmdPboControl amdPboControl)
	{
		return amdPboControl switch
		{
			AmdPboControl.Ppt => "PMTV00540104/PptObserved@0x0C", 
			AmdPboControl.Tdc => "PMTV00540104/TdcObserved@0x24", 
			AmdPboControl.Edc => "PMTV00540104/EdcObserved@0xF8", 
			_ => null, 
		};
	}

	private static UnknownNoReliableReaderService ResolveUnknownNoReliableReaderService(AmdPboControl amdPboControl, VersionModel9 versionModel9, float? amount2, string text3)
	{
		UnknownNoReliableReaderService unknownNoReliableReaderService = new UnknownNoReliableReaderService();
		unknownNoReliableReaderService.SetAmdPboControl(amdPboControl);
		unknownNoReliableReaderService.SetInt322((versionModel9 == null || !versionModel9.LastAcceptedValues.TryGetValue(amdPboControl, out var value)) ? null : new int?(value));
		unknownNoReliableReaderService.SetDouble(amount2);
		unknownNoReliableReaderService.SetText2(amount2.HasValue ? text3 : "Unavailable");
		return unknownNoReliableReaderService;
	}
}
