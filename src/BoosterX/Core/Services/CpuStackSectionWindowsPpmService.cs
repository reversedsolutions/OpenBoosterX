using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace BoosterX.Core;

internal sealed class CpuStackSectionWindowsPpmService : ICpuCapabilitiesSection
{
	private static readonly Guid _id = new Guid("961cc777-2547-4f9d-8174-7d86181b8a7a");

	private static readonly Guid _id2 = new Guid("3af9b8d9-7c97-431d-ad78-34a8bfea439f");

	private static readonly Guid _id3 = new Guid("ded574b5-45a0-4f42-8737-46345c09c238");

	[SpecialName]
	public string GetText()
	{
		return "windows-ppm";
	}

	string ICpuCapabilitiesSection.GetText()
	{

		return this.GetText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText()
	{
		return LocalizedText.Create("CpuStackSectionWindowsPpm", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText()
	{

		return this.GetLocalizedText();
	}

	[SpecialName]
	public LocalizedText GetLocalizedText2()
	{
		return LocalizedText.Create("CpuStackSectionWindowsPpmDescription", Array.Empty<object>());
	}

	LocalizedText ICpuCapabilitiesSection.GetLocalizedText2()
	{

		return this.GetLocalizedText2();
	}

	public async Task<TitleModel8> ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{
		GuidManager4 guidManager = await manufacturerModelManager.GetTask4().ConfigureAwait(continueOnCapturedContext: false);
		cancellationToken.ThrowIfCancellationRequested();
		List<TitleModel15> list = new List<TitleModel15>(4);
		List<TitleModel15> list2 = list;
		LocalizedText localizedText = LocalizedText.Create("CpuStackActivePowerScheme", Array.Empty<object>());
		LocalizedText localizedText2 = LocalizedText.CreateString(string.IsNullOrWhiteSpace(guidManager.GetText()) ? guidManager.GetGuid().ToString("D") : guidManager.GetText());
		LocalizedText localizedText3 = LocalizedText.CreateString(guidManager.GetGuid().ToString("D"));
		bool? flag = true;
		list2.Add(new TitleModel15("ppm.active-scheme", localizedText, localizedText2, localizedText3, new CoreController2(null, null, flag), LowMode.High, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("PowrProf: PowerGetActiveScheme"))));
		List<TitleModel15> list3 = list;
		LocalizedText localizedText4 = LocalizedText.Create("CpuStackPowerSchemePersonality", Array.Empty<object>());
		LocalizedText localizedText5 = LocalizedText.Create("CpuStackPowerSchemePersonalityFormat", new object[2]
		{
			SystemManagerHelper12.ResolveLocalizedText(guidManager.GetNullable()).GetText3(),
			SystemManagerHelper12.ResolveLocalizedText(guidManager.GetNullable2()).GetText3()
		});
		LocalizedText localizedText6 = LocalizedText.Create("CpuStackPowerSchemePersonalityDetail", Array.Empty<object>());
		flag = guidManager.GetNullable().HasValue || guidManager.GetNullable2().HasValue;
		list3.Add(new TitleModel15("ppm.scheme-personality", localizedText4, localizedText5, localizedText6, new CoreController2(null, null, flag), (guidManager.GetNullable().HasValue || guidManager.GetNullable2().HasValue) ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("PowrProf: PERSONALITY setting in SUB_NONE"))));
		list.Add(new TitleModel15("ppm.historical-before", LocalizedText.Create("CpuStackHistoricalBefore", Array.Empty<object>()), LocalizedText.Create("CpuStackNotCollected", Array.Empty<object>()), LocalizedText.Create("CpuStackHistoricalBeforeDetail", Array.Empty<object>()), new CoreController2(null, null, null, null, null, null, null, null, null, flag9: true)));
		List<TitleModel15> list4 = list;
		LocalizedText localizedText7 = LocalizedText.Create("CpuStackEnumeratedProcessorSettings", Array.Empty<object>());
		LocalizedText localizedText8 = LocalizedText.Create("CpuStackEnumeratedProcessorSettingsFormat", new object[3]
		{
			guidManager.GetReadOnlyList().Count,
			guidManager.GetReadOnlyList().Count((TitleModel titleModel5) => titleModel5.GetFlag()),
			guidManager.GetReadOnlyList().Count((TitleModel titleModel6) => !titleModel6.GetFlag())
		});
		LocalizedText localizedText9 = LocalizedText.Create("CpuStackEnumeratedProcessorSettingsDetail", Array.Empty<object>());
		flag = guidManager.GetReadOnlyList().Count > 0;
		list4.Add(new TitleModel15("ppm.enumerated-settings", localizedText7, localizedText8, localizedText9, new CoreController2(null, null, flag), LowMode.High, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("PowrProf: PowerEnumerate"))));
		List<TitleModel15> list5 = list;
		if (SystemManagerService7.TryGetValue(out var systemManagerService, out var _))
		{
			using (systemManagerService)
			{
				if (systemManagerService.TryGetValueGuid(out var id))
				{
					LocalizedText localizedText10 = LocalizedText.Create("CpuStackPowerMode", Array.Empty<object>());
					LocalizedText localizedText11 = ResolveLocalizedText(id);
					LocalizedText localizedText12 = LocalizedText.CreateString(id.ToString("D"));
					flag = true;
					list5.Add(new TitleModel15("ppm.power-mode", localizedText10, localizedText11, localizedText12, new CoreController2(null, null, flag), LowMode.High, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("PowrProf: PowerRegisterForEffectivePowerModeNotifications"))));
				}
			}
		}
		if (list5.All((TitleModel15 titleModel157) => titleModel157.Id != "ppm.power-mode"))
		{
			list5.Add(new TitleModel15("ppm.power-mode", LocalizedText.Create("CpuStackPowerMode", Array.Empty<object>()), LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()), null, CoreController2.GetInstance()));
		}
		if (SystemManagerHelper9.TryGetValueByte(out var data))
		{
			object value = data switch
			{
				1 => "CpuStackPowerSourceAc",
				0 => "CpuStackPowerSourceBattery",
				_ => "CpuStackUnknown",
			};
			list = list5;
			LocalizedText localizedText13 = LocalizedText.Create("CpuStackPowerSource", Array.Empty<object>());
			LocalizedText localizedText14 = LocalizedText.Create((string)value, Array.Empty<object>());
			bool flag2 = (uint)data <= 1u;
			List<TitleModel15> list6 = list;
			CoreController2 coreController;
			if (!flag2)
			{
				coreController = CoreController2.GetInstance();
			}
			else
			{
				flag = true;
				coreController = new CoreController2(null, null, flag);
			}
			list6.Add(new TitleModel15("ppm.power-source", localizedText13, localizedText14, null, coreController));
		}
		list5.AddRange(guidManager.GetReadOnlyList().Where((TitleModel titleModel8) => titleModel8.GetFlag()).Select(ResolveTitleModel15));
		return new TitleModel8(GetText(), GetLocalizedText(), GetLocalizedText2(), list5);
	}

	Task<TitleModel8> ICpuCapabilitiesSection.ResolveTitleModel8Async(ManufacturerModelManager manufacturerModelManager, CancellationToken cancellationToken)
	{

		return this.ResolveTitleModel8Async(manufacturerModelManager, cancellationToken);
	}

	internal static TitleModel15 ResolveTitleModel15(TitleModel titleModel)
	{
		string text = titleModel.GetText();
		LocalizedText title = titleModel.Title;
		LocalizedText localizedText = (titleModel.Validate() ? LocalizedText.Create("CpuStackCurrentPersonalityDefaultAcDcValueFormat", new object[4]
		{
			SystemManagerHelper12.FormatText(titleModel.GetNullable(), titleModel.GetTitleKind()),
			SystemManagerHelper12.FormatText(titleModel.GetNullable2(), titleModel.GetTitleKind()),
			SystemManagerHelper12.FormatText(titleModel.GetNullable3(), titleModel.GetTitleKind()),
			SystemManagerHelper12.FormatText(titleModel.GetNullable4(), titleModel.GetTitleKind())
		}) : LocalizedText.Create("CpuStackUnknown", Array.Empty<object>()));
		LocalizedText localizedText2 = LocalizedText.CreateString(titleModel.Id.ToString("D"));
		bool? flag = titleModel.Validate();
		bool? boolean = titleModel.GetBoolean();
		bool? boolean2 = titleModel.GetBoolean2();
		return new TitleModel15(text, title, localizedText, localizedText2, new CoreController2(null, null, flag, null, null, null, null, null, null, flag9: true, boolean, boolean2), titleModel.Validate() ? LowMode.High : LowMode.Unknown, new BoosterX.Core.SingleItemReadOnlyList<LocalizedText>(LocalizedText.CreateString("PowrProf: PowerRead*ValueIndex, PowerRead*DefaultIndex, PowerSettingAccessCheck")));
	}

	private static LocalizedText ResolveLocalizedText(Guid id)
	{
		if (id == Guid.Empty)
		{
			return LocalizedText.Create("CpuStackPowerModeDefault", Array.Empty<object>());
		}
		if (id == _id)
		{
			return LocalizedText.Create("CpuStackPowerModeBestEfficiency", Array.Empty<object>());
		}
		if (!(id == _id3) && !(id == _id2))
		{
			return LocalizedText.Create("CpuStackPowerModeCustom", Array.Empty<object>());
		}
		return LocalizedText.Create("CpuStackPowerModeBestPerformance", Array.Empty<object>());
	}
}
