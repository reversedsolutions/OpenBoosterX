namespace BoosterX.Core;

internal sealed class ManifestVersionDtoManager
{
	private Int64Handler3 _int64Handler3;

	private string _text;

	private ManifestVersionDto2 _manifestVersionDto2;

	private PolicyRevisionDto2 _policyRevisionDto2;

	private SummaryModel _summaryModel;

	public Int64Handler3 GetInt64Handler3()
	{
		return _int64Handler3;
	}

	public void SetInt64Handler3(Int64Handler3 int64Handler3)
	{
		_int64Handler3 = int64Handler3;
	}

	public string GetText()
	{
		return _text;
	}

	public void SetText(string value)
	{
		_text = value;
	}

	public ManifestVersionDto2 GetManifestVersionDto2()
	{
		return _manifestVersionDto2;
	}

	public void SetManifestVersionDto2(ManifestVersionDto2 manifestVersionDto2)
	{
		_manifestVersionDto2 = manifestVersionDto2;
	}

	public PolicyRevisionDto2 GetPolicyRevisionDto2()
	{
		return _policyRevisionDto2;
	}

	public void SetPolicyRevisionDto2(PolicyRevisionDto2 policyRevisionDto2)
	{
		_policyRevisionDto2 = policyRevisionDto2;
	}

	public SummaryModel GetSummaryModel()
	{
		return _summaryModel;
	}

	public void SetSummaryModel(SummaryModel summaryModel)
	{
		_summaryModel = summaryModel;
	}
}
