using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.UI;

namespace BoosterX.Core;

internal abstract class ManufacturerModelHandler : ICpuCapabilitiesSection
{
	protected internal ManufacturerModelHandler()
	{
	}

	protected internal abstract bool IsValidManufacturerModel(ManufacturerModel manufacturerModel);

	protected internal abstract IReadOnlyList<TitleModel9> GetTitleModel9();

	[SpecialName]
	public abstract string GetText();

	[SpecialName]
	public abstract LocalizedText GetLocalizedText();

	[SpecialName]
	public abstract LocalizedText GetLocalizedText2();

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		ManufacturerModel manufacturerModel = await manufacturerModelManager.GetTask().ConfigureAwait(continueOnCapturedContext: false);
		IReadOnlyList<SourceModel2> source = await manufacturerModelManager.GetTask3().ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		bool flag = IsValidManufacturerModel(manufacturerModel);
		List<TitleModel15> list = new List<TitleModel15>();
		foreach (TitleModel9 titleModel9 in GetTitleModel9())
		{
			cancellationToken.ThrowIfCancellationRequested();
			SourcesModel[] array = source.Select((SourceModel2 sourceModel214) => SourceModelHelper.ResolveSourcesModel(sourceModel214, titleModel9)).Where((SourcesModel sourcesModel5) => sourcesModel5.Validate()).ToArray();
			bool? boolean = ResolveBoolean(array.Select((SourcesModel sourcesModel6) => sourcesModel6.GetSourceModel2().GetNullable3()));
			bool? boolean2 = ResolveBoolean(array.Select((SourcesModel sourcesModel7) => sourcesModel7.GetSourceModel2().GetNullable4()));
			LowMode lowMode = ((array.Length != 0) ? array.OrderByDescending((SourcesModel sourcesModel8) => sourcesModel8.GetLowMode()).First().GetLowMode() : LowMode.Unknown);
			IReadOnlyList<LocalizedText> items = array.SelectMany((SourcesModel sourcesModel9) => sourcesModel9.Sources).Distinct(StringComparer.OrdinalIgnoreCase).Select(LocalizedText.CreateString)
				.ToArray();
			string id = titleModel9.Id;
			LocalizedText localizedText = LocalizedText.CreateString(titleModel9.Title);
			LocalizedText localizedText2 = ((array.Length == 0) ? LocalizedText.Create("CpuStackNotDetected", Array.Empty<object>()) : LocalizedText.Create("CpuStackEvidenceCountFormat", new object[1] { array.Length }));
			LocalizedText localizedText3 = ((array.Length == 0) ? LocalizedText.Create(flag ? "CpuStackNoComponentEvidence" : "CpuStackVendorDoesNotMatch", Array.Empty<object>()) : LocalizedText.CreateString(BuildText(array)));
			CoreController2 coreController = new CoreController2();
			coreController.SetBoolean4(array.Length != 0);
			coreController.SetBoolean5(boolean);
			coreController.SetBoolean6(boolean2);
			coreController.SetFlag(flag);
			list.Add(new TitleModel15(id, localizedText, localizedText2, localizedText3, coreController, lowMode, items));
		}
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), list);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	private static bool? ResolveBoolean(IEnumerable<bool?> items)
	{
		bool?[] array = items.Where((bool? enabled10) => enabled10.HasValue).ToArray();
		if (array.Length == 0)
		{
			return null;
		}
		if (array.Any((bool? enabled11) => enabled11 == false))
		{
			return false;
		}
		return array.Any((bool? enabled12) => enabled12.GetValueOrDefault());
	}

	private static string BuildText(IEnumerable<SourcesModel> items)
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (SourcesModel item in items.Take(5))
		{
			SourceModel2 sourceModel = item.GetSourceModel2();
			if (stringBuilder.Length > 0)
			{
				stringBuilder.AppendLine();
			}
			stringBuilder.Append((sourceModel.Source == PnpDeviceMode.PnpDevice) ? "PnP" : "Service");
			stringBuilder.Append(": ");
			stringBuilder.Append(sourceModel.Name ?? sourceModel.ServiceName ?? sourceModel.InstanceId ?? "Unknown");
			if (!string.IsNullOrWhiteSpace(sourceModel.ServiceName))
			{
				stringBuilder.Append(" | service=");
				stringBuilder.Append(sourceModel.ServiceName);
			}
			if (!string.IsNullOrWhiteSpace(sourceModel.GetText5()))
			{
				stringBuilder.Append(" | driver=");
				stringBuilder.Append(sourceModel.GetText5());
			}
			if (!string.IsNullOrWhiteSpace(sourceModel.GetText6()))
			{
				stringBuilder.Append(" | INF=");
				stringBuilder.Append(sourceModel.GetText6());
			}
			if ((sourceModel.GetNullable() ?? 0) != 0)
			{
				stringBuilder.Append(" | CM_PROB=");
				stringBuilder.Append(sourceModel.GetNullable().Value);
			}
			stringBuilder.Append(" | confidence=");
			stringBuilder.Append(item.GetLowMode());
			if (item.Sources.Count > 0)
			{
				stringBuilder.Append(" | sources=");
				stringBuilder.Append(string.Join(",", item.Sources));
			}
		}
		return stringBuilder.ToString();
	}
}
