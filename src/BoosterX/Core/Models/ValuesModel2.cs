using System;
using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class ValuesModel2
{
	public Dictionary<string, KindModel2> Values { get; set; } = new Dictionary<string, KindModel2>(StringComparer.OrdinalIgnoreCase);


	public Dictionary<string, ValuesModel2> SubKeys { get; set; } = new Dictionary<string, ValuesModel2>(StringComparer.OrdinalIgnoreCase);

}
