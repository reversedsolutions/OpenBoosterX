using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class LocalizedTextHandler : ICpuCapabilitiesSection
{
	[SpecialName]
	public string GetText()
	{
		return "windows-ppm-advanced";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionWindowsPpmAdvanced", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionWindowsPpmAdvancedDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		GuidManager4 obj = await manufacturerModelManager.GetTask4().ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		List<TitleModel15> list = obj.GetReadOnlyList().Where((TitleModel titleModel3) => !titleModel3.GetFlag()).Select(CpuStackSectionWindowsPpmService.ResolveTitleModel15)
			.ToList();
		if (list.Count == 0)
		{
			LocalizedText localizedText = LocalizedText.Create("CpuStackAdvancedSettings", Array.Empty<object>());
			LocalizedText localizedText2 = LocalizedText.Create("CpuStackNoAdvancedSettings", Array.Empty<object>());
			bool? flag = true;
			list.Add(new TitleModel15("ppm.advanced.none", localizedText, localizedText2, null, new CoreController2(null, null, flag)));
		}
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), list);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}
}
