using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using BoosterX.Core;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal static class UserLocalConfigStoreHelper
{
	public static BoosterX.Core.ValueModel<AbsolutePathManager3> ResolveValueModel(SteamId steamId, AbsolutePath absolutePath)
	{
		if (!absolutePath.Validate2())
		{
			return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager3>(new MessageModel4("Config file doesn't exist!").ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
		try
		{
			using Stream stream = absolutePath.GetStream();
			BoosterXOptionKind17Handler boosterXOptionKind17Handler = BoosterXOptionKind17Handler.Create((BoosterXOptionKind17)0);
			CoreController12 coreController = new CoreController12();
			coreController.SetFlag(enabled: true);
			ChildrenModel childrenModel = boosterXOptionKind17Handler.CreateChildrenModel(stream, coreController);
			if (childrenModel == null)
			{
				return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager3>(new MessageModel4("KVSerializer returned null trying to parse the config file!").ResolveMessageModel4("Path", absolutePath.GetText3()));
			}
			if (!childrenModel.Name.Equals("UserLocalConfigStore", StringComparison.Ordinal))
			{
				return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager3>(new MessageModel4("Config file is potentially broken because the name doesn't match!").ResolveMessageModel4("Path", absolutePath.GetText3()).ResolveMessageModel4("ExpectedName", "UserLocalConfigStore").ResolveMessageModel4("ActualName", childrenModel.Name));
			}
			BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3>> valueModel = ResolveValueModelChildrenModel(childrenModel);
			ChildrenModel childrenModel2 = VdfExtensions.ResolveChildrenModel(VdfExtensions.ResolveChildrenModel(childrenModel, "WebStorage"), "system");
			BoosterX.Core.ValueModel<AbsolutePath?> valueModel2 = ((childrenModel2 == null) ? ErrorsModel.CreateValueModel<AbsolutePath?>(null) : VdfExtensions.ResolveValueModel2(childrenModel2, "InGameOverlayScreenshotSaveUncompressedPath", (Func<FormatProviderHandler, AbsolutePath?>)((FormatProviderHandler formatProvider8) => VdfExtensions.ResolveAbsolutePath(formatProvider8, absolutePath.GetCoreItem34Provider())), (AbsolutePath?)null));
			ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[2] { valueModel, valueModel2 });
			if (errorsModel.Validate())
			{
				return errorsModel.CreateValueModel<AbsolutePathManager3>();
			}
			AbsolutePathManager3 absolutePathManager = new AbsolutePathManager3();
			absolutePathManager.SetAbsolutePath(absolutePath);
			absolutePathManager.SetSteamId(steamId);
			absolutePathManager.SetReadOnlyDictionary(valueModel.Value);
			absolutePathManager.SetNullable(valueModel2.Value);
			return ErrorsModel.CreateValueModel(absolutePathManager);
		}
		catch (Exception exception)
		{
			return ErrorsModel.CreateValueModelMessageModel4<AbsolutePathManager3>(new CustomMessageModel("Exception was thrown while parsing the config file!", exception).ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
	}

	private static BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3>> ResolveValueModelChildrenModel(ChildrenModel childrenModel)
	{
		BoosterX.Core.ValueModel<ChildrenModel> valueModel = VdfExtensions.ResolveValueModel3(childrenModel, "Software");
		if (valueModel.Validate())
		{
			return valueModel.CreateValueModel<IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3>>();
		}
		BoosterX.Core.ValueModel<ChildrenModel> valueModel2 = VdfExtensions.ResolveValueModel3(valueModel.Value, "Valve");
		if (valueModel2.Validate())
		{
			return valueModel2.CreateValueModel<IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3>>();
		}
		BoosterX.Core.ValueModel<ChildrenModel> valueModel3 = VdfExtensions.ResolveValueModel3(valueModel2.Value, "Steam");
		if (valueModel3.Validate())
		{
			return valueModel3.CreateValueModel<IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3>>();
		}
		BoosterX.Core.ValueModel<ChildrenModel> valueModel4 = VdfExtensions.ResolveValueModel3(valueModel3.Value, "apps");
		if (valueModel4.Validate())
		{
			return valueModel4.CreateValueModel<IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3>>();
		}
		return ErrorsModel.ResolveValueModel3(valueModel4.Value.Children.Select(ResolveValueModel2).ToArray()).ResolveValueModel((IEnumerable<DefaultValueRecordManager3> items3) => ErrorsModel.CreateValueModel((IReadOnlyDictionary<DefaultValueRecord4, DefaultValueRecordManager3>)items3.ToDictionary((DefaultValueRecordManager3 defaultValueRe4) => defaultValueRe4.GetDefaultValueRecord4(), (DefaultValueRecordManager3 defaultValueRe5) => defaultValueRe5)));
	}

	private static BoosterX.Core.ValueModel<DefaultValueRecordManager3> ResolveValueModel2(ChildrenModel childrenModel)
	{
		if (!uint.TryParse(childrenModel.Name, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out var result))
		{
			return ErrorsModel.CreateValueModelMessageModel4<DefaultValueRecordManager3>(new MessageModel4("Unable to parse AppId as a 32-bit unsigned integer!").ResolveMessageModel4("OriginalName", childrenModel.Name));
		}
		DefaultValueRecord4 defaultValueRecord = DefaultValueRecord4.Create(result);
		BoosterX.Core.ValueModel<DateTimeOffset> valueModel = VdfExtensions.ResolveValueModel2(childrenModel, "LastPlayed", VdfExtensions.ResolveDateTimeOffset, CoreUtility33.Timestamp);
		BoosterX.Core.ValueModel<TimeSpan> valueModel2 = VdfExtensions.ResolveValueModel2(childrenModel, "Playtime", VdfExtensions.CalculateValue, 0u).ResolveValueModel2((uint value6) => TimeSpan.FromMinutes(value6));
		BoosterX.Core.ValueModel<string> valueModel3 = VdfExtensions.ResolveValueModel2(childrenModel, "LaunchOptions", VdfExtensions.FormatText, string.Empty);
		ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[3]
		{
			valueModel.GetErrorsModel(),
			valueModel2.GetErrorsModel(),
			valueModel3.GetErrorsModel()
		});
		if (errorsModel.Validate())
		{
			return errorsModel.CreateValueModel<DefaultValueRecordManager3>();
		}
		DefaultValueRecordManager3 defaultValueRecordManager = new DefaultValueRecordManager3();
		defaultValueRecordManager.SetDefaultValueRecord4(defaultValueRecord);
		defaultValueRecordManager.SetDateTimeOffset(valueModel.Value);
		defaultValueRecordManager.SetTimeSpan(valueModel2.Value);
		defaultValueRecordManager.SetText(valueModel3.Value);
		return ErrorsModel.CreateValueModel(defaultValueRecordManager);
	}
}
