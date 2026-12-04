using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class DictionaryManager5
{
	private Dictionary<int, int> _dictionary = new Dictionary<int, int>();

	private Dictionary<string, Queue<TargetWheaMode>> _dictionary2 = new Dictionary<string, Queue<TargetWheaMode>>();

	private Dictionary<string, Queue<TargetWheaMode>> _dictionary3 = new Dictionary<string, Queue<TargetWheaMode>>();

	private HashSet<string> _hashSet = new HashSet<string>();

	private List<DoubleHandler7> _items = new List<DoubleHandler7>();

	private int? _nullable;

	private double _amount = 300.0;

	public Dictionary<int, int> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(Dictionary<int, int> map)
	{
		_dictionary = map;
	}

	public Dictionary<string, Queue<TargetWheaMode>> GetDictionary2()
	{
		return _dictionary2;
	}

	public void SetDictionary2(Dictionary<string, Queue<TargetWheaMode>> map)
	{
		_dictionary2 = map;
	}

	public Dictionary<string, Queue<TargetWheaMode>> GetDictionary3()
	{
		return _dictionary3;
	}

	public void SetDictionary3(Dictionary<string, Queue<TargetWheaMode>> map)
	{
		_dictionary3 = map;
	}

	public HashSet<string> GetHashSet()
	{
		return _hashSet;
	}

	public void SetString(HashSet<string> set)
	{
		_hashSet = set;
	}

	public List<DoubleHandler7> GetList()
	{
		return _items;
	}

	public void SetDoubleHandler7(List<DoubleHandler7> items)
	{
		_items = items;
	}

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetNullable(int? value)
	{
		_nullable = value;
	}

	public double GetAmount()
	{
		return _amount;
	}

	public void SetAmount(double value)
	{
		_amount = value;
	}

	internal static DictionaryManager5 Create()
	{
		DictionaryManager5 dictionaryManager = new DictionaryManager5();
		dictionaryManager.SetDictionary(new Dictionary<int, int>
		{
			[0] = -25,
			[1] = -20,
			[2] = -30,
			[3] = -22,
			[4] = -18,
			[5] = -27,
			[6] = -20,
			[7] = -24
		});
		return dictionaryManager;
	}
}
