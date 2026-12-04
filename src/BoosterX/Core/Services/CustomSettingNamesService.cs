using System.CodeDom.Compiler;
using System.Diagnostics;
using System.Globalization;
using System.Resources;

namespace BoosterX.Core;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "17.0.0.0")]
[DebuggerNonUserCode]
internal sealed class CustomSettingNamesService
{
	private static ResourceManager _resourceManager;

	private static CultureInfo _cultureInfo;

	internal CustomSettingNamesService()
	{
	}

	internal static ResourceManager CreateResourceManager()
	{
		if (_resourceManager == null)
		{
			_resourceManager = new ResourceManager("BoosterX.Properties.Resources", typeof(CustomSettingNamesService).Assembly);
		}
		return _resourceManager;
	}

	internal static CultureInfo GetCultureInfo()
	{
		return _cultureInfo;
	}

	internal static void SetCultureInfo(CultureInfo formatProvider)
	{
		_cultureInfo = formatProvider;
	}

	internal static byte[] GetByte()
	{
		return (byte[])CreateResourceManager().GetObject("CustomSettingNames", _cultureInfo);
	}

	internal static string GetText()
	{
		return CreateResourceManager().GetString("String1", _cultureInfo);
	}
}
