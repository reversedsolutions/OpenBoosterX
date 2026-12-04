using System;
using System.Collections.Generic;
using BoosterX.Modules.AppFeatures.Modules.EventX.Core;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class KnowledgeModel
{
	private EventXSeverity _eventXSeverity;

	private KnowledgeKind _knowledgeKind;

	private string _text;

	private int _number;

	private string _text2;

	private string _text3;

	private string _text4;

	private string _text5;

	private string _text6;

	private string _text7;

	private int _number2;

	private DateTime _dateTime;

	private DateTime _dateTime2;

	private bool _flag;

	private ByteManager3 _byteManager3;

	private IReadOnlyList<ByteManager3> _items = Array.Empty<ByteManager3>();

	private ServersModel _serversModel;

	public ApplicationCrashMode Type { get; set; }

	public CategoryModel Knowledge { get; set; }

	public EventXSeverity GetEventXSeverity()
	{
		return _eventXSeverity;
	}

	public void SetEventXSeverity(EventXSeverity eventXSeverity)
	{
		_eventXSeverity = eventXSeverity;
	}

	public KnowledgeKind GetKnowledgeKind()
	{
		return _knowledgeKind;
	}

	public void SetKnowledgeKind(KnowledgeKind knowledgeKind)
	{
		_knowledgeKind = knowledgeKind;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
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

	public string GetText6()
	{
		return _text6;
	}

	public void SetText5(string value)
	{
		_text6 = value;
	}

	public string GetText7()
	{
		return _text7;
	}

	public void SetText6(string value)
	{
		_text7 = value;
	}

	public int GetNumber2()
	{
		return _number2;
	}

	public void SetNumberInt32(int value)
	{
		_number2 = value;
	}

	public DateTime GetDateTime()
	{
		return _dateTime;
	}

	public void SetDateTime(DateTime timestamp)
	{
		_dateTime = timestamp;
	}

	public DateTime GetDateTime2()
	{
		return _dateTime2;
	}

	public void SetDateTime2(DateTime timestamp)
	{
		_dateTime2 = timestamp;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public ByteManager3 GetByteManager3()
	{
		return _byteManager3;
	}

	public void SetByteManager3(ByteManager3 byteManager3)
	{
		_byteManager3 = byteManager3;
	}

	public IReadOnlyList<ByteManager3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetByteManager32(IReadOnlyList<ByteManager3> items)
	{
		_items = items;
	}

	public ServersModel GetServersModel()
	{
		return _serversModel;
	}

	public void SetServersModel(ServersModel serversModel)
	{
		_serversModel = serversModel;
	}

	public bool Validate()
	{
		if (GetNumber2() < 10)
		{
			if (GetNumber2() >= 3)
			{
				return GetDateTime2() - GetDateTime() >= TimeSpan.FromMinutes(1.0);
			}
			return false;
		}
		return true;
	}
}
