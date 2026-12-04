using System;
using System.Collections.Generic;

namespace BoosterX.Core;

public sealed class ParentIdModelManager
{
	private List<ParentIdModel> _items = new List<ParentIdModel>();

	private Dictionary<string, ParentIdModel> _dictionary = new Dictionary<string, ParentIdModel>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, List<string>> _dictionary2 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, string> _dictionary3 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, List<string>> _dictionary4 = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

	private Dictionary<string, string> _dictionary5 = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private int _number;

	private int _number2;

	private int _number3;

	public List<ParentIdModel> GetList()
	{
		return _items;
	}

	public void SetList(List<ParentIdModel> items)
	{
		_items = items;
	}

	public Dictionary<string, ParentIdModel> GetDictionary()
	{
		return _dictionary;
	}

	public void SetDictionary(Dictionary<string, ParentIdModel> map)
	{
		_dictionary = map;
	}

	public Dictionary<string, List<string>> GetDictionary2()
	{
		return _dictionary2;
	}

	public void SetDictionary2(Dictionary<string, List<string>> map)
	{
		_dictionary2 = map;
	}

	public Dictionary<string, string> GetDictionary3()
	{
		return _dictionary3;
	}

	public void SetDictionary3(Dictionary<string, string> map)
	{
		_dictionary3 = map;
	}

	public Dictionary<string, List<string>> GetDictionary4()
	{
		return _dictionary4;
	}

	public void SetDictionary4(Dictionary<string, List<string>> map)
	{
		_dictionary4 = map;
	}

	public Dictionary<string, string> GetDictionary5()
	{
		return _dictionary5;
	}

	public void SetDictionary5(Dictionary<string, string> map)
	{
		_dictionary5 = map;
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

	public int GetNumber3()
	{
		return _number3;
	}

	public void SetNumber2(int value)
	{
		_number3 = value;
	}
}
