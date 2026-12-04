using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal interface IAttributeProvider
{
	IList<Attribute> ResolveAttribute(bool enabled);

	IList<Attribute> ResolveAttribute2(Type type, bool flag);
}
