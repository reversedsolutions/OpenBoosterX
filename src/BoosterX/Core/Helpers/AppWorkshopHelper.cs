using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class AppWorkshopHelper
{
	public static BoosterX.Core.ValueModel<AbsolutePathManager4> ResolveValueModel(AbsolutePath absolutePath)
	{
		if (!absolutePath.Validate2())
		{
			return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager4>(new MessageModel4("Manifest file doesn't exist!").ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
		try
		{
			using Stream stream = absolutePath.GetStream();
			ChildrenModel childrenModel = BoosterXOptionKind17Handler.Create((BoosterXOptionKind17)0).CreateChildrenModel(stream, CoreController12.GetInstance());
			if (childrenModel == null)
			{
				return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager4>(new MessageModel4("KVSerializer returned null trying to parse the manifest file!").ResolveMessageModel4("Path", absolutePath.GetText3()));
			}
			if (!childrenModel.Name.Equals("AppWorkshop", StringComparison.Ordinal))
			{
				return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager4>(new MessageModel4("Manifest file is potentially broken because the name doesn't match!").ResolveMessageModel4("Path", absolutePath.GetText3()).ResolveMessageModel4("ExpectedName", "AppWorkshop").ResolveMessageModel4("ActualName", childrenModel.Name));
			}
			BoosterX.Core.ValueModel<DefaultValueRecord4> valueModel = VdfExtensions.ResolveValueModel4(childrenModel, "appid", VdfExtensions.ResolveDefaultValueRecord4);
			BoosterX.Core.ValueModel<UInt64Manager> valueModel2 = VdfExtensions.ResolveValueModel2(childrenModel, "SizeOnDisk", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
			BoosterX.Core.ValueModel<bool> valueModel3 = VdfExtensions.ResolveValueModel2(childrenModel, "NeedsUpdate", VdfExtensions.Matches, item4: false);
			BoosterX.Core.ValueModel<bool> valueModel4 = VdfExtensions.ResolveValueModel2(childrenModel, "NeedsDownload", VdfExtensions.Matches, item4: false);
			BoosterX.Core.ValueModel<DateTimeOffset> valueModel5 = VdfExtensions.ResolveValueModel2(childrenModel, "TimeLastUpdated", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
			BoosterX.Core.ValueModel<DateTimeOffset> valueModel6 = VdfExtensions.ResolveValueModel2(childrenModel, "TimeLastAppRan", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
			BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager>> valueModel7 = ResolveValueModelChildrenModel(childrenModel);
			ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[7] { valueModel, valueModel2, valueModel3, valueModel4, valueModel5, valueModel6, valueModel7 });
			if (errorsModel.Validate())
			{
				return errorsModel.CreateValueModel<AbsolutePathManager4>();
			}
			AbsolutePathManager4 absolutePathManager = new AbsolutePathManager4();
			absolutePathManager.SetAbsolutePath(absolutePath);
			absolutePathManager.SetDefaultValueRecord4(valueModel.Value);
			absolutePathManager.SetUInt64Manager(valueModel2.Value);
			absolutePathManager.SetFlag(valueModel3.Value);
			absolutePathManager.SetFlagBoolean(valueModel4.Value);
			absolutePathManager.SetDateTimeOffset(valueModel5.Value);
			absolutePathManager.SetDateTimeOffset2(valueModel6.Value);
			absolutePathManager.SetReadOnlyDictionary(valueModel7.Value);
			return ErrorsModel.CreateValueModel(absolutePathManager);
		}
		catch (Exception exception)
		{
			return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager4>(new CustomMessageModel("Exception was thrown while parsing the manifest file!", exception).ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
	}

	private static BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager>> ResolveValueModelChildrenModel(ChildrenModel childrenModel)
	{
		ChildrenModel childrenModel5 = VdfExtensions.ResolveChildrenModel(childrenModel, "WorkshopItemsInstalled");
		if (childrenModel5 == null)
		{
			return ErrorsModel.CreateValueModel((IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager>)ImmutableDictionary<DefaultValueRecord5, DefaultValueRecordManager>.Empty);
		}
		BoosterX.Core.ValueModel<IEnumerable<DefaultValueRecordManager>> valueModel = ErrorsModel.ResolveValueModel3(childrenModel5.Children.Select(ResolveValueModel2).ToArray());
		if (valueModel.Validate())
		{
			return valueModel.CreateValueModel<IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager>>();
		}
		ChildrenModel childrenModel6 = VdfExtensions.ResolveChildrenModel(childrenModel, "WorkshopItemDetails");
		if (childrenModel6 == null)
		{
			return ErrorsModel.CreateValueModel((IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager>)valueModel.Value.ToDictionary((DefaultValueRecordManager defaultValueRe7) => defaultValueRe7.GetDefaultValueRecord5(), (DefaultValueRecordManager defaultValueRe8) => defaultValueRe8));
		}
		List<DefaultValueRecordManager> list = valueModel.Value.ToList();
		valueModel = ErrorsModel.ResolveValueModel3(childrenModel6.Children.Select((ChildrenModel childrenModel4) => ResolveValueModel3(childrenModel4, list)).ToArray());
		if (valueModel.Validate())
		{
			return valueModel.CreateValueModel<IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager>>();
		}
		return ErrorsModel.CreateValueModel((IReadOnlyDictionary<DefaultValueRecord5, DefaultValueRecordManager>)valueModel.Value.ToDictionary((DefaultValueRecordManager defaultValueRe9) => defaultValueRe9.GetDefaultValueRecord5(), (DefaultValueRecordManager defaultValueRe10) => defaultValueRe10));
	}

	private static BoosterX.Core.ValueModel<DefaultValueRecordManager> ResolveValueModel2(ChildrenModel childrenModel)
	{
		if (!ulong.TryParse(childrenModel.Name, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result))
		{
			return ErrorsModel.CreateValueModelMessageModel4<DefaultValueRecordManager>(new MessageModel4("Unable to parse WorkshopItem name as a 64-bit unsigned integer!").ResolveMessageModel4("OriginalName", childrenModel.Name));
		}
		DefaultValueRecord5 defaultValueRecord = DefaultValueRecord5.Create(result);
		BoosterX.Core.ValueModel<UInt64Manager> valueModel = VdfExtensions.ResolveValueModel4(childrenModel, "size", VdfExtensions.ResolveUInt64Manager);
		BoosterX.Core.ValueModel<DateTimeOffset> valueModel2 = VdfExtensions.ResolveValueModel2(childrenModel, "timeupdated", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
		BoosterX.Core.ValueModel<DefaultValueRecord6> valueModel3 = VdfExtensions.ResolveValueModel4(childrenModel, "manifest", VdfExtensions.ResolveDefaultValueRecord6);
		ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[3] { valueModel, valueModel2, valueModel3 });
		if (errorsModel.Validate())
		{
			return errorsModel.CreateValueModel<DefaultValueRecordManager>();
		}
		DefaultValueRecordManager defaultValueRecordManager = new DefaultValueRecordManager();
		defaultValueRecordManager.SetDefaultValueRecord5(defaultValueRecord);
		defaultValueRecordManager.SetUInt64Manager(valueModel.Value);
		defaultValueRecordManager.SetDefaultValueRecord6(valueModel3.Value);
		defaultValueRecordManager.SetDateTimeOffset(valueModel2.Value);
		return ErrorsModel.CreateValueModel(defaultValueRecordManager);
	}

	private static BoosterX.Core.ValueModel<DefaultValueRecordManager> ResolveValueModel3(ChildrenModel childrenModel, IEnumerable<DefaultValueRecordManager> items)
	{
		if (!ulong.TryParse(childrenModel.Name, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result))
		{
			return ErrorsModel.CreateValueModelMessageModel4<DefaultValueRecordManager>(new MessageModel4("Unable to parse WorkshopItem name as a 64-bit unsigned integer!").ResolveMessageModel4("OriginalName", childrenModel.Name));
		}
		DefaultValueRecord5 defaultValueRecord5 = DefaultValueRecord5.Create(result);
		BoosterX.Core.ValueModel<DefaultValueRecord6> valueModel = VdfExtensions.ResolveValueModel4(childrenModel, "manifest", VdfExtensions.ResolveDefaultValueRecord6);
		BoosterX.Core.ValueModel<DateTimeOffset> valueModel2 = VdfExtensions.ResolveValueModel2(childrenModel, "timeupdated", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
		BoosterX.Core.ValueModel<DateTimeOffset> valueModel3 = VdfExtensions.ResolveValueModel2(childrenModel, "timetouched", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
		BoosterX.Core.ValueModel<SteamId> valueModel4 = VdfExtensions.ResolveValueModel2(childrenModel, "subscribedby", VdfExtensions.CalculateValue, 0u).ResolveValueModel2((uint value11) => SteamId.CreateUInt32(value11, (NameKind4)1u, (BoosterXOptionKind40)1));
		ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[4] { valueModel, valueModel2, valueModel3, valueModel4 });
		if (errorsModel.Validate())
		{
			return errorsModel.CreateValueModel<DefaultValueRecordManager>();
		}
		DefaultValueRecordManager defaultValueRecordManager = items.FirstOrDefault((DefaultValueRecordManager defaultValueRe2) => defaultValueRe2.GetDefaultValueRecord5() == defaultValueRecord5);
		if (defaultValueRecordManager == null)
		{
			return ErrorsModel.CreateValueModelMessageModel4<DefaultValueRecordManager>(new MessageModel4("Unable to find previously parsed installed workshop item!").ResolveMessageModel4("WorkshopItemId", defaultValueRecord5));
		}
		DefaultValueRecordManager defaultValueRecordManager2 = new DefaultValueRecordManager();
		defaultValueRecordManager2.SetDefaultValueRecord5(defaultValueRecordManager.GetDefaultValueRecord5());
		defaultValueRecordManager2.SetUInt64Manager(defaultValueRecordManager.GetUInt64Manager());
		defaultValueRecordManager2.SetDefaultValueRecord6(valueModel.Value);
		defaultValueRecordManager2.SetDateTimeOffset(valueModel2.Value);
		defaultValueRecordManager2.SetDateTimeOffset2(valueModel3.Value);
		defaultValueRecordManager2.SetSteamId(valueModel4.Value);
		return ErrorsModel.CreateValueModel(defaultValueRecordManager2);
	}
}
