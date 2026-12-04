using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal sealed class ControlModel2
{
	public AmdPboControl Control { get; set; }

	public bool ProductEnabled { get; set; }

	public bool TelemetryQualified { get; set; }

	public bool ReadbackAvailable { get; set; }

	public bool ReadbackRequired { get; set; }

	public uint? BaselineMhz { get; set; }

	public MinimumModel2 Range { get; set; }

	public bool Editable { get; set; }

	public string Reason { get; set; }

	internal string GetText()
	{
		string[] obj = new string[8]
		{
			$"control={Control}; product_enabled={ProductEnabled}; telemetry_qualified={TelemetryQualified}; ",
			$"readback_required={ReadbackRequired}; readback_available={ReadbackAvailable}; ",
			"baseline_mhz=",
			null,
			null,
			null,
			null,
			null
		};
		uint? baselineMhz = BaselineMhz;
		object obj2;
		if (baselineMhz.HasValue)
		{
			obj2 = baselineMhz.GetValueOrDefault().ToString();
			if (obj2 != null)
			{
				goto IL_008c;
			}
		}
		obj2 = "-";
		goto IL_008c;
		IL_00b2:
		object obj3;
		obj[5] = (string)obj3;
		obj[6] = "; ";
		obj[7] = string.Format("editable={0}; reason={1}", Editable, Reason ?? "-");
		return string.Concat(obj);
		IL_008c:
		obj[3] = (string)obj2;
		obj[4] = "; range=";
		MinimumModel2 range = Range;
		if (range != null)
		{
			obj3 = range.GetText();
			if (obj3 != null)
			{
				goto IL_00b2;
			}
		}
		obj3 = "-";
		goto IL_00b2;
	}
}
