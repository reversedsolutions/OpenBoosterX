using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using BoosterX.Internal.Json;
using BoosterX.UI;
using Newtonsoft.Json;
using Newtonsoft.Json.Schema;

namespace BoosterX.Core;

internal sealed class PathModel : JsonTextReader, IPathModel
{
	private sealed class SubEntry
	{
		private readonly BoosterX.UI.ObjectMode _objectMode;

		private readonly IList<MinimumModel4> _list2;

		private readonly Dictionary<string, bool> _dictionary;

		private string _text;

		private int _number;

		private readonly bool _flag;

		private readonly IList<ParentModel> _list;

		private HasValuesModelTopModel _hasValuesModelTopModel;

		public SubEntry(BoosterX.UI.ObjectMode objectMode, IList<MinimumModel4> items)
		{
			_objectMode = objectMode;
			_list2 = items;
			_dictionary = items.SelectMany(ResolveString).Distinct().ToDictionary((string value3) => value3, (string value4) => false);
			if (objectMode == BoosterX.UI.ObjectMode.Array && items.Any((MinimumModel4 minimumModel45) => minimumModel45.GetFlag7()))
			{
				_flag = true;
				_list = new List<ParentModel>();
			}
		}

		public string GetText()
		{
			return _text;
		}

		public void SetText(string value)
		{
			_text = value;
		}

		public int GetNumber()
		{
			return _number;
		}

		public void SetNumber(int value)
		{
			_number = value;
		}

		public bool GetFlag()
		{
			return _flag;
		}

		public IList<ParentModel> GetList()
		{
			return _list;
		}

		public HasValuesModelTopModel GetHasValuesModelTopModel()
		{
			return _hasValuesModelTopModel;
		}

		public void SetHasValuesModelTopModel(HasValuesModelTopModel hasValuesModelTopModel)
		{
			_hasValuesModelTopModel = hasValuesModelTopModel;
		}

		public IList<MinimumModel4> GetList2()
		{
			return _list2;
		}

		public Dictionary<string, bool> GetDictionary()
		{
			return _dictionary;
		}

		public BoosterX.UI.ObjectMode GetObjectMode()
		{
			return _objectMode;
		}

		private IEnumerable<string> ResolveString(MinimumModel4 minimumModel4)
		{
			if (minimumModel4?.GetDictionary() == null)
			{
				return Enumerable.Empty<string>();
			}
			return minimumModel4.GetDictionary().Where((KeyValuePair<string, MinimumModel4> keyValuePair6) => keyValuePair6.Value.GetFlag()).Select((KeyValuePair<string, MinimumModel4> keyValuePair7) => keyValuePair7.Key);
		}
	}

	private readonly JsonTextReader __value;

	private readonly Stack<SubEntry> _stack;

	private TitleModel5 _titleModel5;

	private MinimumModel4 _minimumModel4;

	private SubEntry _subEntry;

	private PathModelEventHandler _pathModelEventHandler;

	private static readonly IList<MinimumModel4> _list = new List<MinimumModel4>();

	public override object Value => __value.Value;

	public override string Path => __value.Path;

	public override Type TargetType => __value.TargetType;

	public PathModel(JsonTextReader jsonTextReader)
	{
		ValidationUtils.ArgumentNotNull(jsonTextReader, "reader");
		__value = jsonTextReader;
		_stack = new Stack<SubEntry>();
	}

	public void Subscribe(PathModelEventHandler pathModelEventHandler)
	{
		PathModelEventHandler pathModelEventHandler2 = _pathModelEventHandler;
		PathModelEventHandler pathModelEventHandler3;
		do
		{
			pathModelEventHandler3 = pathModelEventHandler2;
			PathModelEventHandler value = (PathModelEventHandler)Delegate.Combine(pathModelEventHandler3, pathModelEventHandler);
			pathModelEventHandler2 = Interlocked.CompareExchange(ref _pathModelEventHandler, value, pathModelEventHandler3);
		}
		while ((object)pathModelEventHandler2 != pathModelEventHandler3);
	}

