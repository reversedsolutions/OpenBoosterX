using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class AppStateHelper
{
	public static BoosterX.Core.ValueModel<NameModel21> ResolveValueModel(AbsolutePath absolutePath)
	{
		if (!absolutePath.Validate2())
		{
			return ErrorsModel.CreateValueModelMessageModel4<NameModel21>(new MessageModel4("Manifest file doesn't exist!").ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
		try
		{
			using Stream stream = absolutePath.GetStream();
			if (stream.Length == 0L)
			{
				return ErrorsModel.CreateValueModelMessageModel4<NameModel21>(new MessageModel4("Manifest file is empty!").ResolveMessageModel4("Path", absolutePath.GetText3()));
			}
			ChildrenModel childrenModel = BoosterXOptionKind17Handler.Create((BoosterXOptionKind17)0).CreateChildrenModel(stream, CoreController12.GetInstance());
			if (childrenModel == null)
			{
				return ErrorsModel.CreateValueModelMessageModel4<NameModel21>(new MessageModel4("KVSerializer returned null trying to parse the manifest file!").ResolveMessageModel4("Path", absolutePath.GetText3()));
			}
			if (!childrenModel.Name.Equals("AppState", StringComparison.Ordinal))
			{
				return ErrorsModel.CreateValueModelMessageModel4<NameModel21>(new MessageModel4("Manifest file is potentially broken because the name doesn't match!").ResolveMessageModel4("Path", absolutePath.GetText3()).ResolveMessageModel4("ExpectedName", "AppState").ResolveMessageModel4("ActualName", childrenModel.Name));
			}
			BoosterX.Core.ValueModel<DefaultValueRecord4> valueModel = VdfExtensions.ResolveValueModel4(childrenModel, "appid", VdfExtensions.ResolveDefaultValueRecord4);
			BoosterX.Core.ValueModel<NameKind4> valueModel2 = VdfExtensions.ResolveValueModel2(childrenModel, "Universe", VdfExtensions.CalculateValue, 0u).ResolveValueModel2((uint value3) => (NameKind4)value3);
			BoosterX.Core.ValueModel<string> valueModel3 = VdfExtensions.ResolveValueModel4(childrenModel, "name", VdfExtensions.FormatText);
			BoosterX.Core.ValueModel<NameKind2> valueModel4 = VdfExtensions.ResolveValueModel4(childrenModel, "StateFlags", VdfExtensions.CalculateValue).ResolveValueModel2((uint value4) => (NameKind2)value4);
			BoosterX.Core.ValueModel<AbsolutePath> valueModel5 = ResolveValueModelChildrenModel(childrenModel, absolutePath.GetCoreItem34Provider(), absolutePath);
			BoosterX.Core.ValueModel<DateTimeOffset> valueModel6 = VdfExtensions.ResolveValueModel2(childrenModel, "LastUpdated", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
			BoosterX.Core.ValueModel<UInt64Manager> valueModel7 = VdfExtensions.ResolveValueModel2(childrenModel, "SizeOnDisk", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
			BoosterX.Core.ValueModel<UInt64Manager> valueModel8 = VdfExtensions.ResolveValueModel2(childrenModel, "StagingSize", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
			BoosterX.Core.ValueModel<DefaultValueRecord3> valueModel9 = VdfExtensions.ResolveValueModel2(childrenModel, "buildid", VdfExtensions.ResolveDefaultValueRecord3, DefaultValueRecord3.DefaultValue);
			BoosterX.Core.ValueModel<SteamId> valueModel10 = VdfExtensions.ResolveValueModel2(childrenModel, "LastOwner", VdfExtensions.ResolveSteamId, SteamId.SteamId2);
			BoosterX.Core.ValueModel<uint> valueModel11 = VdfExtensions.ResolveValueModel2(childrenModel, "UpdateResult", VdfExtensions.CalculateValue, 0u);
			BoosterX.Core.ValueModel<UInt64Manager> valueModel12 = VdfExtensions.ResolveValueModel2(childrenModel, "BytesToDownload", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
			BoosterX.Core.ValueModel<UInt64Manager> valueModel13 = VdfExtensions.ResolveValueModel2(childrenModel, "BytesDownloaded", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
			BoosterX.Core.ValueModel<UInt64Manager> valueModel14 = VdfExtensions.ResolveValueModel2(childrenModel, "BytesToStage", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
			BoosterX.Core.ValueModel<UInt64Manager> valueModel15 = VdfExtensions.ResolveValueModel2(childrenModel, "BytesStaged", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
			BoosterX.Core.ValueModel<DefaultValueRecord3> valueModel16 = VdfExtensions.ResolveValueModel2(childrenModel, "TargetBuildID", VdfExtensions.ResolveDefaultValueRecord3, DefaultValueRecord3.DefaultValue);
			BoosterX.Core.ValueModel<NameKind3> valueModel17 = VdfExtensions.ResolveValueModel2(childrenModel, "AutoUpdateBehavior", (Func<FormatProviderHandler, byte>)VdfExtensions.ResolveByte, (byte)0).ResolveValueModel2((byte data5) => (NameKind3)data5);
			BoosterX.Core.ValueModel<NameKind5> valueModel18 = VdfExtensions.ResolveValueModel2(childrenModel, "AllowOtherDownloadsWhileRunning", (Func<FormatProviderHandler, byte>)VdfExtensions.ResolveByte, (byte)0).ResolveValueModel2((byte data6) => (NameKind5)data6);
			BoosterX.Core.ValueModel<DateTimeOffset> valueModel19 = VdfExtensions.ResolveValueModel2(childrenModel, "ScheduledAutoUpdate", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
			BoosterX.Core.ValueModel<bool> valueModel20 = VdfExtensions.ResolveValueModel2(childrenModel, "FullValidateAfterNextUpdate", VdfExtensions.Matches, item4: false);
			BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecordManager2>> valueModel21 = ResolveValueModel2(childrenModel);
			BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord, ValueRecord4>> valueModel22 = VdfExtensions.ResolveValueModel(childrenModel, "InstallScripts", (string value7) => DefaultValueRecord.Create(uint.Parse(value7)), (FormatProviderHandler formatProvider8) => VdfExtensions.ResolveValueRecord4(formatProvider8), null);
			BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecord4>> valueModel23 = VdfExtensions.ResolveValueModel(childrenModel, "SharedDepots", (string value9) => DefaultValueRecord.Create(uint.Parse(value9)), VdfExtensions.ResolveDefaultValueRecord4, null);
			BoosterX.Core.ValueModel<IReadOnlyDictionary<string, string>> valueModel24 = VdfExtensions.ResolveValueModel(childrenModel, "UserConfig", (string value10) => value10, VdfExtensions.FormatText, StringComparer.OrdinalIgnoreCase);
			BoosterX.Core.ValueModel<IReadOnlyDictionary<string, string>> valueModel25 = VdfExtensions.ResolveValueModel(childrenModel, "MountedConfig", (string value11) => value11, VdfExtensions.FormatText, StringComparer.OrdinalIgnoreCase);
			ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[25]
			{
				valueModel, valueModel2, valueModel3, valueModel4, valueModel5, valueModel6, valueModel7, valueModel8, valueModel9, valueModel10,
				valueModel11, valueModel12, valueModel13, valueModel14, valueModel15, valueModel16, valueModel17, valueModel18, valueModel19, valueModel20,
				valueModel21, valueModel22, valueModel23, valueModel24, valueModel25
			});
			if (errorsModel.Validate())
			{
				return errorsModel.CreateValueModel<NameModel21>();
			}
			NameModel21 nameModel = new NameModel21();
			nameModel.SetAbsolutePath(absolutePath);
			nameModel.SetDefaultValueRecord4(valueModel.Value);
			nameModel.SetNameKind4(valueModel2.Value);
			nameModel.Name = valueModel3.Value;
			nameModel.SetNameKind2(valueModel4.Value);
			nameModel.SetAbsolutePath2(valueModel5.Value);
			nameModel.SetDateTimeOffset(valueModel6.Value);
			nameModel.SetUInt64Manager(valueModel7.Value);
			nameModel.SetUInt64Manager2(valueModel8.Value);
			nameModel.SetDefaultValueRecord3(valueModel9.Value);
			nameModel.SetSteamId(valueModel10.Value);
			nameModel.SetUInt32(valueModel11.Value);
			nameModel.SetUInt64Manager3(valueModel12.Value);
			nameModel.SetUInt64Manager4(valueModel13.Value);
			nameModel.SetUInt64Manager5(valueModel14.Value);
			nameModel.SetUInt64Manager6(valueModel15.Value);
			nameModel.SetDefaultValueRecord32(valueModel16.Value);
			nameModel.SetNameKind3(valueModel17.Value);
			nameModel.SetNameKind5(valueModel18.Value);
			nameModel.SetDateTimeOffset2(valueModel19.Value);
			nameModel.SetFlag(valueModel20.Value);
			nameModel.SetReadOnlyDictionary(valueModel21.Value);
			nameModel.SetReadOnlyDictionary2(valueModel22.Value);
			nameModel.SetReadOnlyDictionary3(valueModel23.Value);
			nameModel.SetReadOnlyDictionary4(valueModel24.Value);
			nameModel.SetReadOnlyDictionary5(valueModel25.Value);
			return ErrorsModel.CreateValueModel(nameModel);
		}
		catch (Exception exception)
		{
			return ErrorsModel.CreateValueModelMessageModel4<NameModel21>(new CustomMessageModel("Exception was thrown while parsing the manifest file!", exception).ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
	}

	private static BoosterX.Core.ValueModel<AbsolutePath> ResolveValueModelChildrenModel(ChildrenModel childrenModel, ICoreItem34Provider coreItem34Provider, AbsolutePath absolutePath)
	{
		BoosterX.Core.ValueModel<ChildrenModel> valueModel = VdfExtensions.ResolveValueModel3(childrenModel, "installdir");
		if (valueModel.Validate())
		{
			return valueModel.CreateValueModel<AbsolutePath>();
		}
		BoosterX.Core.ValueModel<string> valueModel2 = VdfExtensions.ResolveValueModelChildrenModel(valueModel.Value, childrenModel, VdfExtensions.FormatText);
		if (valueModel2.Validate())
		{
			return valueModel2.CreateValueModel<AbsolutePath>();
		}
		string value = CoreUtility37.FormatText(valueModel2.Value);
		if (!CoreUtility37.Validate(value))
		{
			ValueRecord4 valueRecord = ValueRecord4.Create(value);
			return ErrorsModel.CreateValueModel(absolutePath.CreateAbsolutePath2().CreateAbsolutePathString("common").CreateAbsolutePath(valueRecord));
		}
		return ErrorsModel.CreateValueModel(coreItem34Provider.CreateAbsolutePath(value));
	}

	private static BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecordManager2>> ResolveValueModel2(ChildrenModel childrenModel)
	{
		ChildrenModel childrenModel2 = VdfExtensions.ResolveChildrenModel(childrenModel, "InstalledDepots");
		if (childrenModel2 == null)
		{
			return ErrorsModel.CreateValueModel((IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecordManager2>)ImmutableDictionary<DefaultValueRecord, DefaultValueRecordManager2>.Empty);
		}
		return ErrorsModel.ResolveValueModel3(childrenModel2.Children.Select(ResolveValueModel3).ToArray()).ResolveValueModel((IEnumerable<DefaultValueRecordManager2> items12) => ErrorsModel.CreateValueModel((IReadOnlyDictionary<DefaultValueRecord, DefaultValueRecordManager2>)items12.ToDictionary((DefaultValueRecordManager2 defaultValueRe13) => defaultValueRe13.GetDefaultValueRecord(), (DefaultValueRecordManager2 defaultValueRe14) => defaultValueRe14)));
	}

	private static BoosterX.Core.ValueModel<DefaultValueRecordManager2> ResolveValueModel3(ChildrenModel childrenModel)
	{
		if (!uint.TryParse(childrenModel.Name, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result))
		{
			return ErrorsModel.CreateValueModelMessageModel4<DefaultValueRecordManager2>(new MessageModel4("Unable to parse Depot name as a 32-bit unsigned integer!").ResolveMessageModel4("OriginalName", childrenModel.Name));
		}
		DefaultValueRecord defaultValueRecord = DefaultValueRecord.Create(result);
		BoosterX.Core.ValueModel<DefaultValueRecord2> valueModel = VdfExtensions.ResolveValueModel4(childrenModel, "manifest", VdfExtensions.ResolveDefaultValueRecord2);
		BoosterX.Core.ValueModel<UInt64Manager> valueModel2 = VdfExtensions.ResolveValueModel4(childrenModel, "size", VdfExtensions.ResolveUInt64Manager);
		BoosterX.Core.ValueModel<DefaultValueRecord4> valueModel3 = VdfExtensions.ResolveValueModel2(childrenModel, "dlcappid", VdfExtensions.ResolveDefaultValueRecord4, DefaultValueRecord4.DefaultValue);
		ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[3]
		{
			valueModel.GetErrorsModel(),
			valueModel2.GetErrorsModel(),
			valueModel3.GetErrorsModel()
		});
		if (errorsModel.Validate())
		{
			return errorsModel.CreateValueModel<DefaultValueRecordManager2>();
		}
		DefaultValueRecordManager2 defaultValueRecordManager = new DefaultValueRecordManager2();
		defaultValueRecordManager.SetDefaultValueRecord(defaultValueRecord);
		defaultValueRecordManager.SetDefaultValueRecord2(valueModel.Value);
		defaultValueRecordManager.SetUInt64Manager(valueModel2.Value);
		defaultValueRecordManager.SetDefaultValueRecord4(valueModel3.Value);
		return ErrorsModel.CreateValueModel(defaultValueRecordManager);
	}
}
