using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class AmdFirmwareSaveService2
{
	private BlockedMode _blockedMode;

	private string _text = string.Empty;

	private SuccessModel2 _successModel2;

	private IntentRecordedMode? _intentRecordedMode;

	private bool _flag;

	private bool _flag2;

	private string _text2 = string.Empty;

	private string _text3 = string.Empty;

	private IReadOnlyList<FieldModel> _items = Array.Empty<FieldModel>();

	private IReadOnlyList<FieldModel> _readOnlyList2 = Array.Empty<FieldModel>();

	private IReadOnlyList<string> _readOnlyList3 = Array.Empty<string>();

	private string _text4 = string.Empty;

	public string Reason { get; set; } = string.Empty;


	public BlockedMode GetBlockedMode()
	{
		return _blockedMode;
	}

	public void SetBlockedMode(BlockedMode blockedMode)
	{
		_blockedMode = blockedMode;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public SuccessModel2 GetSuccessModel2()
	{
		return _successModel2;
	}

	public void SetSuccessModel2(SuccessModel2 successModel2)
	{
		_successModel2 = successModel2;
	}

	public IntentRecordedMode? GetNullable()
	{
		return _intentRecordedMode;
	}

	public void SetIntentRecordedMode(IntentRecordedMode? intentRecordedMode)
	{
		_intentRecordedMode = intentRecordedMode;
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

	public IReadOnlyList<FieldModel> GetReadOnlyList()
	{
		return _items;
	}

	public void SetFieldModel(IReadOnlyList<FieldModel> items)
	{
		_items = items;
	}

	public IReadOnlyList<FieldModel> GetReadOnlyList2()
	{
		return _readOnlyList2;
	}

	public void SetFieldModel2(IReadOnlyList<FieldModel> items)
	{
		_readOnlyList2 = items;
	}

	public IReadOnlyList<string> GetReadOnlyList3()
	{
		return _readOnlyList3;
	}

	public void SetString(IReadOnlyList<string> items)
	{
		_readOnlyList3 = items;
	}

	public string GetText4()
	{
		return _text4;
	}

	public void SetText3(string value)
	{
		_text4 = value;
	}

	public bool Validate()
	{
		return true;
	}

	internal static AmdFirmwareSaveService2 Create(string value, StateModel13 stateModel13)
	{
		AppLogger.Info("[AmdFirmwareSave] phase=Admission; result=Blocked; reason=" + value + "; exit_code=; dispatched=False; verification=NotStarted; journal=Unchanged");
		AmdFirmwareSaveService2 amdFirmwareSaveService = new AmdFirmwareSaveService2();
		amdFirmwareSaveService.SetBlockedMode(BlockedMode.Blocked);
		amdFirmwareSaveService.SetText("Admission");
		amdFirmwareSaveService.Reason = value;
		object obj;
		if (stateModel13 != null)
		{
			obj = stateModel13.GetReadOnlyList();
			if (obj != null)
			{
				goto IL_004c;
			}
		}
		obj = Array.Empty<FieldModel>();
		goto IL_004c;
		IL_004c:
		amdFirmwareSaveService.SetFieldModel((IReadOnlyList<FieldModel>)obj);
		return amdFirmwareSaveService;
	}
}
