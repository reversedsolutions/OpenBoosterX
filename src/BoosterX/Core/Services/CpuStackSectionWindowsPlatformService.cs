using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CpuStackSectionWindowsPlatformService : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "windows-platform";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionWindowsPlatform", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionWindowsPlatformDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		DisplayVersionModel displayVersionModel = await manufacturerModelManager.GetTask5().ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), new BoosterX.Core.ArrayReadOnlyList<TitleModel15>(new TitleModel15[5]
		{
			ResolveTitleModel15("platform.windows", "CpuStackWindowsProduct", FormatText(new string[2]
			{
				displayVersionModel.GetText(),
				displayVersionModel.DisplayVersion
			})),
			ResolveTitleModel15("platform.build", "CpuStackWindowsBuild", displayVersionModel.GetText3()),
			ResolveTitleModel15("platform.edition", "CpuStackWindowsEdition", displayVersionModel.GetText2()),
			ResolveTitleModel15String("platform.mobile", "CpuStackPlatformMobile", displayVersionModel.GetNullable()),
			ResolveTitleModel15String("platform.battery", "CpuStackPlatformBattery", displayVersionModel.GetNullable2())
		}));
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private static TitleModel15 ResolveTitleModel15(string value, string text, string text2)
	{
		bool flag = !string.IsNullOrWhiteSpace(text2);
		LocalizedText localizedText = LocalizedText.Create(text, Array.Empty<object>());
		LocalizedText localizedText2 = (flag ? LocalizedText.CreateString(text2) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		CoreController2 coreController;
		if (!flag)
		{
			coreController = CoreController2.GetInstance();
		}
		else
		{
			bool? flag2 = true;
			coreController = new CoreController2(null, flag2);
		}
		return new TitleModel15(value, localizedText, localizedText2, null, coreController, flag ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("Windows registry / WMI")));
	}

	private static TitleModel15 ResolveTitleModel15String(string value, string text, bool? flag2)
	{
		LocalizedText localizedText = LocalizedText.Create(text, Array.Empty<object>());
		LocalizedText localizedText2 = (flag2.HasValue ? LocalizedText.Create(flag2.Value ? "CpuStackYes" : "CpuStackNo", Array.Empty<object>()) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		CoreController2 coreController;
		if (!flag2.HasValue)
		{
			coreController = CoreController2.GetInstance();
		}
		else
		{
			bool? flag3 = true;
			coreController = new CoreController2(null, flag3);
		}
		return new TitleModel15(value, localizedText, localizedText2, null, coreController, flag2.HasValue ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("Win32_ComputerSystem / GetSystemPowerStatus")));
	}

	private static string FormatText(string[] values)
	{
		return string.Join(" ", values.Where((string value3) => !string.IsNullOrWhiteSpace(value3)));
	}
}
