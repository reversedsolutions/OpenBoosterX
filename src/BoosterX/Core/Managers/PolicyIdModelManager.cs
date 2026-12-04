using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class PolicyIdModelManager
{
	private PolicyIdModel _policyIdModel;

	private IReadOnlyList<ControlModelManager> _items = Array.Empty<ControlModelManager>();

	private string _text;

	private string _text2;

	public PolicyIdModel GetPolicyIdModel()
	{
		return _policyIdModel;
	}

	public void SetPolicyIdModel(PolicyIdModel policyIdModel)
	{
		_policyIdModel = policyIdModel;
	}

	public IReadOnlyList<ControlModelManager> GetReadOnlyList()
	{
		return _items;
	}

	public void SetControlModelManager(IReadOnlyList<ControlModelManager> items)
	{
		_items = items;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	public void SetTextString(string value)
	{
		_text2 = value;
	}

	public bool Validate()
	{
		return GetText() == null;
	}

	public int CalculateValue()
	{
		return GetReadOnlyList().Count;
	}
}
