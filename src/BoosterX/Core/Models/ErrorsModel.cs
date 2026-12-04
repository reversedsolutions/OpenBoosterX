using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal class ErrorsModel
{
	private bool _flag;

	public List<MessageModel4> Errors { get; } = new List<MessageModel4>();


	protected internal ErrorsModel()
	{
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool Validate()
	{
		return !GetFlag();
	}

	public static ErrorsModel GetInstance()
	{
		ErrorsModel errorsModel = new ErrorsModel();
		errorsModel.SetFlag(enabled: true);
		return errorsModel;
	}

	public static BoosterX.Core.ValueModel<T> CreateValueModel<T>(T item)
	{
		return new BoosterX.Core.ValueModel<T>(item);
	}

	public static ErrorsModel Create(MessageModel4 messageModel4)
	{
		ErrorsModel errorsModel = new ErrorsModel();
		errorsModel.SetFlag(enabled: false);
		errorsModel.Errors.Add(messageModel4);
		return errorsModel;
	}

	public static ErrorsModel CreateString(string value)
	{
		return Create(new MessageModel4(value));
	}

	public static BoosterX.Core.ValueModel<T> CreateValueModelMessageModel4<T>(MessageModel4 messageModel4)
	{
		BoosterX.Core.ValueModel<T> valueModel = new BoosterX.Core.ValueModel<T>(default(T));
		valueModel.SetFlag(enabled: false);
		valueModel.Errors.Add(messageModel4);
		return valueModel;
	}

	public static BoosterX.Core.ValueModel<T> CreateValueModelString<T>(string value)
	{
		return CreateValueModelMessageModel4<T>(new MessageModel4(value));
	}

	public static ErrorsModel CreateAction(Action callback, Func<Exception, MessageModel4> selector)
	{
		try
		{
			callback();
			return GetInstance();
		}
		catch (Exception ex)
		{
			return Create((selector != null) ? selector(ex) : new CustomMessageModel(ex.Message, ex));
		}
	}

	public static BoosterX.Core.ValueModel<T> ResolveValueModel<T>(Func<T> selector, Func<Exception, MessageModel4> selector2)
	{
		try
		{
			return CreateValueModel(selector());
		}
		catch (Exception ex)
		{
			return CreateValueModelMessageModel4<T>((selector2 != null) ? selector2(ex) : new CustomMessageModel(ex.Message, ex));
		}
	}

	public static ErrorsModel CreateErrorsModel(ErrorsModel[] errorsModelArray)
	{
		ErrorsModel errorsModel9 = new ErrorsModel();
		errorsModel9.SetFlag(errorsModelArray.All((ErrorsModel errorsModel8) => errorsModel8.GetFlag()));
		ErrorsModel errorsModel10 = errorsModel9;
		foreach (ErrorsModel errorsModel11 in errorsModelArray)
		{
			errorsModel10.Errors.AddRange(errorsModel11.Errors);
		}
		return errorsModel10;
	}

	public static BoosterX.Core.ValueModel<IEnumerable<T>> ResolveValueModel2<T>(IEnumerable<BoosterX.Core.ValueModel<T>> items)
	{
		List<BoosterX.Core.ValueModel<T>> source = items.ToList();
		List<MessageModel4> list = source.SelectMany((BoosterX.Core.ValueModel<T> valueModel3) => valueModel3.Errors).ToList();
		if (ByteHelper.CreateBoolean(list))
		{
			BoosterX.Core.ValueModel<IEnumerable<T>> valueModel6 = CreateValueModelMessageModel4<IEnumerable<T>>(new MessageModel4("Merged errors"));
			valueModel6.Errors.Clear();
			valueModel6.Errors.AddRange(list);
			return valueModel6;
		}
		return CreateValueModel(source.Where((BoosterX.Core.ValueModel<T> valueModel4) => valueModel4.GetFlag()).Select((BoosterX.Core.ValueModel<T> valueModel5) => valueModel5.Value));
	}

	public static BoosterX.Core.ValueModel<IEnumerable<T>> ResolveValueModel3<T>(IEnumerable<BoosterX.Core.ValueModel<T>> items)
	{
		return ResolveValueModel2(items);
	}
}
