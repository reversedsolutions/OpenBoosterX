using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class CSummitCPUModeManager2
{
	private IReadOnlyList<CSummitCPUMode> _items = Array.Empty<CSummitCPUMode>();

	private IReadOnlyList<string> _readOnlyList2 = Array.Empty<string>();

	private IReadOnlyList<string> _readOnlyList3 = Array.Empty<string>();

	private string _text;

	private string _text2 = "1.3.0";

	private string _text3 = "1.3.0";

	private string _text4 = "20260918_ryzen-master-contract-db/bundle_v1.3.0";

	public IReadOnlyList<CSummitCPUMode> GetReadOnlyList()
	{
		return _items;
	}

	public void SetCSummitCPUMode(IReadOnlyList<CSummitCPUMode> items)
	{
		_items = items;
	}

	public IReadOnlyList<string> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_readOnlyList2 = items;
	}

	public IReadOnlyList<string> GetReadOnlyList3()
	{
		return _readOnlyList3;
	}

	public void SetString2(IReadOnlyList<string> items)
	{
		_readOnlyList3 = items;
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

	internal bool ContainsItem(CSummitCPUMode cSummitCPUMode)
	{
		return GetReadOnlyList().Contains(cSummitCPUMode);
	}

	internal bool CreateBoolean(CSummitCPUMode cSummitCPUMode)
	{
		return GetReadOnlyList2().Any((string value2) => value2.StartsWith(cSummitCPUMode.ToString(), StringComparison.Ordinal));
	}
}
