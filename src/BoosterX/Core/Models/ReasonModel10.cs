namespace BoosterX.Core;

internal sealed class ReasonModel10
{
	private bool _flag;

	private ScalarModel2 _scalarModel2;

	public string Reason { get; set; } = string.Empty;


	public bool GetFlag()
	{
		return _flag;
	}

	public void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public ScalarModel2 GetScalarModel2()
	{
		return _scalarModel2;
	}

	public void SetScalarModel2(ScalarModel2 scalarModel2)
	{
		_scalarModel2 = scalarModel2;
	}

	internal static ReasonModel10 Create(string value)
	{
		ReasonModel10 reasonModel = new ReasonModel10();
		reasonModel.SetFlag(enabled: false);
		reasonModel.Reason = value;
		return reasonModel;
	}
}
