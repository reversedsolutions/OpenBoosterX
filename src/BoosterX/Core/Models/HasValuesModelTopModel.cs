using System;
using System.Globalization;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class HasValuesModelTopModel : TopModel
{
	private HasValuesModel2 _hasValuesModel2;

	private HasValuesModel2 _hasValuesModel22;

	private HasValuesModel _hasValuesModel;

	private ParentModel _parentModel;

	public HasValuesModelTopModel(HasValuesModel2 hasValuesModel2)
	{
		ValidationUtils.ArgumentNotNull(hasValuesModel2, "container");
		_hasValuesModel2 = hasValuesModel2;
		_hasValuesModel22 = hasValuesModel2;
	}

	public HasValuesModelTopModel()
	{
	}

	internal override Task ApplyJsonTextReaderAsync(JsonTextReader jsonTextReader, bool flag, bool flag2, bool flag3, CancellationToken cancellationToken)
	{
		if (jsonTextReader is PathModel4)
		{
			ApplyJsonTextReader(jsonTextReader, flag, flag2, flag3);
			return BooleanExtensions._task;
		}
		return ApplyJsonTextReaderAsync3(jsonTextReader, cancellationToken);
	}

	public ParentModel GetParentModel()
	{
		return _parentModel;
	}

	public ParentModel GetParentModel2()
	{
		if (_hasValuesModel2 != null)
		{
			return _hasValuesModel2;
		}
		return _hasValuesModel;
	}

	public override void RunAction15()
	{
	}

	public override void RunAction14()
	{
		base.RunAction14();
	}

	public override void RunAction10()
	{
		base.RunAction10();
		ApplyHasValuesModel2(new JObject());
	}

	private void ApplyHasValuesModel2(HasValuesModel2 hasValuesModel2)
	{
		if (_hasValuesModel22 == null)
		{
			_hasValuesModel2 = hasValuesModel2;
		}
		else
		{
			_hasValuesModel22.ApplyParentModel5(hasValuesModel2);
		}
		_hasValuesModel22 = hasValuesModel2;
		_parentModel = hasValuesModel2;
	}

	private new void RunAction22()
	{
		_parentModel = _hasValuesModel22;
		_hasValuesModel22 = _hasValuesModel22.Parent;
		if (_hasValuesModel22 != null && _hasValuesModel22.Type == BoosterX.UI.ObjectMode.Property)
		{
			_hasValuesModel22 = _hasValuesModel22.Parent;
		}
	}

	public override void RunAction5()
	{
		base.RunAction5();
		ApplyHasValuesModel2(new JArray());
	}

	public override void RunAction7(string value)
	{
		base.RunAction7(value);
		ApplyHasValuesModel2(new NameModel24(value));
	}

	protected internal override void ApplyJsonToken(JsonToken jsonToken)
	{
		RunAction22();
	}

	public override void RemoveEntry(string value)
	{
		(_hasValuesModel22 as JObject)?.Remove(value);
		ApplyHasValuesModel2(new NameModel4(value));
		base.RemoveEntry(value);
	}

	private void RunAction23(object value, BoosterX.UI.ObjectMode objectMode, JsonToken jsonToken)
	{
		ApplyHasValuesModel(new HasValuesModel(value, objectMode), jsonToken);
	}

	internal void ApplyHasValuesModel(HasValuesModel hasValuesModel, JsonToken jsonToken)
	{
		if (_hasValuesModel22 != null)
		{
			if (_hasValuesModel22.Validate4(hasValuesModel))
			{
				_parentModel = _hasValuesModel22.Last;
				if (_hasValuesModel22.Type == BoosterX.UI.ObjectMode.Property)
				{
					_hasValuesModel22 = _hasValuesModel22.Parent;
				}
			}
		}
		else
		{
			_hasValuesModel = hasValuesModel ?? HasValuesModel.GetInstance();
			_parentModel = _hasValuesModel;
		}
	}

	public override void ApplyDateTime(object value)
	{
		if (value is BigInteger)
		{
			ApplyJsonToken7(JsonToken.Integer);
			RunAction23(value, BoosterX.UI.ObjectMode.Integer, JsonToken.Integer);
		}
		else
		{
			base.ApplyDateTime(value);
		}
	}

	public override void RunAction2()
	{
		base.RunAction2();
		ApplyHasValuesModel(HasValuesModel.GetInstance(), JsonToken.Null);
	}

	public override void RunAction()
	{
		base.RunAction();
		ApplyHasValuesModel(HasValuesModel.GetInstance2(), JsonToken.Undefined);
	}

	public override void RunAction13(string value)
	{
		base.RunAction13(value);
		ApplyHasValuesModel(new CustomHasValuesModel(value), JsonToken.Raw);
	}

	public override void RunAction4(string value)
	{
		base.RunAction4(value);
		ApplyHasValuesModel(HasValuesModel.Create9(value), JsonToken.Comment);
	}

	public override void ApplyDateTime(string value)
	{
		if (value == null)
		{
			RunAction2();
			return;
		}
		base.ApplyDateTime(value);
		ApplyHasValuesModel(new HasValuesModel(value), JsonToken.String);
	}

	public override void ApplyDateTime(int value)
	{
		base.ApplyDateTime(value);
		RunAction23(value, BoosterX.UI.ObjectMode.Integer, JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(uint value)
	{
		base.ApplyDateTime(value);
		RunAction23(value, BoosterX.UI.ObjectMode.Integer, JsonToken.Integer);
	}

	public override void ApplyDateTime(long value)
	{
		base.ApplyDateTime(value);
		ApplyHasValuesModel(new HasValuesModel(value), JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(ulong value)
	{
		base.ApplyDateTime(value);
		ApplyHasValuesModel(new HasValuesModel(value), JsonToken.Integer);
	}

	public override void ApplyDateTime(float value)
	{
		base.ApplyDateTime(value);
		ApplyHasValuesModel(new HasValuesModel(value), JsonToken.Float);
	}

	public override void ApplyDateTime(double value)
	{
		base.ApplyDateTime(value);
		ApplyHasValuesModel(new HasValuesModel(value), JsonToken.Float);
	}

	public override void ApplyDateTime(bool enabled)
	{
		base.ApplyDateTime(enabled);
		ApplyHasValuesModel(new HasValuesModel(enabled), JsonToken.Boolean);
	}

	public override void ApplyDateTime(short value)
	{
		base.ApplyDateTime(value);
		RunAction23(value, BoosterX.UI.ObjectMode.Integer, JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(ushort value)
	{
		base.ApplyDateTime(value);
		RunAction23(value, BoosterX.UI.ObjectMode.Integer, JsonToken.Integer);
	}

	public override void ApplyDateTime(char ch)
	{
		base.ApplyDateTime(ch);
		string value = ch.ToString(CultureInfo.InvariantCulture);
		ApplyHasValuesModel(new HasValuesModel(value), JsonToken.String);
	}

	public override void ApplyDateTime(byte data)
	{
		base.ApplyDateTime(data);
		RunAction23(data, BoosterX.UI.ObjectMode.Integer, JsonToken.Integer);
	}

	[CLSCompliant(false)]
	public override void ApplyDateTime(sbyte data)
	{
		base.ApplyDateTime(data);
		RunAction23(data, BoosterX.UI.ObjectMode.Integer, JsonToken.Integer);
	}

	public override void ApplyDateTime(decimal value)
	{
		base.ApplyDateTime(value);
		ApplyHasValuesModel(new HasValuesModel(value), JsonToken.Float);
	}

	public override void ApplyDateTime(DateTime timestamp)
	{
		base.ApplyDateTime(timestamp);
		timestamp = DateTimeExtensions2.ResolveDateTime(timestamp, GetJsonTextReaderKind2());
		ApplyHasValuesModel(new HasValuesModel(timestamp), JsonToken.Date);
	}

	public override void ApplyDateTime(DateTimeOffset timestamp)
	{
		base.ApplyDateTime(timestamp);
		ApplyHasValuesModel(new HasValuesModel(timestamp), JsonToken.Date);
	}

	public override void ApplyDateTime(byte[] bytes)
	{
		base.ApplyDateTime(bytes);
		ApplyHasValuesModel(new HasValuesModel(bytes, BoosterX.UI.ObjectMode.Bytes), JsonToken.Bytes);
	}

	public override void ApplyDateTime(TimeSpan timeout)
	{
		base.ApplyDateTime(timeout);
		ApplyHasValuesModel(new HasValuesModel(timeout), JsonToken.String);
	}

	public override void ApplyDateTime(Guid id)
	{
		base.ApplyDateTime(id);
		ApplyHasValuesModel(new HasValuesModel(id), JsonToken.String);
	}

	public override void ApplyDateTime(Uri uri)
	{
		base.ApplyDateTime(uri);
		ApplyHasValuesModel(new HasValuesModel(uri), JsonToken.String);
	}

	internal override void ApplyJsonTextReader(JsonTextReader jsonTextReader, bool flag, bool flag2, bool flag3)
	{
		PathModel4 pathModel = jsonTextReader as PathModel4;
		if (pathModel != null && flag && flag2 && flag3)
		{
			if (pathModel.GetJsonToken() == JsonToken.None && !pathModel.Validate())
			{
				return;
			}
			ParentModel parentModel = pathModel.ParentModel.CreateParentModel(null);
			if (_hasValuesModel22 != null)
			{
				_hasValuesModel22.RunAction5(parentModel);
				_parentModel = _hasValuesModel22.Last;
				if (_hasValuesModel22.Type == BoosterX.UI.ObjectMode.Property)
				{
					_hasValuesModel22 = _hasValuesModel22.Parent;
					ApplyJsonToken7(JsonToken.Null);
				}
			}
			else
			{
				_parentModel = parentModel;
				if (_hasValuesModel2 == null && _hasValuesModel == null)
				{
					_hasValuesModel2 = parentModel as HasValuesModel2;
					_hasValuesModel = parentModel as HasValuesModel;
				}
			}
			pathModel.RunAction5();
		}
		else
		{
			base.ApplyJsonTextReader(jsonTextReader, flag, flag2, flag3);
		}
	}
}
