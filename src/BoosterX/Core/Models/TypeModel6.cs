using System.Collections;
using System.Collections.Generic;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class TypeModel6 : TypeModel5, IEnumerable, IEnumerable<NameModel12>
{
	private readonly List<NameModel12> _list = new List<NameModel12>();

	public override NumberMode Type => NumberMode.Object;

	public void AddEntry(string value, TypeModel5 typeModel5)
	{
		_list.Add(new NameModel12
		{
			Name = new CustomValueModel3(value, flag: false),
			Value = typeModel5
		});
		typeModel5.SetTypeModel5(this);
	}

	public IEnumerator<NameModel12> GetEnumerator()
	{
		return _list.GetEnumerator();
	}

	IEnumerator<NameModel12> IEnumerable<NameModel12>.GetEnumerator()
	{

		return this.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
