using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.StoreX;

public static class StoreXHelper
{
	public static string FormatText(this StoreXOption storeXOption, string text)
	{
		string text2 = "[StoreX]";
		string text3 = ((text != null) ? (" productId=" + text) : string.Empty);
		return storeXOption switch
		{
			(StoreXOption)0 => text2 + " Search started" + text3, 
			(StoreXOption)1 => text2 + " Search query sent" + text3, 
			(StoreXOption)2 => text2 + " Search results received" + text3, 
			(StoreXOption)3 => text2 + " Package info requested" + text3, 
			(StoreXOption)4 => text2 + " Package info received" + text3, 
			(StoreXOption)5 => text2 + " Packages received" + text3, 
			(StoreXOption)6 => text2 + " Packages filtered" + text3, 
			(StoreXOption)7 => text2 + " Download started" + text3, 
			(StoreXOption)8 => text2 + " Download progress" + text3, 
			(StoreXOption)9 => text2 + " Download completed" + text3, 
			(StoreXOption)10 => text2 + " Install started" + text3, 
			(StoreXOption)11 => text2 + " Install progress" + text3, 
			(StoreXOption)12 => text2 + " Install completed" + text3, 
			(StoreXOption)13 => text2 + " Services enabled for StoreX", 
			(StoreXOption)14 => text2 + " Services reverted after StoreX", 
			(StoreXOption)15 => text2 + " Sideloading enabled (registry)", 
			(StoreXOption)16 => text2 + " Sideloading restored (registry)", 
			(StoreXOption)17 => text2 + " Error" + text3, 
			_ => text2 + " Unknown stage" + text3, 
		};
	}
}
