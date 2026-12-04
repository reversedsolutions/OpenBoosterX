using System.Collections;

namespace BoosterX.Core;

internal interface IKeysModel : IEnumerable, IDictionary, ICollection
{
	object Value { get; }
}
