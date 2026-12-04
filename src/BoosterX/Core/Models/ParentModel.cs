using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Numerics;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;

namespace BoosterX.Core;

internal abstract class ParentModel : IEnumerable<ParentModel>, IEnumerable, IDynamicMetaObjectProvider, BoosterX.Core.ItemModel<ParentModel>, ICloneable, IPathModel
{
	private sealed class SubEntry
	{
		internal readonly int _count;

		internal readonly int _count2;

		public SubEntry(int value, int count)
		{
			_count = value;
			_count2 = count;
		}
	}

	private static ParentModelHandler8 _parentModelHandler8;

	private HasValuesModel2 _parent;

	private object _state;

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray = new BoosterX.UI.ObjectMode[6]
	{
		BoosterX.UI.ObjectMode.Integer,
		BoosterX.UI.ObjectMode.Float,
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.Boolean
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray2 = new BoosterX.UI.ObjectMode[6]
	{
		BoosterX.UI.ObjectMode.Integer,
		BoosterX.UI.ObjectMode.Float,
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.Boolean
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray3 = new BoosterX.UI.ObjectMode[7]
	{
		BoosterX.UI.ObjectMode.Integer,
		BoosterX.UI.ObjectMode.Float,
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.Boolean,
		BoosterX.UI.ObjectMode.Bytes
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray4 = new BoosterX.UI.ObjectMode[11]
	{
		BoosterX.UI.ObjectMode.Date,
		BoosterX.UI.ObjectMode.Integer,
		BoosterX.UI.ObjectMode.Float,
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.Boolean,
		BoosterX.UI.ObjectMode.Bytes,
		BoosterX.UI.ObjectMode.Guid,
		BoosterX.UI.ObjectMode.TimeSpan,
		BoosterX.UI.ObjectMode.Uri
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray5 = new BoosterX.UI.ObjectMode[5]
	{
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.Guid,
		BoosterX.UI.ObjectMode.Bytes
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray6 = new BoosterX.UI.ObjectMode[4]
	{
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.TimeSpan
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray7 = new BoosterX.UI.ObjectMode[4]
	{
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.Uri
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray8 = new BoosterX.UI.ObjectMode[5]
	{
		BoosterX.UI.ObjectMode.Integer,
		BoosterX.UI.ObjectMode.Float,
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray9 = new BoosterX.UI.ObjectMode[4]
	{
		BoosterX.UI.ObjectMode.Date,
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw
	};

	private static readonly BoosterX.UI.ObjectMode[] _objectModeArray10 = new BoosterX.UI.ObjectMode[5]
	{
		BoosterX.UI.ObjectMode.Bytes,
		BoosterX.UI.ObjectMode.String,
		BoosterX.UI.ObjectMode.Comment,
		BoosterX.UI.ObjectMode.Raw,
		BoosterX.UI.ObjectMode.Integer
	};

	public HasValuesModel2 Parent
	{
		[DebuggerStepThrough]
		get
		{
			return _parent;
		}
		internal set
		{
			_parent = value;
		}
	}

	public ParentModel Root
	{
		get
		{
			HasValuesModel2 parent = Parent;
			if (parent == null)
			{
				return this;
			}
			while (parent.Parent != null)
			{
				parent = parent.Parent;
			}
			return parent;
		}
	}

	public abstract BoosterX.UI.ObjectMode Type { get; }

	public abstract bool HasValues { get; }

	public ParentModel Next { get; internal set; }

	public ParentModel Previous { get; internal set; }

	public string Path
	{
		get
		{
			if (Parent == null)
			{
				return string.Empty;
			}
			List<ObjectModeData> list = new List<ObjectModeData>();
			ParentModel parentModel = null;
			for (ParentModel parentModel2 = this; parentModel2 != null; parentModel2 = parentModel2.Parent)
			{
				switch (parentModel2.Type)
				{
				case BoosterX.UI.ObjectMode.Property:
				{
					NameModel4 nameModel = (NameModel4)parentModel2;
					list.Add(new ObjectModeData(ObjectMode.Object)
					{
						_text = nameModel.Name
					});
					break;
				}
				case BoosterX.UI.ObjectMode.Array:
				case BoosterX.UI.ObjectMode.Constructor:
					if (parentModel != null)
					{
						int count = ((IList<ParentModel>)parentModel2).IndexOf(parentModel);
						list.Add(new ObjectModeData(ObjectMode.Array)
						{
							_count = count
						});
					}
					break;
				}
				parentModel = parentModel2;
			}
			list.RunAction();
			return ObjectModeData.FormatText(list, null);
		}
	}

	public virtual ParentModel this[object key]
	{
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatText(CultureInfo.InvariantCulture, GetType()));
		}
		set
		{
			throw new InvalidOperationException("Cannot set child value on {0}.".FormatText(CultureInfo.InvariantCulture, GetType()));
		}
	}

	public virtual ParentModel First
	{
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatText(CultureInfo.InvariantCulture, GetType()));
		}
	}

	public virtual ParentModel Last
	{
		get
		{
			throw new InvalidOperationException("Cannot access child value on {0}.".FormatText(CultureInfo.InvariantCulture, GetType()));
		}
	}

	BoosterX.Core.ItemModel<ParentModel> BoosterX.Core.ItemModel<ParentModel>.this[object key] => this[key];

	internal ParentModel()
	{
	}

	public virtual Task ApplyTopModelAsync(TopModel topModel, CancellationToken cancellationToken, params JsonConverter3[] jsonConverter3Array)
	{
		throw new NotImplementedException();
	}

	public Task ApplyTopModelAsyncTopModel(TopModel topModel, JsonConverter3[] jsonConverter3Array)
	{
		return ApplyTopModelAsync(topModel, default(CancellationToken), jsonConverter3Array);
	}

	[SuppressMessage("Trimming", "IL2026", Name5 = "WriteToAsync without converters is safe.")]
	[SuppressMessage("AOT", "IL3050", Name5 = "WriteToAsync without converters is safe.")]
	public Task ApplyTopModelAsync2(TopModel topModel, CancellationToken cancellationToken)
	{
		return ApplyTopModelAsync(topModel, default(CancellationToken), CollectionHelper.GetValue<JsonConverter3>());
	}

	[SuppressMessage("Trimming", "IL2026", Name5 = "WriteToAsync without converters is safe.")]
	[SuppressMessage("AOT", "IL3050", Name5 = "WriteToAsync without converters is safe.")]
	public Task ApplyTopModelAsync3(TopModel topModel)
	{
		return ApplyTopModelAsync(topModel, default(CancellationToken), CollectionHelper.GetValue<JsonConverter3>());
	}

	public static Task<ParentModel> ResolveParentModelAsync(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		return ResolveParentModelAsyncJsonTextReader(jsonTextReader, null, cancellationToken);
	}

	public static async Task<ParentModel> ResolveParentModelAsyncJsonTextReader(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		if (jsonTextReader.GetJsonToken() == JsonToken.None && !(await ((boosterXOptionKindManager == null || boosterXOptionKindManager.GetBoosterXOptionKind20() != 0) ? jsonTextReader.IsValidCancellationTokenAsync(cancellationToken) : jsonTextReader.IsValidCancellationTokenAsyncCancellationToken(cancellationToken)).ConfigureAwait(continueOnCapturedContext: false)))
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JToken from JsonReader.");
		}
		IPathModel pathModel = jsonTextReader as IPathModel;
		switch (jsonTextReader.GetJsonToken())
		{
		case JsonToken.StartObject:
			return await JObject.ResolveJObjectAsyncJsonTextReader(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		case JsonToken.StartArray:
			return await JArray.ResolveJArrayAsyncJsonTextReader(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		case JsonToken.StartConstructor:
			return await NameModel24.ResolveNameModel24AsyncJsonTextReader(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		case JsonToken.PropertyName:
			return await NameModel4.ResolveNameModel4AsyncJsonTextReader(jsonTextReader, boosterXOptionKindManager, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		case JsonToken.Comment:
		{
			HasValuesModel hasValuesModel2 = HasValuesModel.Create9(jsonTextReader.Value?.ToString());
			hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return hasValuesModel2;
		}
		case JsonToken.Null:
		{
			HasValuesModel instance2 = HasValuesModel.GetInstance();
			instance2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return instance2;
		}
		case JsonToken.Undefined:
		{
			HasValuesModel instance = HasValuesModel.GetInstance2();
			instance.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return instance;
		}
		default:
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JToken from JsonReader. Unexpected token: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Date:
		case JsonToken.Bytes:
		{
			HasValuesModel hasValuesModel = new HasValuesModel(jsonTextReader.Value);
			hasValuesModel.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return hasValuesModel;
		}
		}
	}

	public static Task<ParentModel> ResolveParentModelAsync2(JsonTextReader jsonTextReader, CancellationToken cancellationToken)
	{
		return ResolveParentModelAsync3(jsonTextReader, null, cancellationToken);
	}

	public static Task<ParentModel> ResolveParentModelAsync3(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager, CancellationToken cancellationToken)
	{
		return ResolveParentModelAsyncJsonTextReader(jsonTextReader, boosterXOptionKindManager, cancellationToken);
	}

	public static ParentModelHandler8 CreateParentModelHandler8()
	{
		if (_parentModelHandler8 == null)
		{
			_parentModelHandler8 = new ParentModelHandler8();
		}
		return _parentModelHandler8;
	}

	internal abstract ParentModel CreateParentModel(CoreItem3 coreItem3);

	internal abstract bool IsValidParentModel(ParentModel parentModel);

	public static bool IsValidParentModel4(ParentModel parentModel, ParentModel parentModel2)
	{
		if (parentModel != parentModel2)
		{
			if (parentModel != null && parentModel2 != null)
			{
				return parentModel.IsValidParentModel(parentModel2);
			}
			return false;
		}
		return true;
	}

	public void RunAction6(object value)
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		int num = _parent.CalculateValue(this);
		_parent.ValidateInt32(num + 1, value, flag2: false, flag3: true);
	}

	public void RunAction7(object value)
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		int value2 = _parent.CalculateValue(this);
		_parent.ValidateInt32(value2, value, flag2: false, flag3: true);
	}

	public IEnumerable<ParentModel> GetParentModel3()
	{
		return CreateParentModelBoolean(enabled: false);
	}

	public IEnumerable<ParentModel> GetParentModel4()
	{
		return CreateParentModelBoolean(enabled: true);
	}

	internal IEnumerable<ParentModel> CreateParentModelBoolean(bool enabled)
	{
		for (ParentModel parentModel = (enabled ? this : Parent); parentModel != null; parentModel = parentModel.Parent)
		{
			yield return parentModel;
		}
	}

	public IEnumerable<ParentModel> CreateParentModel3()
	{
		if (Parent != null)
		{
			for (ParentModel next = Next; next != null; next = next.Next)
			{
				yield return next;
			}
		}
	}

	public IEnumerable<ParentModel> CreateParentModel4()
	{
		if (Parent != null)
		{
			ParentModel parentModel = Parent.First;
			while (parentModel != this && parentModel != null)
			{
				yield return parentModel;
				parentModel = parentModel.Next;
			}
		}
	}

	public virtual T Compute<T>(object value)
	{
		ParentModel parentModel = this[value];
		if (parentModel != null)
		{
			return parentModel.Value3<ParentModel, T>();
		}
		return default(T);
	}

	public virtual BoosterX.Core.ItemRecord<ParentModel> CreateItemRecord()
	{
		return BoosterX.Core.ItemRecord<ParentModel>.ItemRecord2;
	}

	public BoosterX.Core.ItemRecord<T> CreateItemRecord2<T>() where T : ParentModel
	{
		return new BoosterX.Core.ItemRecord<T>(CreateItemRecord().OfType<T>());
	}

	public virtual IEnumerable<T> Compute2<T>()
	{
		throw new InvalidOperationException("Cannot access child value on {0}.".FormatText(CultureInfo.InvariantCulture, GetType()));
	}

	public void RunAction8()
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		_parent.IsValidParentModel2(this);
	}

	public void ApplyParentModel3(ParentModel parentModel)
	{
		if (_parent == null)
		{
			throw new InvalidOperationException("The parent is missing.");
		}
		_parent.ApplyParentModel2(this, parentModel);
	}

	[SuppressMessage("Trimming", "IL2026", Name5 = "WriteTo without converters is safe.")]
	[SuppressMessage("AOT", "IL3050", Name5 = "WriteTo without converters is safe.")]
	public void ApplyTopModel2(TopModel topModel)
	{
		ApplyTopModel(topModel, CollectionHelper.GetValue<JsonConverter3>());
	}

	public abstract void ApplyTopModel(TopModel topModel, params JsonConverter3[] jsonConverter3Array);

	public override string ToString()
	{
		return FormatText((JsonSerializerResult3)1);
	}

	public string FormatText(JsonSerializerResult3 jsonSerializerResult3)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			TextWriterTopModel textWriterTopModel = new TextWriterTopModel(stringWriter);
			textWriterTopModel.ApplyJsonSerializerResult3(jsonSerializerResult3);
			ApplyTopModel2(textWriterTopModel);
			return stringWriter.ToString();
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
	}

	public string FormatTextJsonSerializerResult3(JsonSerializerResult3 jsonSerializerResult3, JsonConverter3[] jsonConverter3Array)
	{
		StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
		try
		{
			TextWriterTopModel textWriterTopModel = new TextWriterTopModel(stringWriter);
			textWriterTopModel.ApplyJsonSerializerResult3(jsonSerializerResult3);
			ApplyTopModel(textWriterTopModel, jsonConverter3Array);
			return stringWriter.ToString();
		}
		finally
		{
			((IDisposable)stringWriter).Dispose();
		}
	}

	private static HasValuesModel ResolveHasValuesModel(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			throw new ArgumentNullException("value");
		}
		if (parentModel is NameModel4 nameModel)
		{
			parentModel = nameModel.Value;
		}
		return parentModel as HasValuesModel;
	}

	private static string FormatTextParentModel(ParentModel parentModel)
	{
		ValidationUtils.ArgumentNotNull(parentModel, "token");
		if (parentModel is NameModel4 nameModel)
		{
			parentModel = nameModel.Value;
		}
		return parentModel.Type.ToString();
	}

	private static bool IsValidParentModel5(ParentModel parentModel, BoosterX.UI.ObjectMode[] objectModeArray, bool flag2)
	{
		if (Array.IndexOf(objectModeArray, parentModel.Type) == -1)
		{
			if (flag2)
			{
				if (parentModel.Type != BoosterX.UI.ObjectMode.Null)
				{
					return parentModel.Type == BoosterX.UI.ObjectMode.Undefined;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	public static explicit operator bool(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return Convert.ToBoolean((int)bigInteger);
			}
			return Convert.ToBoolean(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Boolean.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator DateTimeOffset(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray9, flag2: false))
		{
			object value = hasValuesModel.Value;
			if (value is DateTimeOffset)
			{
				return (DateTimeOffset)value;
			}
			if (hasValuesModel.Value is string input)
			{
				return DateTimeOffset.Parse(input, CultureInfo.InvariantCulture);
			}
			return new DateTimeOffset(Convert.ToDateTime(hasValuesModel.Value, CultureInfo.InvariantCulture));
		}
		throw new ArgumentException("Can not convert {0} to DateTimeOffset.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator bool?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return Convert.ToBoolean((int)bigInteger);
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToBoolean(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Boolean.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator long(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (long)bigInteger;
			}
			return Convert.ToInt64(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Int64.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator DateTime?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray9, flag2: true))
		{
			if (hasValuesModel.Value is DateTimeOffset dateTimeOffset)
			{
				return dateTimeOffset.DateTime;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToDateTime(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to DateTime.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator DateTimeOffset?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray9, flag2: true))
		{
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			object value = hasValuesModel.Value;
			if (value is DateTimeOffset)
			{
				return (DateTimeOffset)value;
			}
			if (hasValuesModel.Value is string input)
			{
				return DateTimeOffset.Parse(input, CultureInfo.InvariantCulture);
			}
			return new DateTimeOffset(Convert.ToDateTime(hasValuesModel.Value, CultureInfo.InvariantCulture));
		}
		throw new ArgumentException("Can not convert {0} to DateTimeOffset.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator decimal?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (decimal)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToDecimal(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Decimal.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator double?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (double)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToDouble(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Double.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator char?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray8, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (char)(ushort)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToChar(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Char.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator int(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (int)bigInteger;
			}
			return Convert.ToInt32(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Int32.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator short(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (short)bigInteger;
			}
			return Convert.ToInt16(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Int16.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator ushort(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (ushort)bigInteger;
			}
			return Convert.ToUInt16(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to UInt16.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator char(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray8, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (char)(ushort)bigInteger;
			}
			return Convert.ToChar(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Char.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator byte(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (byte)bigInteger;
			}
			return Convert.ToByte(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Byte.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator sbyte(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (sbyte)bigInteger;
			}
			return Convert.ToSByte(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to SByte.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator int?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (int)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToInt32(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Int32.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator short?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (short)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToInt16(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Int16.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator ushort?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (ushort)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToUInt16(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to UInt16.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator byte?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (byte)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToByte(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Byte.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator sbyte?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (sbyte)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToSByte(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to SByte.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator DateTime(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray9, flag2: false))
		{
			if (hasValuesModel.Value is DateTimeOffset dateTimeOffset)
			{
				return dateTimeOffset.DateTime;
			}
			return Convert.ToDateTime(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to DateTime.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator long?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (long)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToInt64(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Int64.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator float?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (float)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToSingle(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Single.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator decimal(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (decimal)bigInteger;
			}
			return Convert.ToDecimal(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Decimal.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator uint?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (uint)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToUInt32(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to UInt32.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator ulong?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: true))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (ulong)bigInteger;
			}
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return Convert.ToUInt64(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to UInt64.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator double(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (double)bigInteger;
			}
			return Convert.ToDouble(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Double.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator float(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (float)bigInteger;
			}
			return Convert.ToSingle(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to Single.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator string(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray4, flag2: true))
		{
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			if (hasValuesModel.Value is byte[] inArray)
			{
				return Convert.ToBase64String(inArray);
			}
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return bigInteger.ToString(CultureInfo.InvariantCulture);
			}
			return Convert.ToString(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to String.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator uint(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (uint)bigInteger;
			}
			return Convert.ToUInt32(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to UInt32.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	[CLSCompliant(false)]
	public static explicit operator ulong(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray2, flag2: false))
		{
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return (ulong)bigInteger;
			}
			return Convert.ToUInt64(hasValuesModel.Value, CultureInfo.InvariantCulture);
		}
		throw new ArgumentException("Can not convert {0} to UInt64.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator byte[](ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray10, flag2: false))
		{
			if (hasValuesModel.Value is string)
			{
				return Convert.FromBase64String(Convert.ToString(hasValuesModel.Value, CultureInfo.InvariantCulture));
			}
			if (hasValuesModel.Value is BigInteger bigInteger)
			{
				return bigInteger.ToByteArray();
			}
			if (!(hasValuesModel.Value is byte[] result))
			{
				throw new ArgumentException("Can not convert {0} to byte array.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
			}
			return result;
		}
		throw new ArgumentException("Can not convert {0} to byte array.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator Guid(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray5, flag2: false))
		{
			if (hasValuesModel.Value is byte[] b)
			{
				return new Guid(b);
			}
			object value = hasValuesModel.Value;
			if (value is Guid)
			{
				return (Guid)value;
			}
			return new Guid(Convert.ToString(hasValuesModel.Value, CultureInfo.InvariantCulture));
		}
		throw new ArgumentException("Can not convert {0} to Guid.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator Guid?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray5, flag2: true))
		{
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			if (hasValuesModel.Value is byte[] b)
			{
				return new Guid(b);
			}
			return (!(hasValuesModel.Value is Guid guid)) ? new Guid(Convert.ToString(hasValuesModel.Value, CultureInfo.InvariantCulture)) : guid;
		}
		throw new ArgumentException("Can not convert {0} to Guid.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator TimeSpan(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray6, flag2: false))
		{
			object value = hasValuesModel.Value;
			if (value is TimeSpan)
			{
				return (TimeSpan)value;
			}
			return JToken.ResolveTimeSpan(Convert.ToString(hasValuesModel.Value, CultureInfo.InvariantCulture));
		}
		throw new ArgumentException("Can not convert {0} to TimeSpan.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator TimeSpan?(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray6, flag2: true))
		{
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return (!(hasValuesModel.Value is TimeSpan timeSpan)) ? JToken.ResolveTimeSpan(Convert.ToString(hasValuesModel.Value, CultureInfo.InvariantCulture)) : timeSpan;
		}
		throw new ArgumentException("Can not convert {0} to TimeSpan.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static explicit operator Uri(ParentModel parentModel)
	{
		if (parentModel == null)
		{
			return null;
		}
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray7, flag2: true))
		{
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			if (!(hasValuesModel.Value is Uri result))
			{
				return new Uri(Convert.ToString(hasValuesModel.Value, CultureInfo.InvariantCulture));
			}
			return result;
		}
		throw new ArgumentException("Can not convert {0} to Uri.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	private static BigInteger ResolveBigInteger(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel == null || !IsValidParentModel5(hasValuesModel, _objectModeArray3, flag2: false))
		{
			throw new ArgumentException("Can not convert {0} to BigInteger.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
		}
		return JToken.ResolveBigInteger(hasValuesModel.Value);
	}

	private static BigInteger? ResolveBigIntegerParentModel(ParentModel parentModel)
	{
		HasValuesModel hasValuesModel = ResolveHasValuesModel(parentModel);
		if (hasValuesModel != null && IsValidParentModel5(hasValuesModel, _objectModeArray3, flag2: true))
		{
			if (hasValuesModel.Value == null)
			{
				return null;
			}
			return JToken.ResolveBigInteger(hasValuesModel.Value);
		}
		throw new ArgumentException("Can not convert {0} to BigInteger.".FormatText(CultureInfo.InvariantCulture, FormatTextParentModel(parentModel)));
	}

	public static implicit operator ParentModel(bool enabled)
	{
		return new HasValuesModel(enabled);
	}

	public static implicit operator ParentModel(DateTimeOffset timestamp)
	{
		return new HasValuesModel(timestamp);
	}

	public static implicit operator ParentModel(byte data)
	{
		return new HasValuesModel(data);
	}

	public static implicit operator ParentModel(byte? data)
	{
		return new HasValuesModel(data);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(sbyte data)
	{
		return new HasValuesModel(data);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(sbyte? data)
	{
		return new HasValuesModel(data);
	}

	public static implicit operator ParentModel(bool? enabled)
	{
		return new HasValuesModel(enabled);
	}

	public static implicit operator ParentModel(long value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(DateTime? timestamp)
	{
		return new HasValuesModel(timestamp);
	}

	public static implicit operator ParentModel(DateTimeOffset? timestamp)
	{
		return new HasValuesModel(timestamp);
	}

	public static implicit operator ParentModel(decimal? value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(double? value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(short value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(ushort value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(int value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(int? value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(DateTime timestamp)
	{
		return new HasValuesModel(timestamp);
	}

	public static implicit operator ParentModel(long? value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(float? value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(decimal value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(short? value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(ushort? value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(uint? value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(ulong? value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(double value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(float value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(string value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(uint value)
	{
		return new HasValuesModel(value);
	}

	[CLSCompliant(false)]
	public static implicit operator ParentModel(ulong value)
	{
		return new HasValuesModel(value);
	}

	public static implicit operator ParentModel(byte[] bytes)
	{
		return new HasValuesModel(bytes);
	}

	public static implicit operator ParentModel(Uri uri)
	{
		return new HasValuesModel(uri);
	}

	public static implicit operator ParentModel(TimeSpan timeout)
	{
		return new HasValuesModel(timeout);
	}

	public static implicit operator ParentModel(TimeSpan? timeout)
	{
		return new HasValuesModel(timeout);
	}

	public static implicit operator ParentModel(Guid id)
	{
		return new HasValuesModel(id);
	}

	public static implicit operator ParentModel(Guid? id)
	{
		return new HasValuesModel(id);
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<ParentModel>)this).GetEnumerator();
	}

	IEnumerator<ParentModel> IEnumerable<ParentModel>.GetEnumerator()
	{
		return CreateItemRecord().GetEnumerator();
	}

	internal abstract int CalculateValue4();

	public JsonTextReader CreateJsonTextReader()
	{
		return new PathModel4(this);
	}

	internal static ParentModel Create(object value, JsonSerializer jsonSerializer)
	{
		ValidationUtils.ArgumentNotNull(value, "o");
		ValidationUtils.ArgumentNotNull(jsonSerializer, "jsonSerializer");
		HasValuesModelTopModel hasValuesModelTopModel = new HasValuesModelTopModel();
		try
		{
			jsonSerializer.ApplyTopModel3(hasValuesModelTopModel, value);
			return hasValuesModelTopModel.GetParentModel2();
		}
		finally
		{
			((IDisposable)hasValuesModelTopModel).Dispose();
		}
	}

	public static ParentModel Create2(object value)
	{
		return Create(value, JsonSerializer.GetInstance2());
	}

	public static ParentModel Create3(object value, JsonSerializer jsonSerializer)
	{
		return Create(value, jsonSerializer);
	}

	public T Compute3<T>()
	{
		return (T)ComputeType(typeof(T));
	}

	public object ComputeType(Type type)
	{
		if (JsonConvert.ErrorModel3 == null)
		{
			bool flag;
			EmptyMode emptyMode = JToken.TryResolve(type, out flag);
			if (flag)
			{
				if (Type == BoosterX.UI.ObjectMode.String)
				{
					try
					{
						return Compute4(type, JsonSerializer.GetInstance2());
					}
					catch (Exception innerException)
					{
						Type type2 = (type.IsValidType5() ? type : Nullable.GetUnderlyingType(type));
						throw new ArgumentException("Could not convert '{0}' to {1}.".FormatTextString(CultureInfo.InvariantCulture, (string)this, type2.Name), innerException);
					}
				}
				if (Type == BoosterX.UI.ObjectMode.Integer)
				{
					return Enum.ToObject(type.IsValidType5() ? type : Nullable.GetUnderlyingType(type), ((HasValuesModel)this).Value);
				}
			}
			switch (emptyMode)
			{
			case EmptyMode.Char:
				return (char)this;
			case EmptyMode.CharNullable:
				return (char?)this;
			case EmptyMode.Boolean:
				return (bool)this;
			case EmptyMode.BooleanNullable:
				return (bool?)this;
			case EmptyMode.SByte:
				return (sbyte)this;
			case EmptyMode.SByteNullable:
				return (sbyte?)this;
			case EmptyMode.Int16:
				return (short)this;
			case EmptyMode.Int16Nullable:
				return (short?)this;
			case EmptyMode.UInt16:
				return (ushort)this;
			case EmptyMode.UInt16Nullable:
				return (ushort?)this;
			case EmptyMode.Int32:
				return (int)this;
			case EmptyMode.Int32Nullable:
				return (int?)this;
			case EmptyMode.Byte:
				return (byte)this;
			case EmptyMode.ByteNullable:
				return (byte?)this;
			case EmptyMode.UInt32:
				return (uint)this;
			case EmptyMode.UInt32Nullable:
				return (uint?)this;
			case EmptyMode.Int64:
				return (long)this;
			case EmptyMode.Int64Nullable:
				return (long?)this;
			case EmptyMode.UInt64:
				return (ulong)this;
			case EmptyMode.UInt64Nullable:
				return (ulong?)this;
			case EmptyMode.Single:
				return (float)this;
			case EmptyMode.SingleNullable:
				return (float?)this;
			case EmptyMode.Double:
				return (double)this;
			case EmptyMode.DoubleNullable:
				return (double?)this;
			case EmptyMode.DateTime:
				return (DateTime)this;
			case EmptyMode.DateTimeNullable:
				return (DateTime?)this;
			case EmptyMode.DateTimeOffset:
				return (DateTimeOffset)this;
			case EmptyMode.DateTimeOffsetNullable:
				return (DateTimeOffset?)this;
			case EmptyMode.Decimal:
				return (decimal)this;
			case EmptyMode.DecimalNullable:
				return (decimal?)this;
			case EmptyMode.Guid:
				return (Guid)this;
			case EmptyMode.GuidNullable:
				return (Guid?)this;
			case EmptyMode.TimeSpan:
				return (TimeSpan)this;
			case EmptyMode.TimeSpanNullable:
				return (TimeSpan?)this;
			case EmptyMode.BigInteger:
				return ResolveBigInteger(this);
			case EmptyMode.BigIntegerNullable:
				return ResolveBigIntegerParentModel(this);
			case EmptyMode.Uri:
				return (Uri)this;
			case EmptyMode.String:
				return (string)this;
			}
		}
		return Compute4(type, JsonSerializer.GetInstance2());
	}

	public T ComputeJsonSerializer<T>(JsonSerializer jsonSerializer)
	{
		return (T)Compute4(typeof(T), jsonSerializer);
	}

	public object Compute4(Type type, JsonSerializer jsonSerializer)
	{
		ValidationUtils.ArgumentNotNull(jsonSerializer, "jsonSerializer");
		PathModel4 pathModel = new PathModel4(this);
		try
		{
			if (jsonSerializer is JsonSerializerInternalJsonSerializer jsonSerializerInternalJsonSerializer)
			{
				jsonSerializerInternalJsonSerializer._iBoosterXService9.TryResolve(pathModel, out var _, out var _, out var _, out var _, out var _, out var _);
			}
			return jsonSerializer.Compute3(pathModel, type);
		}
		finally
		{
			((IDisposable)pathModel).Dispose();
		}
	}

	public static ParentModel Create4(JsonTextReader jsonTextReader)
	{
		return Create5(jsonTextReader, null);
	}

	public static ParentModel Create5(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		if (!((jsonTextReader.GetJsonToken() == JsonToken.None) ? ((boosterXOptionKindManager == null || boosterXOptionKindManager.GetBoosterXOptionKind20() != 0) ? jsonTextReader.Validate() : jsonTextReader.Validate3()) : (jsonTextReader.GetJsonToken() != JsonToken.Comment || boosterXOptionKindManager == null || boosterXOptionKindManager.GetBoosterXOptionKind20() != 0 || jsonTextReader.Validate3())))
		{
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JToken from JsonReader.");
		}
		IPathModel pathModel = jsonTextReader as IPathModel;
		switch (jsonTextReader.GetJsonToken())
		{
		case JsonToken.StartObject:
			return JObject.CreateJsonTextReader(jsonTextReader, boosterXOptionKindManager);
		case JsonToken.StartArray:
			return JArray.Create10(jsonTextReader, boosterXOptionKindManager);
		case JsonToken.StartConstructor:
			return NameModel24.Create10(jsonTextReader, boosterXOptionKindManager);
		case JsonToken.PropertyName:
			return NameModel4.CreateJsonTextReader(jsonTextReader, boosterXOptionKindManager);
		case JsonToken.Comment:
		{
			HasValuesModel hasValuesModel2 = HasValuesModel.Create9(jsonTextReader.Value.ToString());
			hasValuesModel2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return hasValuesModel2;
		}
		case JsonToken.Null:
		{
			HasValuesModel instance2 = HasValuesModel.GetInstance();
			instance2.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return instance2;
		}
		case JsonToken.Undefined:
		{
			HasValuesModel instance = HasValuesModel.GetInstance2();
			instance.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return instance;
		}
		default:
			throw PathModel8.CreateJsonTextReader(jsonTextReader, "Error reading JToken from JsonReader. Unexpected token: {0}".FormatText(CultureInfo.InvariantCulture, jsonTextReader.GetJsonToken()));
		case JsonToken.Integer:
		case JsonToken.Float:
		case JsonToken.String:
		case JsonToken.Boolean:
		case JsonToken.Date:
		case JsonToken.Bytes:
		{
			HasValuesModel hasValuesModel = new HasValuesModel(jsonTextReader.Value);
			hasValuesModel.ApplyIPathModel(pathModel, boosterXOptionKindManager);
			return hasValuesModel;
		}
		}
	}

	public static ParentModel CreateString(string value)
	{
		return Create6(value, null);
	}

	public static ParentModel Create6(string value, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		JsonTextReader jsonTextReader = new TextReaderJsonTextReader(new StringReader(value));
		try
		{
			ParentModel result = Create7(jsonTextReader, boosterXOptionKindManager);
			while (jsonTextReader.Validate())
			{
			}
			return result;
		}
		finally
		{
			((IDisposable)jsonTextReader).Dispose();
		}
	}

	public static ParentModel Create7(JsonTextReader jsonTextReader, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		return Create5(jsonTextReader, boosterXOptionKindManager);
	}

	public static ParentModel Create8(JsonTextReader jsonTextReader)
	{
		return Create7(jsonTextReader, null);
	}

	internal void ApplyIPathModel(IPathModel pathModel, BoosterXOptionKindManager boosterXOptionKindManager)
	{
		if ((boosterXOptionKindManager == null || boosterXOptionKindManager.GetBoosterXOptionKind() == (BoosterXOptionKind)1) && pathModel != null && pathModel.Validate2())
		{
			RunActionInt32(pathModel.CalculateValue2(), pathModel.CalculateValue3());
		}
	}

	internal void RunActionInt32(int value, int count)
	{
		RunAction9(new SubEntry(value, count));
	}

	bool IPathModel.Validate2()
	{
		return Compute5<SubEntry>() != null;
	}

	int IPathModel.CalculateValue2()
	{
		return Compute5<SubEntry>()?._count ?? 0;
	}

	int IPathModel.CalculateValue3()
	{
		return Compute5<SubEntry>()?._count2 ?? 0;
	}

	public ParentModel ResolveParentModel(string value)
	{
		return ResolveParentModelString(value, null);
	}

	public ParentModel CreateParentModelString(string value, bool flag)
	{
		object obj;
		if (!flag)
		{
			obj = null;
		}
		else
		{
			obj = new TimeSpanEntry();
			((TimeSpanEntry)obj).SetFlag(enabled: true);
		}
		TimeSpanEntry timeSpanEntry = (TimeSpanEntry)obj;
		return ResolveParentModelString(value, timeSpanEntry);
	}

	public ParentModel ResolveParentModelString(string value, TimeSpanEntry timeSpanEntry)
	{
		ParentModelHandler7Manager parentModelHandler7Manager = new ParentModelHandler7Manager(value);
		ParentModel parentModel = null;
		foreach (ParentModel item in parentModelHandler7Manager.ResolveParentModel(this, this, timeSpanEntry))
		{
			if (parentModel == null)
			{
				parentModel = item;
				continue;
			}
			throw new BoosterXException3("Path returned multiple tokens.");
		}
		return parentModel;
	}

	public IEnumerable<ParentModel> ResolveParentModel2(string value)
	{
		return CreateParentModel6(value, null);
	}

	public IEnumerable<ParentModel> CreateParentModel5(string value, bool flag)
	{
		object obj;
		if (!flag)
		{
			obj = null;
		}
		else
		{
			obj = new TimeSpanEntry();
			((TimeSpanEntry)obj).SetFlag(enabled: true);
		}
		TimeSpanEntry timeSpanEntry = (TimeSpanEntry)obj;
		return CreateParentModel6(value, timeSpanEntry);
	}

	public IEnumerable<ParentModel> CreateParentModel6(string value, TimeSpanEntry timeSpanEntry)
	{
		return new ParentModelHandler7Manager(value).ResolveParentModel(this, this, timeSpanEntry);
	}

	protected virtual DynamicMetaObject CreateDynamicMetaObject(Expression expression)
	{
		return new BoosterX.Internal.Json.DynamicProxyMetaObject<ParentModel>(expression, this, new BoosterX.Core.BinaryOperationBinderHandler<ParentModel>());
	}

	DynamicMetaObject IDynamicMetaObjectProvider.GetMetaObject(Expression expression)
	{
		return CreateDynamicMetaObject(expression);
	}

	object ICloneable.Clone()
	{
		return GetParentModel5();
	}

	public ParentModel GetParentModel5()
	{
		return CreateParentModel(null);
	}

	public ParentModel ResolveParentModelCoreItem3(CoreItem3 coreItem3)
	{
		return CreateParentModel(coreItem3);
	}

	public void RunAction9(object value)
	{
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (_state == null)
		{
			_state = ((!(value is object[])) ? value : new object[1] { value });
			return;
		}
		object[] array = _state as object[];
		if (array == null)
		{
			_state = new object[2] { _state, value };
			return;
		}
		int i;
		for (i = 0; i < array.Length && array[i] != null; i++)
		{
		}
		if (i == array.Length)
		{
			Array.Resize(ref array, i * 2);
			_state = array;
		}
		array[i] = value;
	}

	public T Compute5<T>() where T : class
	{
		if (_state != null)
		{
			if (!(_state is object[] array))
			{
				return _state as T;
			}
			foreach (object obj in array)
			{
				if (obj == null)
				{
					break;
				}
				if (obj is T result)
				{
					return result;
				}
			}
		}
		return null;
	}

	public object Compute6(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (_state != null)
		{
			if (!(_state is object[] array))
			{
				if (type.IsInstanceOfType(_state))
				{
					return _state;
				}
			}
			else
			{
				foreach (object obj in array)
				{
					if (obj == null)
					{
						break;
					}
					if (type.IsInstanceOfType(obj))
					{
						return obj;
					}
				}
			}
		}
		return null;
	}

	public IEnumerable<T> Compute7<T>() where T : class
	{
		if (_state == null)
		{
			yield break;
		}
		object state = _state;
		if (state is object[] array)
		{
			foreach (object obj in array)
			{
				if (obj != null)
				{
					if (obj is T val)
					{
						yield return val;
					}
					continue;
				}
				break;
			}
		}
		else if (_state is T val2)
		{
			yield return val2;
		}
	}

	public IEnumerable<object> Compute8(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (_state == null)
		{
			yield break;
		}
		object state = _state;
		if (state is object[] array)
		{
			foreach (object obj in array)
			{
				if (obj != null)
				{
					if (type.IsInstanceOfType(obj))
					{
						yield return obj;
					}
					continue;
				}
				break;
			}
		}
		else if (type.IsInstanceOfType(_state))
		{
			yield return _state;
		}
	}

	public void RunAction10<T>() where T : class
	{
		if (_state == null)
		{
			return;
		}
		if (!(_state is object[] array))
		{
			if (_state is T)
			{
				_state = null;
			}
			return;
		}
		int i = 0;
		int num = 0;
		for (; i < array.Length; i++)
		{
			object obj = array[i];
			if (obj == null)
			{
				break;
			}
			if (!(obj is T))
			{
				array[num++] = obj;
			}
		}
		if (num != 0)
		{
			while (num < i)
			{
				array[num++] = null;
			}
		}
		else
		{
			_state = null;
		}
	}

	public void ApplyType(Type type)
	{
		if (type == null)
		{
			throw new ArgumentNullException("type");
		}
		if (_state == null)
		{
			return;
		}
		if (!(_state is object[] array))
		{
			if (type.IsInstanceOfType(_state))
			{
				_state = null;
			}
			return;
		}
		int i = 0;
		int num = 0;
		for (; i < array.Length; i++)
		{
			object obj = array[i];
			if (obj == null)
			{
				break;
			}
			if (!type.IsInstanceOfType(obj))
			{
				array[num++] = obj;
			}
		}
		if (num != 0)
		{
			while (num < i)
			{
				array[num++] = null;
			}
		}
		else
		{
			_state = null;
		}
	}

	internal void ApplyParentModel4(ParentModel parentModel, ParentModel parentModel2)
	{
		if (parentModel2._state is object[] source)
		{
			parentModel._state = source.ToArray();
		}
		else
		{
			parentModel._state = parentModel2._state;
		}
	}
}