	public void Unsubscribe(PathModelEventHandler pathModelEventHandler)
	{
		PathModelEventHandler pathModelEventHandler2 = _pathModelEventHandler;
		PathModelEventHandler pathModelEventHandler3;
		do
		{
			pathModelEventHandler3 = pathModelEventHandler2;
			PathModelEventHandler value = (PathModelEventHandler)Delegate.Remove(pathModelEventHandler3, pathModelEventHandler);
			pathModelEventHandler2 = Interlocked.CompareExchange(ref _pathModelEventHandler, value, pathModelEventHandler3);
		}
		while ((object)pathModelEventHandler2 != pathModelEventHandler3);
	}

	[SpecialName]
	public override int CalculateValue()
	{
		return __value.CalculateValue();
	}

	[SpecialName]
	public override char GetChar()
	{
		return __value.GetChar();
	}

	[SpecialName]
	protected internal override void ApplyChar(char ch)
	{
	}

	[SpecialName]
	public override JsonToken GetJsonToken()
	{
		return __value.GetJsonToken();
	}

	private void ApplySubEntry(SubEntry subEntry)
	{
		_stack.Push(subEntry);
		_subEntry = subEntry;
	}

	private SubEntry GetSubEntry()
	{
		SubEntry result = _stack.Pop();
		_subEntry = ((_stack.Count != 0) ? _stack.Peek() : null);
		return result;
	}

	private IList<MinimumModel4> GetMinimumModel4()
	{
		return _subEntry.GetList2();
	}

	private IList<MinimumModel4> MatchPattern()
	{
		if (_subEntry == null)
		{
			return new List<MinimumModel4>(new MinimumModel4[1] { _minimumModel4 });
		}
		if (_subEntry.GetList2() != null && _subEntry.GetList2().Count != 0)
		{
			switch (_subEntry.GetObjectMode())
			{
			default:
				throw new ArgumentOutOfRangeException("TokenType", "Unexpected token type: {0}".FormatText(CultureInfo.InvariantCulture, _subEntry.GetObjectMode()));
			case BoosterX.UI.ObjectMode.None:
				return _subEntry.GetList2();
			case BoosterX.UI.ObjectMode.Object:
			{
				if (_subEntry.GetText() == null)
				{
					throw new PathModel8("CurrentPropertyName has not been set on scope.");
				}
				IList<MinimumModel4> list2 = new List<MinimumModel4>();
				{
					foreach (MinimumModel4 item in GetMinimumModel4())
					{
						if (item.GetDictionary() != null && item.GetDictionary().TryGetValue(_subEntry.GetText(), out var value))
						{
							list2.Add(value);
						}
						if (item.GetDictionary2() != null)
						{
							foreach (KeyValuePair<string, MinimumModel4> item2 in item.GetDictionary2())
							{
								if (Regex.IsMatch(_subEntry.GetText(), item2.Key))
								{
									list2.Add(item2.Value);
								}
							}
						}
						if (list2.Count == 0 && item.GetFlag5() && item.GetMinimumModel4() != null)
						{
							list2.Add(item.GetMinimumModel4());
						}
					}
					return list2;
				}
			}
			case BoosterX.UI.ObjectMode.Array:
			{
				IList<MinimumModel4> list = new List<MinimumModel4>();
				{
					foreach (MinimumModel4 item3 in GetMinimumModel4())
					{
						if (!item3.GetFlag4())
						{
							if (item3.Items != null && item3.Items.Count > 0)
							{
								list.Add(item3.Items[0]);
							}
						}
						else
						{
							if (item3.Items != null && item3.Items.Count > 0 && item3.Items.Count > _subEntry.GetNumber() - 1)
							{
								list.Add(item3.Items[_subEntry.GetNumber() - 1]);
							}
							if (item3.GetFlag6() && item3.GetMinimumModel42() != null)
							{
								list.Add(item3.GetMinimumModel42());
							}
						}
					}
					return list;
				}
			}
			case BoosterX.UI.ObjectMode.Constructor:
				return _list;
			}
		}
		return _list;
	}

