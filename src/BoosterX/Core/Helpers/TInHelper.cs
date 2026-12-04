using System;

namespace BoosterX.Core;

internal static class TInHelper
{
	public static BoosterX.Core.ValueModel<TOut> ResolveValueModel<TIn, TOut>(this BoosterX.Core.ValueModel<TIn> valueModel, Func<TIn, TOut> selector)
	{
		return valueModel.ResolveValueModel2(selector);
	}

	public static BoosterX.Core.ValueModel<T> CreateValueModel<T>(this ErrorsModel errorsModel)
	{
		BoosterX.Core.ValueModel<T> valueModel = new BoosterX.Core.ValueModel<T>(default(T));
		valueModel.SetFlag(errorsModel.GetFlag());
		valueModel.Errors.AddRange(errorsModel.Errors);
		return valueModel;
	}
}
