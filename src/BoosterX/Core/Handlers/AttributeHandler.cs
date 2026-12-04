using System;
using System.Collections.Generic;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class AttributeHandler : IAttributeProvider
{
	private readonly object _syncRoot;

	public AttributeHandler(object value)
	{
		ValidationUtils.ArgumentNotNull(value, "attributeProvider");
		_syncRoot = value;
	}

	public IList<Attribute> ResolveAttribute(bool enabled)
	{
		return ReflectionUtils.ResolveAttribute(_syncRoot, null, enabled);
	}

	IList<Attribute> IAttributeProvider.ResolveAttribute(bool enabled)
	{

		return this.ResolveAttribute(enabled);
	}

	public IList<Attribute> ResolveAttribute2(Type type, bool flag)
	{
		return ReflectionUtils.ResolveAttribute(_syncRoot, type, flag);
	}

	IList<Attribute> IAttributeProvider.ResolveAttribute2(Type type, bool flag)
	{

		return this.ResolveAttribute2(type, flag);
	}
}
