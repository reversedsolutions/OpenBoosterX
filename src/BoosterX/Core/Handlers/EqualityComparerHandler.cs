using System;
using System.Collections.Generic;
using BoosterX.Modules.Common.Utils.GameFinder;

namespace BoosterX.Core;

internal abstract class EqualityComparerHandler<T, T1> : CoreItem28 where T : class, IDisplayNameModel
{
	public abstract IEqualityComparer<T1> Items { get; }

	public abstract Func<T, T1> CreateDisplayNameModel14();

	public override IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<IDisplayNameModel, ErrorMessage>> CreateOneOf()
	{
		foreach (BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, ErrorMessage> item in GetOneOf())
		{
			yield return item.CreateOneOf((Func<T, IDisplayNameModel>)((T item3) => item3));
		}
	}

	public abstract IEnumerable<BoosterX.Modules.Common.Utils.GameFinder.OneOf<T, ErrorMessage>> GetOneOf();

	public IReadOnlyDictionary<T1, T> TryResolve(out ErrorMessage[] errorMessageArray)
	{
		(T[], ErrorMessage[]) tuple = GetOneOf().ResolveValueTuple();
		T[] item5 = tuple.Item1;
		ErrorMessage[] item6 = tuple.Item2;
		errorMessageArray = item6;
		return item5.ResolveReadOnlyDictionary(CreateDisplayNameModel14(), (T item4) => item4, Items ?? EqualityComparer<T1>.Default);
	}

	public T TryResolve2(T1 item, out ErrorMessage[] errorMessageArray)
	{
		if (!TryResolve(out errorMessageArray).TryGetValue(item, out var value))
		{
			return null;
		}
		return value;
	}
}
