using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class DetailModel2
{
	private AmdPboControl _amdPboControl;

	private NotApplicableMode2 _notApplicableMode2;

	private uint? _nullable;

	private uint? _nullable2;

	private double? _nullable3;

	private string _text;

	public string Detail { get; set; }

	public AmdPboControl GetAmdPboControl()
	{
		return _amdPboControl;
	}

	public void SetAmdPboControl(AmdPboControl amdPboControl)
	{
		_amdPboControl = amdPboControl;
	}

	public NotApplicableMode2 GetNotApplicableMode2()
	{
		return _notApplicableMode2;
	}

	public void SetNotApplicableMode2(NotApplicableMode2 notApplicableMode2)
	{
		_notApplicableMode2 = notApplicableMode2;
	}

	public uint? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt32(uint? value)
	{
		_nullable = value;
	}

	public uint? GetNullable2()
	{
		return _nullable2;
	}

	public void SetUInt322(uint? value)
	{
		_nullable2 = value;
	}

	public double? GetNullable3()
	{
		return _nullable3;
	}

	public void SetDouble(double? value)
	{
		_nullable3 = value;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	internal static DetailModel2 Create(AmdPboControl amdPboControl)
	{
		DetailModel2 detailModel = new DetailModel2();
		detailModel.SetAmdPboControl(amdPboControl);
		detailModel.SetNotApplicableMode2(NotApplicableMode2.NotApplicable);
		detailModel.Detail = "NoIndependentGetter";
		return detailModel;
	}

	internal static DetailModel2 CreateAmdPboControl(AmdPboControl amdPboControl, string text)
	{
		DetailModel2 detailModel = new DetailModel2();
		detailModel.SetAmdPboControl(amdPboControl);
		detailModel.SetNotApplicableMode2(NotApplicableMode2.Unavailable);
		detailModel.Detail = text;
		return detailModel;
	}

	internal bool Validate()
	{
		return GetNotApplicableMode2() == NotApplicableMode2.Observed;
	}
}
