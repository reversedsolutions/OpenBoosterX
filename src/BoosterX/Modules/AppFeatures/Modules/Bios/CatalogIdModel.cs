using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Modules.AppFeatures.Modules.Bios;

internal sealed class CatalogIdModel
{
	private static readonly CatalogIdModel _catalogIdModel = new CatalogIdModel();

	public string CatalogId { get; set; } = "unmapped";


	public string CodecId { get; set; } = string.Empty;


	public bool IsSyntheticFixture { get; set; }

	public ProposedMode EvidenceStatus { get; set; }

	public string EvidenceSource { get; set; } = string.Empty;


	public int EvidenceSampleCount { get; set; }

	public string ProviderId { get; set; } = "AMI-SCEWIN";


	public VendorModel TargetBoard { get; set; } = VendorModel.GetInstance();


	public ToolNameModel TargetTool { get; set; } = ToolNameModel.GetInstance();


	public IReadOnlyList<FieldModel2> Fields { get; set; } = Array.Empty<FieldModel2>();


	public IReadOnlyList<CoreKeyModel> PerCoreFields { get; set; } = Array.Empty<CoreKeyModel>();


	public IReadOnlyList<KindModel4> PerCoreSeries { get; set; } = Array.Empty<KindModel4>();


	internal static CatalogIdModel GetInstance()
	{
		return _catalogIdModel;
	}

	internal bool Validate()
	{
		if (Fields.Count <= 0 && PerCoreFields.Count <= 0)
		{
			return PerCoreSeries.Count > 0;
		}
		return true;
	}