	private void RunActionString(string value, MinimumModel4 minimumModel4)
	{
		string value2 = (((IPathModel)this).Validate2() ? (value + " Line {0}, position {1}.".FormatTextString(CultureInfo.InvariantCulture, ((IPathModel)this).CalculateValue2(), ((IPathModel)this).CalculateValue3())) : value);
		ApplyPathModel9(new PathModel9(value2, null, Path, ((IPathModel)this).CalculateValue2(), ((IPathModel)this).CalculateValue3()));
	}

	private void ApplyPathModel9(PathModel9 pathModel9)
	{
		PathModelEventHandler pathModelEventHandler = _pathModelEventHandler;
		if (pathModelEventHandler == null)
		{
			throw pathModel9;
		}
		pathModelEventHandler(this, new PathModel7(pathModel9));
	}

	public TitleModel5 GetTitleModel5()
	{
		return _titleModel5;
	}

	public void ApplyTitleModel5(TitleModel5 titleModel5)
	{
		if (GetJsonToken() != 0)
		{
			throw new InvalidOperationException("Cannot change schema while validating JSON.");
		}
		_titleModel5 = titleModel5;
		_minimumModel4 = null;
	}

	public JsonTextReader GetJsonTextReader()
	{
		return __value;
	}

	public override void RunAction()
	{
		base.RunAction();
		if (GetFlag())
		{
			__value?.RunAction();
		}
	}

