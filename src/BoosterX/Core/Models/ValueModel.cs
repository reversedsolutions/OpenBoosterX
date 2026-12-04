using System;
using System.Runtime.CompilerServices;

namespace BoosterX.Core;

internal sealed class ValueModel<T> : ErrorsModel
{
	private T __value;

	public T Value
	{
		[CompilerGenerated]
		get
		{
			return __value;
		}
		[CompilerGenerated]
		set
		{
			__value = value;
		}
	}

	public ValueModel(T item)
	{
		Value = item;
		SetFlag(enabled: true);
	}

	public static implicit operator BoosterX.Core.ValueModel<T>(T item)
	{
		return new BoosterX.Core.ValueModel<T>(item);
	}

	public ErrorsModel ResolveErrorsModel(Func<T, ErrorsModel> selector)
	{
		if (Validate())
		{
			return this;
		}
		return selector(Value);
	}

	public BoosterX.Core.ValueModel<TOut> ResolveValueModel<TOut>(Func<T, BoosterX.Core.ValueModel<TOut>> selector)
	{
		if (Validate())
		{
			BoosterX.Core.ValueModel<TOut> valueModel = new BoosterX.Core.ValueModel<TOut>(default(TOut));
			valueModel.SetFlag(enabled: false);
			valueModel.Errors.AddRange(base.Errors);
			return valueModel;
		}
		return selector(Value);
	}

	public BoosterX.Core.ValueModel<TOut> ResolveValueModel2<TOut>(Func<T, TOut> selector)
	{
		if (Validate())
		{
			BoosterX.Core.ValueModel<TOut> valueModel = new BoosterX.Core.ValueModel<TOut>(default(TOut));
			valueModel.SetFlag(enabled: false);
			valueModel.Errors.AddRange(base.Errors);
			return valueModel;
		}
		return ErrorsModel.CreateValueModel(selector(Value));
	}

	public ErrorsModel GetErrorsModel()
	{
		if (GetFlag())
		{
			return ErrorsModel.GetInstance();
		}
		ErrorsModel errorsModel = ErrorsModel.Create(new MessageModel4("Error"));
		errorsModel.Errors.Clear();
		errorsModel.Errors.AddRange(base.Errors);
		return errorsModel;
	}
}
