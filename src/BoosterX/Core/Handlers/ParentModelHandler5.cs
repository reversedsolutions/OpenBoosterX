using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class ParentModelHandler5 : ParentModelHandler6
{
	public readonly object State;

	public readonly object State2;

	public ParentModelHandler5(BoosterXOptionKind22 boosterXOptionKind22, object target, object obj2)
		: base(boosterXOptionKind22)
	{
		State = target;
		State2 = obj2;
	}

	private IEnumerable<ParentModel> ResolveParentModel(ParentModel parentModel, ParentModel parentModel2, object obj2)
	{
		if (obj2 is ParentModel parentModel3)
		{
			return new ParentModel[1] { parentModel3 };
		}
		if (obj2 is List<ParentModelHandler7> items)
		{
			return ParentModelHandler7Manager.ResolveParentModelParentModelHandler7(items, parentModel, parentModel2, null);
		}
		return CollectionHelper.GetValue<ParentModel>();
	}

	public override bool IsValidParentModel(ParentModel parentModel, ParentModel parentModel2, TimeSpanEntry timeSpanEntry)
	{
		if (_boosterXOptionKind22 == (BoosterXOptionKind22)3)
		{
			return ResolveParentModel(parentModel, parentModel2, State).Any();
		}
		using (IEnumerator<ParentModel> enumerator = ResolveParentModel(parentModel, parentModel2, State).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				IEnumerable<ParentModel> enumerable = ResolveParentModel(parentModel, parentModel2, State2);
				ICollection<ParentModel> collection = (enumerable as ICollection<ParentModel>) ?? enumerable.ToList();
				do
				{
					ParentModel current = enumerator.Current;
					foreach (ParentModel item in collection)
					{
						if (IsValidParentModel2(current, item, timeSpanEntry))
						{
							return true;
						}
					}
				}
				while (enumerator.MoveNext());
			}
		}
		return false;
	}

	private bool IsValidParentModel2(ParentModel parentModel, ParentModel parentModel2, TimeSpanEntry timeSpanEntry)
	{
		if (parentModel is HasValuesModel hasValuesModel && parentModel2 is HasValuesModel hasValuesModel2)
		{
			switch (_boosterXOptionKind22)
			{
			case (BoosterXOptionKind22)1:
				if (Matches(hasValuesModel, hasValuesModel2))
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)2:
				if (!Matches(hasValuesModel, hasValuesModel2))
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)3:
				return true;
			case (BoosterXOptionKind22)4:
				if (hasValuesModel.CompareTo(hasValuesModel2) < 0)
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)5:
				if (hasValuesModel.CompareTo(hasValuesModel2) <= 0)
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)6:
				if (hasValuesModel.CompareTo(hasValuesModel2) > 0)
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)7:
				if (hasValuesModel.CompareTo(hasValuesModel2) >= 0)
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)10:
				if (MatchPattern(hasValuesModel, hasValuesModel2, timeSpanEntry))
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)11:
				if (MatchesHasValuesModel(hasValuesModel, hasValuesModel2))
				{
					return true;
				}
				break;
			case (BoosterXOptionKind22)12:
				if (!MatchesHasValuesModel(hasValuesModel, hasValuesModel2))
				{
					return true;
				}
				break;
			}
		}
		else
		{
			BoosterXOptionKind22 boosterXOptionKind = _boosterXOptionKind22;
			if ((uint)(boosterXOptionKind - 2) <= 1u)
			{
				return true;
			}
		}
		return false;
	}

	private static bool MatchPattern(HasValuesModel hasValuesModel, HasValuesModel hasValuesModel2, TimeSpanEntry timeSpanEntry)
	{
		if (hasValuesModel.Type == BoosterX.UI.ObjectMode.String && hasValuesModel2.Type == BoosterX.UI.ObjectMode.String)
		{
			string obj = (string)hasValuesModel2.Value;
			int num = obj.LastIndexOf('/');
			string pattern = obj.Substring(1, num - 1);
			string value = obj.Substring(num + 1);
			TimeSpan matchTimeout = timeSpanEntry?.GetNullable() ?? Regex.InfiniteMatchTimeout;
			return Regex.IsMatch((string)hasValuesModel.Value, pattern, ArgumentOutOfRangeExceptionHelper.ResolveRegexOptions(value), matchTimeout);
		}
		return false;
	}

	internal static bool Matches(HasValuesModel hasValuesModel, HasValuesModel hasValuesModel2)
	{
		if (hasValuesModel.Equals(hasValuesModel2))
		{
			return true;
		}
		if ((hasValuesModel.Type == BoosterX.UI.ObjectMode.Integer && hasValuesModel2.Type == BoosterX.UI.ObjectMode.Float) || (hasValuesModel.Type == BoosterX.UI.ObjectMode.Float && hasValuesModel2.Type == BoosterX.UI.ObjectMode.Integer))
		{
			return HasValuesModel.CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, hasValuesModel2.Value) == 0;
		}
		if (hasValuesModel2.Type != BoosterX.UI.ObjectMode.String)
		{
			return false;
		}
		string b = (string)hasValuesModel2.Value;
		string a;
		switch (hasValuesModel.Type)
		{
		case BoosterX.UI.ObjectMode.Date:
		{
			using (StringWriter stringWriter = StringUtils.CreateStringWriter(64))
			{
				if (hasValuesModel.Value is DateTimeOffset timestamp)
				{
					DateTimeExtensions2.ApplyTextWriter2(stringWriter, timestamp, (JsonSerializerResult2)0, null, CultureInfo.InvariantCulture);
				}
				else
				{
					DateTimeExtensions2.ApplyTextWriter(stringWriter, (DateTime)hasValuesModel.Value, (JsonSerializerResult2)0, null, CultureInfo.InvariantCulture);
				}
				a = stringWriter.ToString();
			}
			break;
		}
		default:
			return false;
		case BoosterX.UI.ObjectMode.Bytes:
			a = Convert.ToBase64String((byte[])hasValuesModel.Value);
			break;
		case BoosterX.UI.ObjectMode.Uri:
			a = ((Uri)hasValuesModel.Value).OriginalString;
			break;
		case BoosterX.UI.ObjectMode.Guid:
		case BoosterX.UI.ObjectMode.TimeSpan:
			a = hasValuesModel.Value.ToString();
			break;
		}
		return string.Equals(a, b, StringComparison.Ordinal);
	}

	internal static bool MatchesHasValuesModel(HasValuesModel hasValuesModel, HasValuesModel hasValuesModel2)
	{
		if ((hasValuesModel.Type == BoosterX.UI.ObjectMode.Integer && hasValuesModel2.Type == BoosterX.UI.ObjectMode.Float) || (hasValuesModel.Type == BoosterX.UI.ObjectMode.Float && hasValuesModel2.Type == BoosterX.UI.ObjectMode.Integer))
		{
			return HasValuesModel.CalculateValueObjectMode(hasValuesModel.Type, hasValuesModel.Value, hasValuesModel2.Value) == 0;
		}
		if (hasValuesModel.Type != hasValuesModel2.Type)
		{
			return false;
		}
		return hasValuesModel.Equals(hasValuesModel2);
	}
}
