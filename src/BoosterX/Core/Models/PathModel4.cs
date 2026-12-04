using System;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal sealed class PathModel4 : JsonTextReader, IPathModel
{
	private readonly ParentModel _parentModel;

	private string _path;

	private ParentModel _parentModel2;

	private ParentModel _parentModel3;

	public ParentModel ParentModel => _parentModel3;

	public override string Path
	{
		get
		{
			string text = base.Path;
			if (_path == null)
			{
				_path = _parentModel.Path;
			}
			if (!StringUtils.Validate(_path))
			{
				if (StringUtils.Validate(text))
				{
					return _path;
				}
				text = ((!text.ValidateString('[')) ? (_path + "." + text) : (_path + text));
			}
			return text;
		}
	}

	public PathModel4(ParentModel parentModel)
	{
		ValidationUtils.ArgumentNotNull(parentModel, "token");
		_parentModel = parentModel;
	}

	public PathModel4(ParentModel parentModel, string text)
		: this(parentModel)
	{
		_path = text;
	}

	public override bool Validate()
	{
		if (GetKind() != 0)
		{
			if (_parentModel3 == null)
			{
				return false;
			}
			if (_parentModel3 is HasValuesModel2 hasValuesModel && _parentModel2 != hasValuesModel)
			{
				return IsValidHasValuesModel2(hasValuesModel);
			}
			return IsValidParentModel(_parentModel3);
		}
		if (_parentModel3 == _parentModel)
		{
			return false;
		}
		_parentModel3 = _parentModel;
		ApplyParentModel(_parentModel3);
		return true;
	}

	private bool IsValidParentModel(ParentModel parentModel)
	{
		if (parentModel == _parentModel)
		{
			return Validate3();
		}
		ParentModel next = parentModel.Next;
		if (next != null && next != parentModel && parentModel != parentModel.Parent.Last)
		{
			_parentModel3 = next;
			ApplyParentModel(_parentModel3);
			return true;
		}
		if (parentModel.Parent == null)
		{
			return Validate3();
		}
		return IsValidHasValuesModel22(parentModel.Parent);
	}

	private new bool Validate3()
	{
		_parentModel3 = null;
		ApplyJsonToken(JsonToken.None);
		return false;
	}

	private JsonToken? ResolveJsonToken(HasValuesModel2 hasValuesModel2)
	{
		return hasValuesModel2.Type switch
		{
			BoosterX.UI.ObjectMode.Object => JsonToken.EndObject, 
			BoosterX.UI.ObjectMode.Array => JsonToken.EndArray, 
			BoosterX.UI.ObjectMode.Constructor => JsonToken.EndConstructor, 
			BoosterX.UI.ObjectMode.Property => null, 
			_ => throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("Type", hasValuesModel2.Type, "Unexpected JContainer type."), 
		};
	}

	private bool IsValidHasValuesModel2(HasValuesModel2 hasValuesModel2)
	{
		ParentModel first = hasValuesModel2.First;
		if (first == null)
		{
			return IsValidHasValuesModel22(hasValuesModel2);
		}
		ApplyParentModel(first);
		_parentModel3 = first;
		_parentModel2 = hasValuesModel2;
		return true;
	}

	private bool IsValidHasValuesModel22(HasValuesModel2 hasValuesModel2)
	{
		JsonToken? jsonToken = ResolveJsonToken(hasValuesModel2);
		if (jsonToken.HasValue)
		{
			ApplyJsonToken(jsonToken.GetValueOrDefault());
			_parentModel3 = hasValuesModel2;
			_parentModel2 = hasValuesModel2;
			return true;
		}
		return IsValidParentModel(hasValuesModel2);
	}

	private void ApplyParentModel(ParentModel parentModel)
	{
		switch (parentModel.Type)
		{
		default:
			throw ArgumentOutOfRangeExceptionHelper.CreateArgumentOutOfRangeException("Type", parentModel.Type, "Unexpected JTokenType.");
		case BoosterX.UI.ObjectMode.Object:
			ApplyJsonToken(JsonToken.StartObject);
			break;
		case BoosterX.UI.ObjectMode.Array:
			ApplyJsonToken(JsonToken.StartArray);
			break;
		case BoosterX.UI.ObjectMode.Constructor:
			ApplyJsonToken2(JsonToken.StartConstructor, ((NameModel24)parentModel).Name);
			break;
		case BoosterX.UI.ObjectMode.Property:
			ApplyJsonToken2(JsonToken.PropertyName, ((NameModel4)parentModel).Name);
			break;
		case BoosterX.UI.ObjectMode.Comment:
			ApplyJsonToken2(JsonToken.Comment, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Integer:
			ApplyJsonToken2(JsonToken.Integer, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Float:
			ApplyJsonToken2(JsonToken.Float, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.String:
			ApplyJsonToken2(JsonToken.String, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Boolean:
			ApplyJsonToken2(JsonToken.Boolean, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Null:
			ApplyJsonToken2(JsonToken.Null, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Undefined:
			ApplyJsonToken2(JsonToken.Undefined, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Date:
		{
			object obj = ((HasValuesModel)parentModel).Value;
			if (obj is DateTime timestamp)
			{
				obj = DateTimeExtensions2.ResolveDateTime(timestamp, GetJsonTextReaderKind2());
			}
			ApplyJsonToken2(JsonToken.Date, obj);
			break;
		}
		case BoosterX.UI.ObjectMode.Raw:
			ApplyJsonToken2(JsonToken.Raw, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Bytes:
			ApplyJsonToken2(JsonToken.Bytes, ((HasValuesModel)parentModel).Value);
			break;
		case BoosterX.UI.ObjectMode.Guid:
			ApplyJsonToken2(JsonToken.String, FormatText(((HasValuesModel)parentModel).Value));
			break;
		case BoosterX.UI.ObjectMode.Uri:
		{
			object value = ((HasValuesModel)parentModel).Value;
			ApplyJsonToken2(JsonToken.String, (value is Uri uri) ? uri.OriginalString : FormatText(value));
			break;
		}
		case BoosterX.UI.ObjectMode.TimeSpan:
			ApplyJsonToken2(JsonToken.String, FormatText(((HasValuesModel)parentModel).Value));
			break;
		}
	}

	private string FormatText(object value)
	{
		return value?.ToString();
	}

	bool IPathModel.Validate2()
	{
		if (GetKind() == Kind.Start)
		{
			return false;
		}
		return ((IPathModel)_parentModel3)?.Validate2() ?? false;
	}

	int IPathModel.CalculateValue2()
	{
		if (GetKind() == Kind.Start)
		{
			return 0;
		}
		return ((IPathModel)_parentModel3)?.CalculateValue2() ?? 0;
	}

	int IPathModel.CalculateValue3()
	{
		if (GetKind() == Kind.Start)
		{
			return 0;
		}
		return ((IPathModel)_parentModel3)?.CalculateValue3() ?? 0;
	}
}
