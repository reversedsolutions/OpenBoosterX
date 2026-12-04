using System;

namespace BoosterX.Core;

public static class UriHelper3
{
	public static Uri ResolveUri(StoreXWARNKind storeXWARNKind, string text, StoreXWARNOption storeXWARNOption, USModeManager uSModeManager)
	{
		return storeXWARNOption switch
		{
			(StoreXWARNOption)0 => new Uri($"{UriHelper2.ResolveUri(storeXWARNKind)}{text}?{uSModeManager.GetText3()}"), 
			(StoreXWARNOption)1 => new Uri($"{UriHelper2.ResolveUri(storeXWARNKind)}lookup?alternateId=XboxTitleID&Value={text}&{uSModeManager.GetText3()}&fieldsTemplate=Details"), 
			(StoreXWARNOption)2 => new Uri($"{UriHelper2.ResolveUri(storeXWARNKind)}lookup?alternateId=PackageFamilyName&Value={text}&{uSModeManager.GetText3()}&fieldsTemplate=Details"), 
			(StoreXWARNOption)3 => new Uri($"{UriHelper2.ResolveUri(storeXWARNKind)}lookup?alternateId=CONTENTID&Value={text}&{uSModeManager.GetText3()}&fieldsTemplate=Details"), 
			(StoreXWARNOption)4 => new Uri($"{UriHelper2.ResolveUri(storeXWARNKind)}lookup?alternateId=LegacyWindowsPhoneProductID&Value={text}&{uSModeManager.GetText3()}&fieldsTemplate=Details"), 
			(StoreXWARNOption)5 => new Uri($"{UriHelper2.ResolveUri(storeXWARNKind)}lookup?alternateId=LegacyWindowsStoreProductID&Value={text}&{uSModeManager.GetText3()}&fieldsTemplate=Details"), 
			(StoreXWARNOption)6 => new Uri($"{UriHelper2.ResolveUri(storeXWARNKind)}lookup?alternateId=LegacyXboxProductID&Value={text}&{uSModeManager.GetText3()}&fieldsTemplate=Details"), 
			_ => throw new Exception("CreateAlternateDCatUri: Unknown IdentifierType was passed, an update is likely required, please report this issue."), 
		};
	}

	public static Uri ResolveUriStoreXWARNKind(StoreXWARNKind storeXWARNKind, DesktopMode desktopMode, USModeManager uSModeManager, string text3)
	{
		return new Uri($"{UriHelper2.ResolveUriStoreXWARNKind(storeXWARNKind)}{text3}&productFamilyNames=apps,games&market={uSModeManager.GetUSMode()}&languages={uSModeManager.GetivMode()}&platformDependencyName={UriHelper2.FormatText(desktopMode)}");
	}

	public static Uri ResolveUriUSModeManager(USModeManager uSModeManager, string text)
	{
		string text2 = uSModeManager.GetText2() + "-" + uSModeManager.GetText();
		string text3 = Uri.EscapeDataString(text ?? string.Empty);
		return new Uri($"{CoreUtility19.Uri19}?hl={text2}&gl={uSModeManager.GetText()}&mediaType=all&age=all&price=all&category=all&subscription=all&cursor=&query={text3}");
	}
}
