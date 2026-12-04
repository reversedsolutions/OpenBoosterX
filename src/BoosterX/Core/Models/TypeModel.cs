using System.Collections;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class TypeModel : TypeModel5, IEnumerable<TypeModel5>, IEnumerable
{
	private readonly List<TypeModel5> _list = new List<TypeModel5>();

	public override NumberMode Type => NumberMode.Array;

	public void AddEntry(TypeModel5 typeModel5)
	{
		_list.Add(typeModel5);
		typeModel5.SetTypeModel5(this);
	}

	public IEnumerator<TypeModel5> GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	IEnumerator<TypeModel5> IEnumerable<TypeModel5>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
