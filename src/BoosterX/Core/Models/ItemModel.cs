using System.Collections;
using System.Collections.Generic;

namespace BoosterX.Core;

internal interface ItemModel<out T> : IEnumerable, IEnumerable<T> where T : ParentModel
{
	BoosterX.Core.ItemModel<ParentModel> this[object key] { get; }
}
