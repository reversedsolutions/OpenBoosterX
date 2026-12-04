using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Modules.AppFeatures.Modules.CpuPerformanceStack;
using BoosterX.Modules.Common.Utils.Hardware;

namespace BoosterX.Core;

internal sealed class CpuPerformanceStackService
{
	private readonly IReadOnlyList<ICpuCapabilitiesSection> _list;

	private readonly CpuStackRecommendationEngineService __value;

	public CpuPerformanceStackService()
		: this(new BoosterX.Core.ArrayReadOnlyList<ICpuCapabilitiesSection>(new ICpuCapabilitiesSection[12]
		{
			new CpuStackSectionControlVerdictService(),
			new CpuStackSectionCpuTopologyService(),
			new CpuCapabilitiesSectionProvider(),
			new CpuStackSectionWindowsPpmService(),
			new LocalizedTextHandler(),
			new GenuineIntelService(),
			new CpuObservedBehaviorSectionProvider(),
			new CpuStackSectionRuntimeService(),
			new CpuStackSectionIntelService(),
			new CpuStackSectionAmdService(),
			new CpuPerformanceStackService2(),
			new CpuStackSectionWindowsPlatformService()
		}), CpuStackRecommendationEngineService.Create())
	{
	}

	internal CpuPerformanceStackService(IReadOnlyList<ICpuCapabilitiesSection> items, CpuStackRecommendationEngineService input1)
	{
		_list = items ?? Array.Empty<ICpuCapabilitiesSection>();
		__value = input1 ?? CpuStackRecommendationEngineService.Create();
	}

	public async Task<SectionsModel> ResolveSectionsModelAsync(CancellationToken cancellationToken)
	{
		return await ResolveSectionsModelAsyncCancellationToken(cancellationToken, null).ConfigureAwait(continueOnCapturedContext: false);
	}

	public async Task<SectionsModel> ResolveSectionsModelAsyncCancellationToken(CancellationToken cancellationToken, SourcesModel2 sourcesModel2)
	{
		cancellationToken.ThrowIfCancellationRequested();
		ManufacturerModelManager manufacturerModelManager = new ManufacturerModelManager(cancellationToken, sourcesModel2);
		TitleModel8[] array = await Task.WhenAll(_list.Select((ICpuCapabilitiesSection cpuCapabilitie4) => ResolveTitleModel8Async(cpuCapabilitie4, manufacturerModelManager, cancellationToken)).ToArray()).ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		SectionsModel sectionsModel = new SectionsModel(DateTime.Now, array);
		TitleModel8 item = __value.ResolveTitleModel8(sectionsModel);
		TitleModel8[] items = array.Concat(new BoosterX.Core.SingleItemReadOnlyList<TitleModel8>(item)).ToArray();
		SectionsModel sectionsModel2 = new SectionsModel(sectionsModel.GetDateTime(), items);
		return new SectionsModel(sectionsModel.GetDateTime(), items, __value.ResolvePowerPlanTitleModel(sectionsModel2));
	}

	private static async Task<TitleModel8> ResolveTitleModel8Async(ICpuCapabilitiesSection cpuCapabilitiesSection, ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		try
		{
			return await cpuCapabilitiesSection.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Provider " + cpuCapabilitiesSection.GetText() + " failed", ex2);
			return new TitleModel8(cpuCapabilitiesSection.GetText(), cpuCapabilitiesSection.GetLocalizedText(), cpuCapabilitiesSection.GetLocalizedText2(), new BoosterX.Core.SingleItemReadOnlyList<TitleModel15>(new TitleModel15(cpuCapabilitiesSection.GetText() + ".unavailable", LocalizedText.Create("CpuStackDataSource", Array.Empty<object>()), LocalizedText.Create("CpuStackUnavailable", Array.Empty<object>()), LocalizedText.CreateString(ex2.GetType().Name), CoreController2.GetInstance())), flag4: true);
		}
	}
}
