using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class ActionManager
{
	private CatalogIdModelManager _catalogIdModelManager;

	private Action _callback;

	private string _text = string.Empty;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private string _text4 = string.Empty;

	private string _text5 = string.Empty;

	private IReadOnlyList<FieldModel> _items = Array.Empty<FieldModel>();

	private string _text6 = string.Empty;

	public CatalogIdModelManager GetCatalogIdModelManager()
	{
		return _catalogIdModelManager;
	}

	public void SetCatalogIdModelManager(CatalogIdModelManager catalogIdModelManager)
	{
		_catalogIdModelManager = catalogIdModelManager;
	}

	public Action GetAction()
	{
		return _callback;
	}

	public void SetAction(Action callback)
	{
		_callback = callback;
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

	public string GetText3()
	{
		return _text3;
	}

	public void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	public void SetText4(string value)
	{
		_text5 = value;
	}

	public IReadOnlyList<FieldModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetFieldModel(IReadOnlyList<FieldModel> items)
	{
		_items = items;
	}

	public string GetText6()
	{
		return _text6;
	}

	public void SetText5(string value)
	{
		_text6 = value;
	}
}
