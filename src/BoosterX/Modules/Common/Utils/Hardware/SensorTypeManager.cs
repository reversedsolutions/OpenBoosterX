using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Core;
using LibreHardwareMonitor.Hardware;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class SensorTypeManager
{
	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly string _text4;

	private readonly string _text5;

	private readonly string _text6;

	private readonly string _text7;

	private readonly SensorType _sensorType;

	private readonly float? _nullable;

	private readonly bool _flag;

	private readonly float? _nullable2;

	private readonly float? _nullable3;

	private readonly float? _nullable4;

	private readonly float? _nullable5;

	private readonly IReadOnlyList<NameModel8> _items;

	private readonly IReadOnlyList<uint> _readOnlyList2;

	internal SensorTypeManager(string value, string text, string text2, string text3, string text4, string text5, string text6, SensorType sensorType, float? amount8, bool flag9, float? amount10, float? amount11, float? amount12, float? amount13, IReadOnlyList<NameModel8> items, IReadOnlyList<uint> items2 = null)
	{
		_text = value;
		_text2 = text;
		_text3 = text2;
		_text4 = text3;
		_text5 = text4;
		_text6 = text5;
		_text7 = text6;
		_sensorType = sensorType;
		_nullable = amount8;
		_flag = flag9;
		_nullable2 = amount10;
		_nullable3 = amount11;
		_nullable4 = amount12;
		_nullable5 = amount13;
		_items = items;
		_readOnlyList2 = Array.AsReadOnly((items2 ?? Array.Empty<uint>()).ToArray());
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal string GetText3()
	{
		return _text3;
	}

	internal string GetText4()
	{
		return _text4;
	}

	internal string GetText5()
	{
		return _text5;
	}

	internal string GetText6()
	{
		return _text6;
	}

	internal string GetText7()
	{
		return _text7;
	}

	internal SensorType GetSensorType()
	{
		return _sensorType;
	}

	internal float? GetNullable()
	{
		return _nullable;
	}

	internal bool GetFlag()
	{
		return _flag;
	}

	internal float? GetNullable2()
	{
		return _nullable2;
	}

	internal float? GetNullable3()
	{
		return _nullable3;
	}

	internal float? GetNullable4()
	{
		return _nullable4;
	}

	internal float? GetNullable5()
	{
		return _nullable5;
	}

	internal IReadOnlyList<NameModel8> GetReadOnlyList()
	{
		return _items;
	}

	internal IReadOnlyList<uint> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}
}
