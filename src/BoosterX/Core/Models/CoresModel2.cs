using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class CoresModel2
{
	private Guid _guid;

	private string _text = "AllCoreReadOnlyValidation";

	private string _text2 = "Windows";

	private string _text3 = "WindowsRuntimeValidated";

	private int? _nullable;

	private DateTime _dateTime;

	private DateTime _dateTime2;

	private string _text4;

	private ValidationEnvironmentModel _validationEnvironmentModel;

	private int _number;

	private IReadOnlyList<EventModel3> _items = Array.Empty<EventModel3>();

	private bool _flag;

	private bool _flag2;

	public PassedMode2 Status { get; set; }

	public IReadOnlyList<CoreModel5> Cores { get; set; } = Array.Empty<CoreModel5>();


	public Guid GetGuid()
	{
		return _guid;
	}

	public void SetGuid(Guid id)
	{
		_guid = id;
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

	public int? GetNullable()
	{
		return _nullable;
	}

	public void SetInt32(int? value)
	{
		_nullable = value;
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

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public ValidationEnvironmentModel GetValidationEnvironmentModel()
	{
		return _validationEnvironmentModel;
	}

	public void SetValidationEnvironmentModel(ValidationEnvironmentModel validationEnvironmentModel)
	{
		_validationEnvironmentModel = validationEnvironmentModel;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public IReadOnlyList<EventModel3> GetReadOnlyList()
	{
		return _items;
	}

	public void SetEventModel3(IReadOnlyList<EventModel3> items)
	{
		_items = items;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public void SetFlagBoolean(bool enabled)
	{
		_flag2 = enabled;
	}

	public int CalculateValue()
	{
		return 0;
	}

	public TimeSpan GetTimeSpan()
	{
		return GetDateTime2() - GetDateTime();
	}

	public int CreateInt32()
	{
		return Cores.Count(delegate(CoreModel5 coreModel53)
		{
			if (coreModel53.State == (State5)2)
			{
				PassedMode2? status = coreModel53.Status;
				return (status.GetValueOrDefault() == PassedMode2.Passed) & status.HasValue;
			}
			return false;
		});
	}

	public int CalculateValue2()
	{
		return Cores.SelectMany((CoreModel5 coreModel54) => coreModel54.Stages).Count((WorkloadPerformanceModel workloadPerfor5) => workloadPerfor5.Status == PassedMode2.Passed);
	}

	public int CreateInt322()
	{
		return Cores.Sum((CoreModel5 coreModel56) => coreModel56.Stages.Count + coreModel56.RemainingStages.Count);
	}

	public long CreateInt64()
	{
		return Cores.Sum((CoreModel5 coreModel57) => coreModel57.CalculationBlocksCompleted);
	}

	public int CreateInt323()
	{
		return Cores.Sum((CoreModel5 coreModel58) => coreModel58.CalculationErrorCount);
	}

	public float? GetSingle()
	{
		return Cores.Where((CoreModel5 coreModel59) => coreModel59.MaximumTemperatureCelsius.HasValue).Select((CoreModel5 coreModel510) => coreModel510.MaximumTemperatureCelsius).Max();
	}
}