	internal bool Matches(VendorModel vendorModel, ToolNameModel toolNameModel, string text2)
	{
		ProposedMode evidenceStatus = EvidenceStatus;
		bool flag = (uint)(evidenceStatus - 2) <= 1u;
		if (flag && TargetBoard.Validate() && TargetBoard.Matches(vendorModel) && toolNameModel != null && ProviderId == text2 && string.Equals(TargetTool.ToolName, toolNameModel.ToolName, StringComparison.OrdinalIgnoreCase) && string.Equals(TargetTool.Version, toolNameModel.Version, StringComparison.Ordinal))
		{
			return string.Equals(TargetTool.Sha256, toolNameModel.Sha256, StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	internal bool CreateBoolean(PboModeMode pboModeMode)
	{
		return Fields.Any((FieldModel2 fieldModel22) => fieldModel22.Field == pboModeMode);
	}

	internal IReadOnlyList<FieldModel2> CreateFieldModel2(PboModeMode pboModeMode)
	{
		return Fields.Where((FieldModel2 fieldModel227) => fieldModel227.Field == pboModeMode).ToList();
	}

	internal bool TryGetValue(PboModeMode pboModeMode, out PboLimitsVisibleMode pboLimitsVisibleMode, out PboModeMode pboModeMode2)
	{
		foreach (FieldModel2 item in Fields.Where((FieldModel2 fieldModel225) => fieldModel225.Field == pboModeMode))
		{
			if (item.Dependency != 0)
			{
				pboLimitsVisibleMode = item.Dependency;
				pboModeMode2 = item.DependsOnField;
				return true;
			}
		}
		pboLimitsVisibleMode = PboLimitsVisibleMode.None;
		pboModeMode2 = PboModeMode.Unknown;
		return false;
	}

	internal bool TryGetValuePboModeMode(PboModeMode pboModeMode, out FieldModel2 fieldModel2)
	{
		fieldModel2 = null;
		List<FieldModel2> list = Fields.Where((FieldModel2 fieldModel229) => fieldModel229.Field == pboModeMode).ToList();
		if (list.Count != 1)
		{
			return false;
		}
		fieldModel2 = list[0];
		return true;
	}

	internal bool TryGetValueString(string value, LegacySignedMarginMode legacySignedMarginMode, out CoreKeyModel coreKeyModel)
	{
		coreKeyModel = null;
		if (string.IsNullOrWhiteSpace(value))
		{
			return false;
		}
		List<CoreKeyModel> list = PerCoreFields.Where((CoreKeyModel coreKeyModel23) => string.Equals(coreKeyModel23.CoreKey, value, StringComparison.OrdinalIgnoreCase) && coreKeyModel23.Kind == legacySignedMarginMode).ToList();
		if (list.Count != 1)
		{
			return false;
		}
		coreKeyModel = list[0];
		return true;
	}

	internal bool MatchesVendorModel(VendorModel vendorModel, ToolNameModel toolNameModel, string text2)
	{
		if (vendorModel != null && toolNameModel != null && vendorModel.Validate())
		{
			if (!IsSyntheticFixture && string.IsNullOrWhiteSpace(text2))
			{
				return false;
			}
			if (!string.IsNullOrWhiteSpace(text2) && !string.Equals(ProviderId, text2, StringComparison.OrdinalIgnoreCase))
			{
				return false;
			}
			if (!IsSyntheticFixture && EvidenceStatus != ProposedMode.Qualified)
			{
				return false;
			}
			if (TargetBoard.Validate() && TargetTool.Validate())
			{
				if (TargetBoard.Matches(vendorModel))
				{
					return TargetTool.MatchesToolNameModel(toolNameModel);
				}
				return false;
			}
			return false;
		}
		return false;
	}

	internal string FormatText(bool enabled)
	{
		JObject jObject = JObject.Create3(this);
		string[] array = new string[4] { "CatalogId", "EvidenceStatus", "EvidenceSource", "EvidenceSampleCount" };
		foreach (string value in array)
		{
			jObject.Remove(value);
		}
		if (!enabled)
		{
			jObject.Remove("CodecId");
		}
		JObject obj = (JObject)jObject["TargetTool"];
		obj.Remove("LicenseStatus");
		obj.Remove("IntegrityVerified");
		return CryptoHelper12.ComputeHash(JsonConvert.FormatText13(jObject, (JsonSerializerResult3)0));
	}

	internal string BuildText()
	{
		StringBuilder stringBuilder = new StringBuilder("catalog=");
		stringBuilder.Append(CatalogId).Append('\n');
		if (!string.IsNullOrEmpty(CodecId))
		{
			stringBuilder.Append("codec=").Append(CodecId).Append('\n');
		}
		stringBuilder.Append("evidence=").Append(EvidenceStatus).Append('/')
			.Append(EvidenceSampleCount)
			.Append('/')
			.Append(EvidenceSource)
			.Append('\n');
		stringBuilder.Append("board=").Append(TargetBoard.GetBoard()).Append('\n');
		stringBuilder.Append("tool=").Append(TargetTool.GetTool()).Append('\n');
		stringBuilder.Append("provider=").Append(ProviderId).Append('\n');
		stringBuilder.Append("synthetic=").Append(IsSyntheticFixture).Append('\n');
		foreach (FieldModel2 item in Fields.OrderBy((FieldModel2 fieldModel25) => fieldModel25.Field).ThenBy((FieldModel2 fieldModel26) => fieldModel26.Token, StringComparer.OrdinalIgnoreCase))
		{
			stringBuilder.Append("field=").Append(item.Field).Append('/')
				.Append(item.Kind)
				.Append('/')
				.Append(item.Token)
				.Append('/')
				.Append(item.DisplayName)
				.Append('/')
				.Append(item.Variable)
				.Append('/')
				.Append(item.Guid)
				.Append('/')
				.Append(item.Offset)
				.Append('/')
				.Append(item.Width)
				.Append('/')
				.Append(item.Unit)
				.Append('/')
				.Append(item.MinimumValue)
				.Append('/')
				.Append(item.MaximumValue)
				.Append('/')
				.Append(item.Dependency)
				.Append('/')
				.Append(item.DependsOnField)
				.Append('/')
				.Append(item.SampleCount)
				.Append('\n');
			foreach (KeyValuePair<MissingMode, string> item2 in item.OptionRawByState.OrderBy((KeyValuePair<MissingMode, string> keyValuePair7) => keyValuePair7.Key))
			{
				stringBuilder.Append(item2.Key).Append('=').Append(item2.Value)
					.Append('\n');
			}
			foreach (KeyValuePair<DisabledMode2, string> item3 in item.CoModeRawByMode.OrderBy((KeyValuePair<DisabledMode2, string> keyValuePair8) => keyValuePair8.Key))
			{
				stringBuilder.Append(item3.Key).Append('=').Append(item3.Value)
					.Append('\n');
			}
		}
		foreach (CoreKeyModel item4 in PerCoreFields.OrderBy((CoreKeyModel coreKeyModel9) => coreKeyModel9.CoreKey, StringComparer.Ordinal).ThenBy((CoreKeyModel coreKeyModel10) => coreKeyModel10.Kind))
		{
			stringBuilder.Append("core=").Append(item4.CoreKey).Append('/')
				.Append(item4.RuntimeCoreKey)
				.Append('/')
				.Append(item4.Kind)
				.Append('/')
				.Append(item4.Token)
				.Append('/')
				.Append(item4.DisplayName)
				.Append('/')
				.Append(item4.Variable)
				.Append('/')
				.Append(item4.Guid)
				.Append('/')
				.Append(item4.Offset)
				.Append('/')
				.Append(item4.Width)
				.Append('/')
				.Append(item4.Unit)
				.Append('/')
				.Append(item4.MinimumValue)
				.Append('/')
				.Append(item4.MaximumValue)
				.Append('/')
				.Append(item4.Dependency)
				.Append('/')
				.Append(item4.DependsOnField)
				.Append('/')
				.Append(item4.SampleCount)
				.Append('\n');
			foreach (KeyValuePair<MissingMode, string> item5 in item4.OptionRawByState.OrderBy((KeyValuePair<MissingMode, string> keyValuePair11) => keyValuePair11.Key))
			{
				stringBuilder.Append(item5.Key).Append('=').Append(item5.Value)
					.Append('\n');
			}
		}
		foreach (KindModel4 item6 in PerCoreSeries.OrderBy((KindModel4 kindModel412) => kindModel412.Kind).ThenBy((KindModel4 kindModel413) => kindModel413.Variable, StringComparer.OrdinalIgnoreCase).ThenBy((KindModel4 kindModel414) => kindModel414.Guid, StringComparer.OrdinalIgnoreCase)
			.ThenBy((KindModel4 kindModel415) => kindModel415.BaseToken)
			.ThenBy((KindModel4 kindModel416) => kindModel416.BaseOffset)
			.ThenBy((KindModel4 kindModel417) => kindModel417.TokenStride)
			.ThenBy((KindModel4 kindModel418) => kindModel418.OffsetStride)
			.ThenBy((KindModel4 kindModel419) => kindModel419.CoreCount)
			.ThenBy((KindModel4 kindModel420) => kindModel420.Width, StringComparer.OrdinalIgnoreCase))
		{
			stringBuilder.Append("series=").Append(item6.Kind).Append('/')
				.Append(item6.Variable)
				.Append('/')
				.Append(item6.Guid)
				.Append('/')
				.Append(item6.BaseToken)
				.Append('/')
				.Append(item6.BaseOffset)
				.Append('/')
				.Append(item6.TokenStride)
				.Append('/')
				.Append(item6.OffsetStride)
				.Append('/')
				.Append(item6.CoreCount)
				.Append('/')
				.Append(item6.Width)
				.Append('/')
				.Append(item6.DisplayFormat)
				.Append('/')
				.Append(item6.Unit)
				.Append('/')
				.Append(item6.SampleCount)
				.Append('\n');
			foreach (string item7 in (item6.OptionLabels ?? Array.Empty<string>()).OrderBy((string value21) => value21, StringComparer.Ordinal))
			{
				stringBuilder.Append("series-option=").Append(item7).Append('\n');
			}
		}
		return CryptoHelper12.ComputeHash(stringBuilder.ToString());
	}
}
