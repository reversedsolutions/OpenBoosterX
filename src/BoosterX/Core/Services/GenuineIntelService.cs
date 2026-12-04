using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class GenuineIntelService : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "hardware-autonomous";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionHardwareAutonomous", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionHardwareAutonomousDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		Task<ErrorModel2> task = manufacturerModelManager.GetTask6();
		Task<GuidManager4> task2 = manufacturerModelManager.GetTask4();
		await Task.WhenAll(task, task2).ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		ErrorModel2 errorModel = await task.ConfigureAwait(continueOnCapturedContext: false);
		TitleModel titleModel = (await task2.ConfigureAwait(continueOnCapturedContext: false)).CreateTitleModel("ppm.autonomous-mode");
		List<TitleModel15> items = new List<TitleModel15>(3)
		{
			ResolveTitleModel15(errorModel),
			ResolveTitleModel15TitleModel(titleModel),
			new TitleModel15("hardware.autonomous-effect", LocalizedText.Create("CpuStackAutonomousEffectiveness", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), LocalizedText.Create("CpuStackAutonomousEffectivenessDetail", Array.Empty<object>()), new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true), LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("ObservedBehaviorProvider pending")))
		};
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), items);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private static TitleModel15 ResolveTitleModel15(ErrorModel2 errorModel2)
	{
		bool? flag = (string.Equals(errorModel2.GetText(), "GenuineIntel", StringComparison.Ordinal) ? errorModel2.GetNullable5() : (string.Equals(errorModel2.GetText(), "AuthenticAMD", StringComparison.Ordinal) ? errorModel2.GetNullable11() : null));
		LocalizedText localizedText = LocalizedText.Create("CpuStackHardwareAutonomousCapability", Array.Empty<object>());
		LocalizedText localizedText2 = (flag.HasValue ? LocalizedText.Create(flag.Value ? "CpuStackSupported" : "CpuStackNotSupported", Array.Empty<object>()) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		LocalizedText localizedText3 = LocalizedText.Create("CpuStackCapabilityNotActivityDetail", Array.Empty<object>());
		bool? enabled = flag;
		bool flag2 = !flag.HasValue;
		return new TitleModel15("hardware.autonomous-capability", localizedText, localizedText2, localizedText3, new CoreController2(enabled, null, null, null, null, null, null, null, null, flag2), flag.HasValue ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("CPUID capability provider")));
	}

	private static TitleModel15 ResolveTitleModel15TitleModel(TitleModel titleModel)
	{
		LocalizedText localizedText = LocalizedText.Create("CpuStackWindowsAutonomousPolicy", Array.Empty<object>());
		LocalizedText localizedText2 = ((titleModel == null || !titleModel.Validate()) ? LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()) : LocalizedText.Create("CpuStackCurrentPersonalityDefaultAcDcValueFormat", new object[4]
		{
			SystemManagerHelper12.FormatText(titleModel.GetNullable(), titleModel.GetTitleKind()),
			SystemManagerHelper12.FormatText(titleModel.GetNullable2(), titleModel.GetTitleKind()),
			SystemManagerHelper12.FormatText(titleModel.GetNullable3(), titleModel.GetTitleKind()),
			SystemManagerHelper12.FormatText(titleModel.GetNullable4(), titleModel.GetTitleKind())
		}));
		LocalizedText localizedText3 = LocalizedText.Create("CpuStackWindowsAutonomousPolicyDetail", Array.Empty<object>());
		bool? flag = titleModel?.Validate();
		bool? flag2 = titleModel?.GetBoolean();
		bool? flag3 = titleModel?.GetBoolean2();
		return new TitleModel15("hardware.windows-autonomous-policy", localizedText, localizedText2, localizedText3, new CoreController2(null, null, flag, null, null, null, null, null, null, flag9: true, flag2, flag3), (titleModel != null && titleModel.Validate()) ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("PowrProf autonomous performance policy")));
	}
}
