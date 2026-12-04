using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class ExpectedNameHelper
{
	public static BoosterX.Core.ValueModel<CountModel2> ResolveValueModel(AbsolutePath absolutePath)
	{
		if (!absolutePath.Validate2())
		{
			return ErrorsModel.CreateValueModelMessageModel4<CountModel2>(new MessageModel4("Manifest file doesn't exist!").ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
		try
		{
			using Stream stream = absolutePath.GetStream();
			ChildrenModel childrenModel = BoosterXOptionKind17Handler.Create((BoosterXOptionKind17)0).CreateChildrenModel(stream, CoreController12.GetInstance());
			if (childrenModel == null)
			{
				return ErrorsModel.CreateValueModelMessageModel4<CountModel2>(new MessageModel4("KVSerializer returned null trying to parse the manifest file!").ResolveMessageModel4("Path", absolutePath.GetText3()));
			}
			if (!childrenModel.Name.Equals("libraryfolders", StringComparison.Ordinal))
			{
				return ErrorsModel.CreateValueModelMessageModel4<CountModel2>(new MessageModel4("Manifest file is potentially broken because the name doesn't match!").ResolveMessageModel4("Path", absolutePath.GetText3()).ResolveMessageModel4("ExpectedName", "libraryfolders").ResolveMessageModel4("ActualName", childrenModel.Name));
			}
			BoosterX.Core.ValueModel<IReadOnlyList<PathModel12>> valueModel = ResolveValueModelChildrenModel(childrenModel, absolutePath.GetCoreItem34Provider());
			if (valueModel.Validate())
			{
				return valueModel.CreateValueModel<CountModel2>();
			}
			CountModel2 countModel = new CountModel2();
			countModel.SetAbsolutePath(absolutePath);
			countModel.SetReadOnlyList(valueModel.Value);
			return ErrorsModel.CreateValueModel(countModel);
		}
		catch (Exception exception)
		{
			return ErrorsModel.CreateValueModelMessageModel4<CountModel2>(new CustomMessageModel("Exception was thrown while parsing the manifest file!", exception).ResolveMessageModel4("Path", absolutePath.GetText3()));
		}
	}

	private static BoosterX.Core.ValueModel<IReadOnlyList<PathModel12>> ResolveValueModelChildrenModel(ChildrenModel childrenModel, ICoreItem34Provider coreItem34Provider)
	{
		ChildrenModel[] array = childrenModel.Children.Where(IsValidChildrenModel).ToArray();
		if (array.Length == 0)
		{
			return ErrorsModel.CreateValueModel((IReadOnlyList<PathModel12>)Array.Empty<PathModel12>());
		}
		BoosterX.Core.ValueModel<PathModel12>[] array2 = array.Select((ChildrenModel childrenModel4) => ResolveValueModel2(childrenModel4, coreItem34Provider)).ToArray();
		List<PathModel12> list = array2.Where((BoosterX.Core.ValueModel<PathModel12> valueModel7) => valueModel7.GetFlag()).Select((BoosterX.Core.ValueModel<PathModel12> valueModel8) => valueModel8.Value).ToList();
		if (list.Count > 0)
		{
			return ErrorsModel.CreateValueModel((IReadOnlyList<PathModel12>)list);
		}
		return ErrorsModel.ResolveValueModel3(array2).ResolveValueModel((IEnumerable<PathModel12> items9) => ErrorsModel.CreateValueModel((IReadOnlyList<PathModel12>)items9.ToList()));
	}

	private static bool IsValidChildrenModel(ChildrenModel childrenModel)
	{
		uint result;
		return uint.TryParse(childrenModel.Name, NumberStyles.Integer, NumberFormatInfo.InvariantInfo, out result);
	}

	private static BoosterX.Core.ValueModel<PathModel12> ResolveValueModel2(ChildrenModel childrenModel, ICoreItem34Provider coreItem34Provider)
	{
		BoosterX.Core.ValueModel<AbsolutePath> valueModel = VdfExtensions.ResolveValueModel4(childrenModel, "path", (FormatProviderHandler formatProvider2) => VdfExtensions.ResolveAbsolutePath(formatProvider2, coreItem34Provider));
		BoosterX.Core.ValueModel<string> valueModel2 = VdfExtensions.ResolveValueModel2(childrenModel, "label", VdfExtensions.FormatText, string.Empty);
		BoosterX.Core.ValueModel<UInt64Manager> valueModel3 = VdfExtensions.ResolveValueModel2(childrenModel, "totalsize", VdfExtensions.ResolveUInt64Manager, UInt64Manager.GetInstance());
		BoosterX.Core.ValueModel<IReadOnlyDictionary<DefaultValueRecord4, UInt64Manager>> valueModel4 = VdfExtensions.ResolveValueModel(childrenModel, "apps", (string value10) => DefaultValueRecord4.Create(uint.Parse(value10)), VdfExtensions.ResolveUInt64Manager, null);
		ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[4]
		{
			valueModel.GetErrorsModel(),
			valueModel2.GetErrorsModel(),
			valueModel3.GetErrorsModel(),
			valueModel4.GetErrorsModel()
		});
		if (errorsModel.Validate())
		{
			return errorsModel.CreateValueModel<PathModel12>();
		}
		PathModel12 pathModel = new PathModel12();
		pathModel.Path = valueModel.Value;
		pathModel.Label = valueModel2.Value;
		pathModel.SetUInt64Manager(valueModel3.Value);
		pathModel.SetReadOnlyDictionary(valueModel4.Value);
		return ErrorsModel.CreateValueModel(pathModel);
	}
}