	private void ApplyMinimumModel4(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 != null)
		{
			JsonSchemaType? jsonSchemaType = GetJsonSchemaType();
			if (jsonSchemaType.HasValue && BoosterXOptionKind3Manager.IsValidJsonSchemaType(minimumModel4.GetJsonSchemaType(), jsonSchemaType.GetValueOrDefault()))
			{
				RunActionString("Type {0} is disallowed.".FormatText(CultureInfo.InvariantCulture, jsonSchemaType), minimumModel4);
			}
		}
	}

	private JsonSchemaType? GetJsonSchemaType()
	{
		return __value.GetJsonToken() switch
		{
			JsonToken.StartObject => JsonSchemaType.Object, 
			JsonToken.StartArray => JsonSchemaType.Array, 
			JsonToken.Integer => JsonSchemaType.Integer, 
			JsonToken.Float => JsonSchemaType.Float, 
			JsonToken.String => JsonSchemaType.String, 
			JsonToken.Boolean => JsonSchemaType.Boolean, 
			JsonToken.Null => JsonSchemaType.Null, 
			_ => null, 
		};
	}

	public override int? GetInt32()
	{
		int? @int = __value.GetInt32();
		CleanupResources();
		return @int;
	}

	public override byte[] IsWhitespace()
	{
		byte[] result = __value.IsWhitespace();
		CleanupResources();
		return result;
	}

	public override decimal? GetDecimal()
	{
		decimal? @decimal = __value.GetDecimal();
		CleanupResources();
		return @decimal;
	}

	public override double? GetDouble()
	{
		double? @double = __value.GetDouble();
		CleanupResources();
		return @double;
	}

	public override bool? IsWhitespace2()
	{
		bool? result = __value.IsWhitespace2();
		CleanupResources();
		return result;
	}

	public override string GetText()
	{
		string text = __value.GetText();
		CleanupResources();
		return text;
	}

	public override DateTime? GetDateTime()
	{
		DateTime? dateTime = __value.GetDateTime();
		CleanupResources();
		return dateTime;
	}

	public override DateTimeOffset? GetDateTimeOffset()
	{
		DateTimeOffset? dateTimeOffset = __value.GetDateTimeOffset();
		CleanupResources();
		return dateTimeOffset;
	}

	public override bool Validate()
	{
		if (!__value.Validate())
		{
			return false;
		}
		if (__value.GetJsonToken() == JsonToken.Comment)
		{
			return true;
		}
		CleanupResources();
		return true;
	}

	private void CleanupResources()
	{
		if (_minimumModel4 == null)
		{
			DictionaryManager4 dictionaryManager = new DictionaryManager4();
			_minimumModel4 = dictionaryManager.ResolveMinimumModel4(_titleModel5);
			if (!JsonTokenHelper.IsValidJsonToken2(__value.GetJsonToken()))
			{
				ApplySubEntry(new SubEntry(BoosterX.UI.ObjectMode.None, MatchPattern()));
			}
		}
		switch (__value.GetJsonToken())
		{
		case JsonToken.StartObject:
		{
			CleanupResources2();
			IList<MinimumModel4> items2 = MatchPattern().Where(IsValidMinimumModel42).ToList();
			ApplySubEntry(new SubEntry(BoosterX.UI.ObjectMode.Object, items2));
			AddEntry(GetMinimumModel4());
			break;
		}
		case JsonToken.StartArray:
		{
			CleanupResources2();
			IList<MinimumModel4> items = MatchPattern().Where(IsValidMinimumModel4).ToList();
			ApplySubEntry(new SubEntry(BoosterX.UI.ObjectMode.Array, items));
			AddEntry(GetMinimumModel4());
			break;
		}
		case JsonToken.StartConstructor:
			CleanupResources2();
			ApplySubEntry(new SubEntry(BoosterX.UI.ObjectMode.Constructor, null));
			AddEntry(GetMinimumModel4());
			break;
		case JsonToken.PropertyName:
			AddEntry(GetMinimumModel4());
			{
				foreach (MinimumModel4 item in GetMinimumModel4())
				{
					ApplyMinimumModel48(item);
				}
				break;
			}
		default:
			throw new ArgumentOutOfRangeException();
		case JsonToken.Raw:
			CleanupResources2();
			break;
		case JsonToken.Integer:
			CleanupResources2();
			AddEntry(MatchPattern());
			{
				foreach (MinimumModel4 item2 in MatchPattern())
				{
					ApplyMinimumModel46(item2);
				}
				break;
			}
		case JsonToken.Float:
			CleanupResources2();
			AddEntry(MatchPattern());
			{
				foreach (MinimumModel4 item3 in MatchPattern())
				{
					ApplyMinimumModel47(item3);
				}
				break;
			}
		case JsonToken.String:
			CleanupResources2();
			AddEntry(MatchPattern());
			{
				foreach (MinimumModel4 item4 in MatchPattern())
				{
					MatchPatternMinimumModel4(item4);
				}
				break;
			}
		case JsonToken.Boolean:
			CleanupResources2();
			AddEntry(MatchPattern());
			{
				foreach (MinimumModel4 item5 in MatchPattern())
				{
					ApplyMinimumModel45(item5);
				}
				break;
			}
		case JsonToken.Null:
			CleanupResources2();
			AddEntry(MatchPattern());
			{
				foreach (MinimumModel4 item6 in MatchPattern())
				{
					ApplyMinimumModel44(item6);
				}
				break;
			}
		case JsonToken.None:
			break;
		case JsonToken.EndObject:
			AddEntry(GetMinimumModel4());
			foreach (MinimumModel4 item7 in GetMinimumModel4())
			{
				ApplyMinimumModel42(item7);
			}
			GetSubEntry();
			break;
		case JsonToken.EndArray:
			AddEntry(GetMinimumModel4());
			foreach (MinimumModel4 item8 in GetMinimumModel4())
			{
				ApplyMinimumModel43(item8);
			}
			GetSubEntry();
			break;
		case JsonToken.EndConstructor:
			AddEntry(GetMinimumModel4());
			GetSubEntry();
			break;
		case JsonToken.Undefined:
		case JsonToken.Date:
		case JsonToken.Bytes:
			AddEntry(MatchPattern());
			break;
		}
	}

	private void AddEntry(IList<MinimumModel4> items)
	{
		foreach (SubEntry item in _stack)
		{
			bool flag;
			if (!(flag = item.GetObjectMode() == BoosterX.UI.ObjectMode.Array && item.GetFlag() && item.GetNumber() > 0) && !items.Any((MinimumModel4 minimumModel410) => minimumModel410.GetList2() != null))
			{
				continue;
			}
			if (item.GetHasValuesModelTopModel() == null)
			{
				if (JsonTokenHelper.IsValidJsonToken(__value.GetJsonToken()))
				{
					continue;
				}
				item.SetHasValuesModelTopModel(new HasValuesModelTopModel());
			}
			item.GetHasValuesModelTopModel().ApplyJsonTextReader3(__value, flag: false);
			if (item.GetHasValuesModelTopModel().Top != 0 || __value.GetJsonToken() == JsonToken.PropertyName)
			{
				continue;
			}
			ParentModel parentModel = item.GetHasValuesModelTopModel().GetParentModel2();
			item.SetHasValuesModelTopModel(null);
			if (flag)
			{
				if (item.GetList().Contains(parentModel, ParentModel.CreateParentModelHandler8()))
				{
					RunActionString("Non-unique array item at index {0}.".FormatText(CultureInfo.InvariantCulture, item.GetNumber() - 1), item.GetList2().First((MinimumModel4 minimumModel411) => minimumModel411.GetFlag7()));
				}
				item.GetList().Add(parentModel);
			}
			else
			{
				if (!items.Any((MinimumModel4 minimumModel412) => minimumModel412.GetList2() != null))
				{
					continue;
				}
				foreach (MinimumModel4 item2 in items)
				{
					if (item2.GetList2() != null && !item2.GetList2().Matches(parentModel, ParentModel.CreateParentModelHandler8()))
					{
						StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
						parentModel.ApplyTopModel2(new TextWriterTopModel(stringWriter));
						RunActionString("Value {0} is not defined in enum.".FormatText(CultureInfo.InvariantCulture, stringWriter.ToString()), item2);
					}
				}
			}
		}
	}

	private void ApplyMinimumModel42(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 == null)
		{
			return;
		}
		Dictionary<string, bool> dictionary = _subEntry.GetDictionary();
		if (dictionary != null && dictionary.Values.Any((bool enabled13) => !enabled13))
		{
			IEnumerable<string> values = dictionary.Where((KeyValuePair<string, bool> keyValuePair14) => !keyValuePair14.Value).Select((KeyValuePair<string, bool> keyValuePair15) => keyValuePair15.Key);
			RunActionString("Required properties are missing from object: {0}.".FormatText(CultureInfo.InvariantCulture, string.Join(", ", values)), minimumModel4);
		}
	}

	private void ApplyMinimumModel43(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 != null)
		{
			int number = _subEntry.GetNumber();
			if (minimumModel4.GetNullable5().HasValue && number > minimumModel4.GetNullable5())
			{
				RunActionString("Array item count {0} exceeds maximum count of {1}.".FormatTextString(CultureInfo.InvariantCulture, number, minimumModel4.GetNullable5()), minimumModel4);
			}
			if (minimumModel4.GetNullable4().HasValue && number < minimumModel4.GetNullable4())
			{
				RunActionString("Array item count {0} is less than minimum count of {1}.".FormatTextString(CultureInfo.InvariantCulture, number, minimumModel4.GetNullable4()), minimumModel4);
			}
		}
	}

	private void ApplyMinimumModel44(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 != null && IsValidMinimumModel43(minimumModel4, JsonSchemaType.Null))
		{
			ApplyMinimumModel4(minimumModel4);
		}
	}

	private void ApplyMinimumModel45(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 != null && IsValidMinimumModel43(minimumModel4, JsonSchemaType.Boolean))
		{
			ApplyMinimumModel4(minimumModel4);
		}
	}

	private void MatchPatternMinimumModel4(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 == null || !IsValidMinimumModel43(minimumModel4, JsonSchemaType.String))
		{
			return;
		}
		ApplyMinimumModel4(minimumModel4);
		string text = __value.Value.ToString();
		if (minimumModel4.GetNullable2().HasValue && text.Length > minimumModel4.GetNullable2())
		{
			RunActionString("String '{0}' exceeds maximum length of {1}.".FormatTextString(CultureInfo.InvariantCulture, text, minimumModel4.GetNullable2()), minimumModel4);
		}
		if (minimumModel4.GetNullable().HasValue && text.Length < minimumModel4.GetNullable())
		{
			RunActionString("String '{0}' is less than minimum length of {1}.".FormatTextString(CultureInfo.InvariantCulture, text, minimumModel4.GetNullable()), minimumModel4);
		}
		if (minimumModel4.GetList() == null)
		{
			return;
		}
		foreach (string item in minimumModel4.GetList())
		{
			if (!Regex.IsMatch(text, item))
			{
				RunActionString("String '{0}' does not match regex pattern '{1}'.".FormatTextString(CultureInfo.InvariantCulture, text, item), minimumModel4);
			}
		}
	}

	private void ApplyMinimumModel46(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 == null || !IsValidMinimumModel43(minimumModel4, JsonSchemaType.Integer))
		{
			return;
		}
		ApplyMinimumModel4(minimumModel4);
		object value = __value.Value;
		if (minimumModel4.Maximum.HasValue)
		{
			if (HasValuesModel.CalculateValueObjectMode(BoosterX.UI.ObjectMode.Integer, value, minimumModel4.Maximum) > 0)
			{
				RunActionString("Integer {0} exceeds maximum value of {1}.".FormatTextString(CultureInfo.InvariantCulture, value, minimumModel4.Maximum), minimumModel4);
			}
			if (minimumModel4.GetFlag3() && HasValuesModel.CalculateValueObjectMode(BoosterX.UI.ObjectMode.Integer, value, minimumModel4.Maximum) == 0)
			{
				RunActionString("Integer {0} equals maximum value of {1} and exclusive maximum is true.".FormatTextString(CultureInfo.InvariantCulture, value, minimumModel4.Maximum), minimumModel4);
			}
		}
		if (minimumModel4.Minimum.HasValue)
		{
			if (HasValuesModel.CalculateValueObjectMode(BoosterX.UI.ObjectMode.Integer, value, minimumModel4.Minimum) < 0)
			{
				RunActionString("Integer {0} is less than minimum value of {1}.".FormatTextString(CultureInfo.InvariantCulture, value, minimumModel4.Minimum), minimumModel4);
			}
			if (minimumModel4.GetFlag2() && HasValuesModel.CalculateValueObjectMode(BoosterX.UI.ObjectMode.Integer, value, minimumModel4.Minimum) == 0)
			{
				RunActionString("Integer {0} equals minimum value of {1} and exclusive minimum is true.".FormatTextString(CultureInfo.InvariantCulture, value, minimumModel4.Minimum), minimumModel4);
			}
		}
		if (minimumModel4.GetNullable3().HasValue && ((!(value is BigInteger bigInteger)) ? (!IsValidDouble((double)Convert.ToInt64(value, CultureInfo.InvariantCulture) % minimumModel4.GetNullable3().GetValueOrDefault())) : (Math.Abs(minimumModel4.GetNullable3().Value - Math.Truncate(minimumModel4.GetNullable3().Value)).Equals(0.0) ? (bigInteger % new BigInteger(minimumModel4.GetNullable3().Value) != 0L) : (bigInteger != 0L))))
		{
			RunActionString("Integer {0} is not evenly divisible by {1}.".FormatTextString(CultureInfo.InvariantCulture, JsonConvert.SerializeObject(value), minimumModel4.GetNullable3()), minimumModel4);
		}
	}

	private void CleanupResources2()
	{
		if (_subEntry == null || _subEntry.GetObjectMode() != BoosterX.UI.ObjectMode.Array)
		{
			return;
		}
		SubEntry subEntry = _subEntry;
		int number = subEntry.GetNumber();
		subEntry.SetNumber(number + 1);
		foreach (MinimumModel4 item in GetMinimumModel4())
		{
			if (item != null && item.GetFlag4() && !item.GetFlag6() && (item.Items == null || _subEntry.GetNumber() - 1 >= item.Items.Count))
			{
				RunActionString("Index {0} has not been defined and the schema does not allow additional items.".FormatText(CultureInfo.InvariantCulture, _subEntry.GetNumber()), item);
			}
		}
	}

	private void ApplyMinimumModel47(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 == null || !IsValidMinimumModel43(minimumModel4, JsonSchemaType.Float))
		{
			return;
		}
		ApplyMinimumModel4(minimumModel4);
		double num = Convert.ToDouble(__value.Value, CultureInfo.InvariantCulture);
		if (minimumModel4.Maximum.HasValue)
		{
			if (num > minimumModel4.Maximum)
			{
				RunActionString("Float {0} exceeds maximum value of {1}.".FormatTextString(CultureInfo.InvariantCulture, JsonConvert.FormatText4(num), minimumModel4.Maximum), minimumModel4);
			}
			if (minimumModel4.GetFlag3() && num == minimumModel4.Maximum)
			{
				RunActionString("Float {0} equals maximum value of {1} and exclusive maximum is true.".FormatTextString(CultureInfo.InvariantCulture, JsonConvert.FormatText4(num), minimumModel4.Maximum), minimumModel4);
			}
		}
		if (minimumModel4.Minimum.HasValue)
		{
			if (num < minimumModel4.Minimum)
			{
				RunActionString("Float {0} is less than minimum value of {1}.".FormatTextString(CultureInfo.InvariantCulture, JsonConvert.FormatText4(num), minimumModel4.Minimum), minimumModel4);
			}
			if (minimumModel4.GetFlag2() && num == minimumModel4.Minimum)
			{
				RunActionString("Float {0} equals minimum value of {1} and exclusive minimum is true.".FormatTextString(CultureInfo.InvariantCulture, JsonConvert.FormatText4(num), minimumModel4.Minimum), minimumModel4);
			}
		}
		if (minimumModel4.GetNullable3().HasValue && !IsValidDouble(CalculateValueDouble(num, minimumModel4.GetNullable3().GetValueOrDefault())))
		{
			RunActionString("Float {0} is not evenly divisible by {1}.".FormatTextString(CultureInfo.InvariantCulture, JsonConvert.FormatText4(num), minimumModel4.GetNullable3()), minimumModel4);
		}
	}

	private static double CalculateValueDouble(double value, double amount)
	{
		return value - Math.Floor(value / amount) * amount;
	}

	private static bool IsValidDouble(double value)
	{
		return Math.Abs(value) < 4.440892098500626E-15;
	}

	private void ApplyMinimumModel48(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 != null)
		{
			string text = Convert.ToString(__value.Value, CultureInfo.InvariantCulture);
			if (_subEntry.GetDictionary().ContainsKey(text))
			{
				_subEntry.GetDictionary()[text] = true;
			}
			if (!minimumModel4.GetFlag5() && !MatchPattern2(minimumModel4, text))
			{
				RunActionString("Property '{0}' has not been defined and the schema does not allow additional properties.".FormatText(CultureInfo.InvariantCulture, text), minimumModel4);
			}
			_subEntry.SetText(text);
		}
	}

	private bool MatchPattern2(MinimumModel4 minimumModel4, string text)
	{
		if (minimumModel4.GetDictionary() != null && minimumModel4.GetDictionary().ContainsKey(text))
		{
			return true;
		}
		if (minimumModel4.GetDictionary2() != null)
		{
			foreach (string key in minimumModel4.GetDictionary2().Keys)
			{
				if (Regex.IsMatch(text, key))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsValidMinimumModel4(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 == null)
		{
			return true;
		}
		return IsValidMinimumModel43(minimumModel4, JsonSchemaType.Array);
	}

	private bool IsValidMinimumModel42(MinimumModel4 minimumModel4)
	{
		if (minimumModel4 == null)
		{
			return true;
		}
		return IsValidMinimumModel43(minimumModel4, JsonSchemaType.Object);
	}

	private bool IsValidMinimumModel43(MinimumModel4 minimumModel4, JsonSchemaType jsonSchemaType)
	{
		if (!BoosterXOptionKind3Manager.IsValidJsonSchemaType(minimumModel4.Type, jsonSchemaType))
		{
			RunActionString("Invalid type. Expected {0} but got {1}.".FormatTextString(CultureInfo.InvariantCulture, minimumModel4.Type, jsonSchemaType), minimumModel4);
			return false;
		}
		return true;
	}

	bool IPathModel.Validate2()
	{
		if (__value is IPathModel pathModel)
		{
			return pathModel.Validate2();
		}
		return false;
	}

	int IPathModel.CalculateValue2()
	{
		if (!(__value is IPathModel pathModel))
		{
			return 0;
		}
		return pathModel.CalculateValue2();
	}

	int IPathModel.CalculateValue3()
	{
		if (!(__value is IPathModel pathModel))
		{
			return 0;
		}
		return pathModel.CalculateValue3();
	}
}
