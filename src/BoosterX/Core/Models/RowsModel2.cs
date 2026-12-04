using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class RowsModel2
{
	private List<CapturedAtModel> _items = new List<CapturedAtModel>();

	private int _number;

	private int _number2;

	public List<SectionKeyModel> Rows { get; set; } = new List<SectionKeyModel>();


	public int ChangedCount { get; set; }

	public List<CapturedAtModel> GetList()
	{
		return _items;
	}

	public void SetList(List<CapturedAtModel> items)
	{
		_items = items;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}
}
