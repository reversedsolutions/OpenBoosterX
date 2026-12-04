using System;
using System.Linq;

namespace BoosterX.Core;

internal sealed class TechnicalDetailsModel
{
	private string _text;

	private string _text2;

	private string _text3;

	private string _text4;

	private string _text5;

	private string _text6;

	private string _text7;

	private string _text8;

	public string Status { get; private set; }

	public string TechnicalDetails { get; private set; }

	internal static TechnicalDetailsModel Create(ReasonModel18 reasonModel18, ReasonModel15 reasonModel15, Func<string, string> selector)
	{
		PolicyRevisionDto4 policyRevisionDto = reasonModel18?.GetExecutablePathModel()?.GetManifestVersionDto()?.Identity;
		AdapterIndexDto2 adapterIndexDto = reasonModel18?.GetAdapterIndexDto2();
		object obj;
		if (reasonModel18 != null)
		{
			RawSchemaVersionDto rawSchemaVersionDto = reasonModel18.GetRawSchemaVersionDto();
			if (rawSchemaVersionDto != null)
			{
				obj = rawSchemaVersionDto.WorkloadFingerprint;
				if (obj != null)
				{
					goto IL_005a;
				}
			}
		}
		obj = policyRevisionDto?.Fingerprint;
		goto IL_005a;
		IL_005a:
		string text = (string)obj;
		TechnicalDetailsModel obj2 = new TechnicalDetailsModel
		{
			Status = ((reasonModel15 != null && reasonModel15.Validate()) ? selector("PcBenchmarkDiagnosticsPassed") : ((reasonModel18 == null || !reasonModel18.IsSupported) ? selector("PcBenchmarkDiagnosticsFailed") : selector("PcBenchmarkDiagnosticsEngineReady")))
		};
		string text2;
		if (reasonModel18 != null)
		{
			EngineVersionDto version = reasonModel18.Version;
			if (version != null)
			{
				text2 = version.EngineVersion;
				if (text2 != null)
				{
					goto IL_00d9;
				}
			}
		}
		if (policyRevisionDto != null)
		{
			text2 = policyRevisionDto.Engine;
			if (text2 != null)
			{
				goto IL_00d9;
			}
		}
		text2 = selector("PcBenchmarkUnavailable");
		goto IL_00d9;
		IL_016b:
		string text3;
		obj2.SetText2((string)text3);
		obj2.SetText3(string.IsNullOrWhiteSpace(text) ? selector("PcBenchmarkUnavailable") : (text.Substring(0, Math.Min(12, text.Length)) + "…"));
		obj2.SetText4(FormatText(adapterIndexDto?.D3d12, selector));
		obj2.SetText5(FormatText(adapterIndexDto?.TimestampQueries, selector));
		obj2.SetText6((adapterIndexDto == null) ? selector("PcBenchmarkUnavailable") : (adapterIndexDto.PresentDataEmbedded ? selector("PcBenchmarkAvailable") : selector("PcBenchmarkUnavailable")));
		obj2.SetText7((reasonModel15 == null) ? selector("PcBenchmarkNotRun") : (reasonModel15.Validate() ? selector("PcBenchmarkDiagnosticsPassed") : selector("PcBenchmarkDiagnosticsFailed")));
		obj2.TechnicalDetails = FormatTextReasonModel18(reasonModel18, reasonModel15);
		return obj2;
		IL_012e:
		string text4;
		obj2.SetTextString((string)text4);
		if (reasonModel18 != null)
		{
			RawSchemaVersionDto rawSchemaVersionDto2 = reasonModel18.GetRawSchemaVersionDto();
			if (rawSchemaVersionDto2 != null)
			{
				text3 = rawSchemaVersionDto2.ProtocolVersion;
				if (text3 != null)
				{
					goto IL_016b;
				}
			}
		}
		if (policyRevisionDto != null)
		{
			text3 = policyRevisionDto.Protocol;
			if (text3 != null)
			{
				goto IL_016b;
			}
		}
		text3 = selector("PcBenchmarkUnavailable");
		goto IL_016b;
		IL_00d9:
		obj2.SetText(text2);
		if (reasonModel18 != null)
		{
			EngineVersionDto version2 = reasonModel18.Version;
			if (version2 != null)
			{
				text4 = version2.EngineContractVersion;
				if (text4 != null)
				{
					goto IL_012e;
				}
			}
		}
		if (reasonModel18 != null)
		{
			ExecutablePathModel executablePathModel = reasonModel18.GetExecutablePathModel();
			if (executablePathModel != null)
			{
				BuildIdDto2 buildIdDto = executablePathModel.GetBuildIdDto2();
				if (buildIdDto != null)
				{
					text4 = buildIdDto.EngineContractVersion;
					if (text4 != null)
					{
						goto IL_012e;
					}
				}
			}
		}
		text4 = selector("PcBenchmarkUnavailable");
		goto IL_012e;
	}

	public string GetText()
	{
		return _text;
	}

	private void SetText(string value)
	{
		_text = value;
	}

	public string GetText2()
	{
		return _text2;
	}

	private void SetTextString(string value)
	{
		_text2 = value;
	}

	public string GetText3()
	{
		return _text3;
	}

	private void SetText2(string value)
	{
		_text3 = value;
	}

	public string GetText4()
	{
		return _text4;
	}

	private void SetText3(string value)
	{
		_text4 = value;
	}

	public string GetText5()
	{
		return _text5;
	}

	private void SetText4(string value)
	{
		_text5 = value;
	}

	public string GetText6()
	{
		return _text6;
	}

	private void SetText5(string value)
	{
		_text6 = value;
	}

	public string GetText7()
	{
		return _text7;
	}

	private void SetText6(string value)
	{
		_text7 = value;
	}

	public string GetText8()
	{
		return _text8;
	}

	private void SetText7(string value)
	{
		_text8 = value;
	}

	private static string FormatText(bool? enabled, Func<string, string> selector)
	{
		if (enabled.HasValue)
		{
			if (!enabled.Value)
			{
				return selector("PcBenchmarkUnsupported");
			}
			return selector("PcBenchmarkSupported");
		}
		return selector("PcBenchmarkUnavailable");
	}

	private static string FormatTextReasonModel18(ReasonModel18 reasonModel18, ReasonModel15 reasonModel15)
	{
		return string.Join(Environment.NewLine, new string[9]
		{
			"Status: " + (reasonModel18?.Status).ToString(),
			"Reason: " + reasonModel18?.Reason,
			"Engine: " + reasonModel18?.Version?.EngineVersion,
			"Contract: " + reasonModel18?.Version?.EngineContractVersion,
			"Protocol: " + reasonModel18?.GetRawSchemaVersionDto()?.ProtocolVersion,
			"Fingerprint: " + reasonModel18?.GetRawSchemaVersionDto()?.WorkloadFingerprint,
			"Adapter: " + reasonModel18?.GetAdapterIndexDto2()?.AdapterName,
			"Self-check: " + (reasonModel15?.Status).ToString(),
			"Self-check reason: " + reasonModel15?.Reason
		}.Where((string value3) => !value3.EndsWith(": ", StringComparison.Ordinal)));
	}
}
