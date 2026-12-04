using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class KeyModel
{
	private AmdPboControl? _amdPboControl;

	private int? _nullable2;

	private KeyKind _keyKind;

	public string Key { get; set; }

	public string Detail { get; set; }

	public AmdPboControl? GetNullable()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl? amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public int? GetNullable2()
	{
		return _nullable2;
	}

	public void SetInt32(int? value)
	{
		_nullable2 = value;
	}

	public KeyKind GetKeyKind()
	{
		return _keyKind;
	}

	public void SetKeyKind(KeyKind keyKind)
	{
		_keyKind = keyKind;
	}
}
