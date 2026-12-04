using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal static class ParentModelExtensions
{
	public static bool CreateBoolean(this ParentModel parentModel, TitleModel5 titleModel5)
	{
		bool isEnabled = true;
		parentModel.CleanupResources(titleModel5, delegate
		{
			isEnabled = false;
		});
		return isEnabled;
	}

	public static bool TryGetValue(this ParentModel parentModel, TitleModel5 titleModel5, out IList<string> items)
	{
		IList<string> list = new List<string>();
		parentModel.CleanupResources(titleModel5, delegate(object value2, PathModel7 pathModel72P1)
		{
			list.Add(pathModel72P1.Message);
		});
		items = list;
		return items.Count == 0;
	}

	public static void ApplyParentModel(this ParentModel parentModel, TitleModel5 titleModel5)
	{
		parentModel.CleanupResources(titleModel5, null);
	}

	public static void CleanupResources(this ParentModel parentModel, TitleModel5 titleModel5, PathModelEventHandler pathModelEventHandler)
	{
		ValidationUtils.ArgumentNotNull(parentModel, "source");
		ValidationUtils.ArgumentNotNull(titleModel5, "schema");
		PathModel pathModel = new PathModel(parentModel.CreateJsonTextReader());
		try
		{
			pathModel.ApplyTitleModel5(titleModel5);
			if (pathModelEventHandler != null)
			{
				pathModel.Subscribe(pathModelEventHandler);
			}
			while (pathModel.Validate())
			{
			}
		}
		finally
		{
			((IDisposable)pathModel).Dispose();
		}
	}
}
