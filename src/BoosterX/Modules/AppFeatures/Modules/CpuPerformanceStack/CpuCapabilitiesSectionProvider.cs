using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;

namespace BoosterX.Modules.AppFeatures.Modules.CpuPerformanceStack;

internal sealed class CpuCapabilitiesSectionProvider : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "cpu-capabilities";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionCpuCapabilities", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionCpuCapabilitiesDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		ErrorModel2 errorModel = await manufacturerModelManager.GetTask6().ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		List<TitleModel15> items = new List<TitleModel15>(6)
		{
			ResolveTitleModel15(errorModel),
			ResolveTitleModel15String("capability.intel-hwp", "CpuStackHwpSpeedShift", errorModel.GetNullable5(), IsIntelCpu(errorModel), "CPUID.06H:EAX[7]"),
			ResolveTitleModel15String("capability.intel-hybrid", "CpuStackIntelHybridCapability", errorModel.GetNullable6(), IsIntelCpu(errorModel), "CPUID.07H.00H:EDX[15]"),
			ResolveTitleModel15String("capability.intel-hfi", "CpuStackIntelHfiCapability", errorModel.GetNullable7(), IsIntelCpu(errorModel), "CPUID.06H:EAX[19]"),
			ResolveTitleModel15String("capability.intel-thread-director", "CpuStackIntelThreadDirectorCapability", errorModel.GetNullable8(), IsIntelCpu(errorModel), "CPUID.06H:EAX[23]"),
			ResolveTitleModel15String("capability.amd-cppc", "CpuStackCppc", errorModel.GetNullable11(), IsAmdCpu(errorModel), "CPUID.80000008H:EBX[27]")
		};
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), items);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private static TitleModel15 ResolveTitleModel15(ErrorModel2 errorModel2)
	{
		bool flag = !string.IsNullOrWhiteSpace(errorModel2.GetText()) && errorModel2.GetNullable().HasValue && errorModel2.GetNullable2().HasValue && errorModel2.GetNullable3().HasValue;
		LocalizedText localizedText = LocalizedText.Create("CpuStackCpuSignature", Array.Empty<object>());
		LocalizedText localizedText2 = (flag ? LocalizedText.Create("CpuStackCpuSignatureFormat", new object[4]
		{
			errorModel2.GetText(),
			errorModel2.GetNullable(),
			errorModel2.GetNullable2(),
			errorModel2.GetNullable3()
		}) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		LocalizedText localizedText3 = (string.IsNullOrWhiteSpace(errorModel2.Error) ? null : LocalizedText.CreateString(errorModel2.Error));
		bool? flag2 = flag;
		bool flag3 = !flag;
		return new TitleModel15("capability.cpu-signature", localizedText, localizedText2, localizedText3, new CoreController2(null, flag2, null, null, null, null, null, null, null, flag3), flag ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("User-mode CPUID leaf 0/1")));
	}

	private static TitleModel15 ResolveTitleModel15String(string value, string text, bool? flag2, bool flag3, string text4)
	{
		LocalizedText localizedText = LocalizedText.Create(text, Array.Empty<object>());
		LocalizedText localizedText2 = ((!flag3) ? LocalizedText.Create("CpuStackNotApplicable", Array.Empty<object>()) : (flag2.HasValue ? LocalizedText.Create(flag2.Value ? "CpuStackSupported" : "CpuStackNotSupported", Array.Empty<object>()) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>())));
		LocalizedText localizedText3 = LocalizedText.Create("CpuStackCapabilityNotActivityDetail", Array.Empty<object>());
		bool? enabled = flag2;
		bool flag4 = !flag2.HasValue;
		return new TitleModel15(value, localizedText, localizedText2, localizedText3, new CoreController2(enabled, null, null, null, null, null, null, null, null, flag4), flag2.HasValue ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString(text4)));
	}

	private static bool IsIntelCpu(ErrorModel2 errorModel2)
	{
		return string.Equals(errorModel2.GetText(), "GenuineIntel", StringComparison.Ordinal);
	}

	private static bool IsAmdCpu(ErrorModel2 errorModel2)
	{
		return string.Equals(errorModel2.GetText(), "AuthenticAMD", StringComparison.Ordinal);
	}
}
