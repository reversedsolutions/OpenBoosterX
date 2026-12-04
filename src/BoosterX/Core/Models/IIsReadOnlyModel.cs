using System.Collections;

namespace BoosterX.Core;

internal interface IIsReadOnlyModel : IEnumerable, IList, ICollection
{
	object Value { get; }
}
