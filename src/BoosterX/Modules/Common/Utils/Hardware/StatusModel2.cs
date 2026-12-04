using BoosterX.Core;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;
using BoosterX.UI;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class StatusModel2
{
	private AmdPboControl _amdPboControl;

	private int _number;

	private RyzenSmuCommandStatus? _ryzenSmuCommandStatus;

	private RyzenSmuResponseStatus? _ryzenSmuResponseStatus;

	private NotApplicableMode2 _notApplicableMode2;

	private string _text;

	public BlockedMode3 Status { get; set; }

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public int GetNumber()
	{
		return _number;
	}

	public void SetNumber(int value)
	{
		_number = value;
	}

	public RyzenSmuCommandStatus? GetNullable()
	{
		return _ryzenSmuCommandStatus;
	}

	public void SetRyzenSmuCommandStatus(RyzenSmuCommandStatus? ryzenSmuCommandStatus)
	{
		_ryzenSmuCommandStatus = ryzenSmuCommandStatus;
	}

	public RyzenSmuResponseStatus? GetNullable2()
	{
		return _ryzenSmuResponseStatus;
	}

	public void SetRyzenSmuResponseStatus(RyzenSmuResponseStatus? ryzenSmuResponseStatus)
	{
		_ryzenSmuResponseStatus = ryzenSmuResponseStatus;
	}

	public NotApplicableMode2 GetNotApplicableMode2()
	{
		return _notApplicableMode2;
	}

	public void SetNotApplicableMode2(NotApplicableMode2 notApplicableMode2)
	{
		_notApplicableMode2 = notApplicableMode2;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}
}
