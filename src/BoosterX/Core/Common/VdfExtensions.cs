using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal static class VdfExtensions
{
	internal static BoosterX.Core.ValueModel<IReadOnlyDictionary<TKey, TValue>> ResolveValueModel<TKey, TValue>(ChildrenModel childrenModel, string text, Func<string, TKey> selector, Func<FormatProviderHandler, TValue> selector2, IEqualityComparer<TKey> equalityComparer)
	{
		ChildrenModel childrenModel11 = ResolveChildrenModel(childrenModel, text);
		if (childrenModel11 == null)
		{
			return ErrorsModel.CreateValueModel((IReadOnlyDictionary<TKey, TValue>)ImmutableDictionary<TKey, TValue>.Empty);
		}
		return ErrorsModel.ResolveValueModel3(childrenModel11.Children.Select(delegate(ChildrenModel childrenModel10)
		{
			BoosterX.Core.ValueModel<TKey> valueModel = ErrorsModel.ResolveValueModel(() => selector(childrenModel10.Name), null);
			BoosterX.Core.ValueModel<TValue> valueModel2 = ResolveValueModelFormatProviderHandler(childrenModel10.Value, selector2);
			ErrorsModel errorsModel = ErrorsModel.CreateErrorsModel(new ErrorsModel[2] { valueModel, valueModel2 });
			return errorsModel.Validate() ? errorsModel.CreateValueModel<KeyValuePair<TKey, TValue>>() : ErrorsModel.CreateValueModel(new KeyValuePair<TKey, TValue>(valueModel.Value, valueModel2.Value));
		}).ToArray()).ResolveValueModel((IEnumerable<KeyValuePair<TKey, TValue>> items11) => ErrorsModel.CreateValueModel((IReadOnlyDictionary<TKey, TValue>)items11.ToDictionary((KeyValuePair<TKey, TValue> keyValuePair18) => keyValuePair18.Key, (KeyValuePair<TKey, TValue> keyValuePair19) => keyValuePair19.Value, equalityComparer)));
	}

	private static BoosterX.Core.ValueModel<T> ResolveValueModelFormatProviderHandler<T>(FormatProviderHandler formatProviderHandler, Func<FormatProviderHandler, T> selector)
	{
		return ErrorsModel.ResolveValueModel(() => selector(formatProviderHandler), (Exception exception6) => new CustomMessageModel("Unable to parse value!", exception6));
	}

	internal static BoosterX.Core.ValueModel<T> ResolveValueModelChildrenModel<T>(ChildrenModel childrenModel, ChildrenModel childrenModel2, Func<FormatProviderHandler, T> selector)
	{
		return ErrorsModel.ResolveValueModel(() => selector(childrenModel.Value), (Exception exception3) => new CustomMessageModel("Unable to parse value of child object!", exception3).ResolveMessageModel4("ChildObjectName", childrenModel.Name).ResolveMessageModel4("ParentObjectName", childrenModel2.Name));
	}

	internal static ChildrenModel ResolveChildrenModel(ChildrenModel childrenModel, string text)
	{
		if (childrenModel == null)
		{
			return null;
		}
		ChildrenModel childrenModel9 = childrenModel.Children.FirstOrDefault((ChildrenModel childrenModel8) => childrenModel8.Name.Equals(text, StringComparison.OrdinalIgnoreCase));
		if (childrenModel9 == null && Debugger.IsLogging())
		{
			Debugger.Log(0, Debugger.DefaultCategory, "Optional child object " + text + " was not found in " + childrenModel.Name);
		}
		return childrenModel9;
	}

	internal static BoosterX.Core.ValueModel<T> ResolveValueModel2<T>(ChildrenModel childrenModel, string text, Func<FormatProviderHandler, T> selector, T item4)
	{
		ChildrenModel childrenModel2 = ResolveChildrenModel(childrenModel, text);
		if (childrenModel2 != null)
		{
			return ResolveValueModelChildrenModel(childrenModel2, childrenModel, selector);
		}
		return ErrorsModel.CreateValueModel(item4);
	}

	internal static BoosterX.Core.ValueModel<ChildrenModel> ResolveValueModel3(ChildrenModel childrenModel, string text)
	{
		ChildrenModel childrenModel2 = ResolveChildrenModel(childrenModel, text);
		if (childrenModel2 == null)
		{
			return ErrorsModel.CreateValueModelMessageModel4<ChildrenModel>(new MessageModel4("Unable to find required child object by name in parent!").ResolveMessageModel4("ChildObjectName", text).ResolveMessageModel4("ParentObjectName", childrenModel.Name));
		}
		return ErrorsModel.CreateValueModel(childrenModel2);
	}

	internal static BoosterX.Core.ValueModel<T> ResolveValueModel4<T>(ChildrenModel childrenModel, string text, Func<FormatProviderHandler, T> selector)
	{
		return ResolveValueModel3(childrenModel, text).ResolveValueModel((ChildrenModel childrenModel13) => ResolveValueModelChildrenModel(childrenModel13, childrenModel, selector));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static byte ResolveByte(FormatProviderHandler formatProviderHandler)
	{
		return byte.Parse(FormatText(formatProviderHandler), CultureInfo.InvariantCulture);
	}

	internal static bool Matches(FormatProviderHandler formatProviderHandler)
	{
		string a = FormatText(formatProviderHandler);
		if (string.Equals(a, "0", StringComparison.Ordinal))
		{
			return false;
		}
		if (!string.Equals(a, "1", StringComparison.Ordinal))
		{
			throw new FormatException($"Unable to parse '{formatProviderHandler}' as a boolean!");
		}
		return true;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static uint CalculateValue(FormatProviderHandler formatProviderHandler)
	{
		return uint.Parse(FormatText(formatProviderHandler), CultureInfo.InvariantCulture);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static ulong CalculateValueFormatProviderHandler(FormatProviderHandler formatProviderHandler)
	{
		return ulong.Parse(FormatText(formatProviderHandler), CultureInfo.InvariantCulture);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static string FormatText(FormatProviderHandler formatProviderHandler)
	{
		return formatProviderHandler.FormatText(CultureInfo.InvariantCulture);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static DateTimeOffset ResolveDateTimeOffset(FormatProviderHandler formatProviderHandler)
	{
		return DateTimeOffset.FromUnixTimeSeconds(CalculateValue(formatProviderHandler));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static SteamId ResolveSteamId(FormatProviderHandler formatProviderHandler)
	{
		return SteamId.Create(CalculateValueFormatProviderHandler(formatProviderHandler));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static DefaultValueRecord4 ResolveDefaultValueRecord4(FormatProviderHandler formatProviderHandler)
	{
		return DefaultValueRecord4.Create(CalculateValue(formatProviderHandler));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static DefaultValueRecord3 ResolveDefaultValueRecord3(FormatProviderHandler formatProviderHandler)
	{
		return DefaultValueRecord3.Create(CalculateValue(formatProviderHandler));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static DefaultValueRecord2 ResolveDefaultValueRecord2(FormatProviderHandler formatProviderHandler)
	{
		return DefaultValueRecord2.Create(CalculateValueFormatProviderHandler(formatProviderHandler));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static DefaultValueRecord6 ResolveDefaultValueRecord6(FormatProviderHandler formatProviderHandler)
	{
		return DefaultValueRecord6.Create(CalculateValueFormatProviderHandler(formatProviderHandler));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static UInt64Manager ResolveUInt64Manager(FormatProviderHandler formatProviderHandler)
	{
		return UInt64Manager.Create(CalculateValueFormatProviderHandler(formatProviderHandler));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static ValueRecord4 ResolveValueRecord4(FormatProviderHandler formatProviderHandler)
	{
		return FormatText(formatProviderHandler);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal static AbsolutePath ResolveAbsolutePath(FormatProviderHandler formatProviderHandler, ICoreItem34Provider coreItem34Provider)
	{
		return coreItem34Provider.CreateAbsolutePath(FormatText(formatProviderHandler));
	}
}
