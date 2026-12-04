using System;
using System.Dynamic;
using System.Runtime.CompilerServices;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class TypeKeyedCollectionManager : JsonConverterJsonContract
{
	private readonly TypeKeyedCollection _typeKeyedCollection;

	private readonly BoosterX.Core.ConcurrentDictionaryEntry<string, CallSite<Func<CallSite, object, object>>> _concurrentDictionaryEntry = new BoosterX.Core.ConcurrentDictionaryEntry<string, CallSite<Func<CallSite, object, object>>>(CreateCallSite);

	private readonly BoosterX.Core.ConcurrentDictionaryEntry<string, CallSite<Func<CallSite, object, object, object>>> _concurrentDictionaryEntry2 = new BoosterX.Core.ConcurrentDictionaryEntry<string, CallSite<Func<CallSite, object, object, object>>>(CreateCallSiteString);

	public Func<string, string> String { get; set; }

	public TypeKeyedCollectionManager(Type type)
		: base(type)
	{
		_jsonContractKind2 = (JsonContractKind2)6;
		_typeKeyedCollection = new TypeKeyedCollection(GetType());
	}

	public TypeKeyedCollection GetTypeKeyedCollection()
	{
		return _typeKeyedCollection;
	}

	private static CallSite<Func<CallSite, object, object>> CreateCallSite(string value)
	{
		return CallSite<Func<CallSite, object, object>>.Create(new CustomGetMemberBinder((GetMemberBinder)DynamicMetaObjectProviderExtensions.SubEntry.ResolveCallSiteBinder(value, typeof(DynamicMetaObjectProviderExtensions))));
	}

	private static CallSite<Func<CallSite, object, object, object>> CreateCallSiteString(string value)
	{
		return CallSite<Func<CallSite, object, object, object>>.Create(new CustomSetMemberBinder((SetMemberBinder)DynamicMetaObjectProviderExtensions.SubEntry.ResolveCallSiteBinderString(value, typeof(DynamicMetaObjectProviderExtensions))));
	}

	internal bool TryGetValue(IDynamicMetaObjectProvider dynamicMetaObjectProvider, string text, out object obj2)
	{
		ValidationUtils.ArgumentNotNull(dynamicMetaObjectProvider, "dynamicProvider");
		CallSite<Func<CallSite, object, object>> callSite = _concurrentDictionaryEntry.Compute(text);
		object obj3 = callSite.Target(callSite, dynamicMetaObjectProvider);
		if (obj3 != CustomExpressionVisitor._syncRoot)
		{
			obj2 = obj3;
			return true;
		}
		obj2 = null;
		return false;
	}

	internal bool IsValidDynamicMetaObjectProvider(IDynamicMetaObjectProvider dynamicMetaObjectProvider, string text, object obj2)
	{
		ValidationUtils.ArgumentNotNull(dynamicMetaObjectProvider, "dynamicProvider");
		CallSite<Func<CallSite, object, object, object>> callSite = _concurrentDictionaryEntry2.Compute(text);
		return callSite.Target(callSite, dynamicMetaObjectProvider, obj2) != CustomExpressionVisitor._syncRoot;
	}
}
