using System;
using System.Collections.Generic;
using System.Linq;

namespace BoosterX.Core;

internal sealed class ScopeModel4
{
	private PptMode _pptMode;

	private IReadOnlyList<ProtocolKnownMode> _items = Array.Empty<ProtocolKnownMode>();

	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	public CSummitCPUModeManager2 Scope { get; set; }

	public PptMode GetPptMode()
	{
		return _pptMode;
	}

	public void SetPptMode(PptMode pptMode)
	{
		_pptMode = pptMode;
	}

	public IReadOnlyList<ProtocolKnownMode> GetReadOnlyList()
	{
		return _items;
	}

	public void SetProtocolKnownMode(IReadOnlyList<ProtocolKnownMode> items)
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

	public bool ContainsItem()
	{
		return GetReadOnlyList().Contains(ProtocolKnownMode.RuntimeHardwareQualified);
	}

	public bool ContainsItem2()
	{
		return GetReadOnlyList().Contains(ProtocolKnownMode.RepresentativeHardwareCorroborated);
	}

	public bool ContainsItem3()
	{
		return GetReadOnlyList().Contains(ProtocolKnownMode.ProtocolTransferQualified);
	}

	public bool ContainsItem4()
	{
		return GetReadOnlyList().Contains(ProtocolKnownMode.ProductEnabled);
	}

	public bool ContainsItem5()
	{
		return GetReadOnlyList().Contains(ProtocolKnownMode.AutoTuneEligible);
	}

	public bool ContainsItem6()
	{
		return GetReadOnlyList().Contains(ProtocolKnownMode.StartupEligible);
	}

	public bool ContainsItem7()
	{
		return GetReadOnlyList().Contains(ProtocolKnownMode.BiosPersistenceQualified);
	}

	internal string GetText5()
	{
		if (GetReadOnlyList().Count != 0)
		{
			return string.Join("+", GetReadOnlyList().Select((ProtocolKnownMode protocolKnownM3) => protocolKnownM3.ToString()));
		}
		return "none";
	}
}
