using System;
using System.Collections.Generic;
using System.Linq;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.Bios;

namespace BoosterX.Core;

internal sealed class CatalogIdModelManager
{
	private readonly HashSet<string> __set;

	private readonly BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel _catalogIdModel;

	private readonly VendorModel _vendorModel;

	private readonly ToolNameModel _toolNameModel;

	private readonly string _text;

	private readonly string _text2;

	private readonly string _text3;

	private readonly string _text4;

	private readonly bool _flag;

	private readonly bool _flag2;

	private readonly bool _flag3;

	private CatalogIdModelManager(BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, VendorModel vendorModel, ToolNameModel toolNameModel, string text3, string text4, SchemaVersionModel4 schemaVersionModel4)
	{
		_catalogIdModel = JsonConvert.DeserializeObject<BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel>(JsonConvert.SerializeObject2(catalogIdModel));
		_vendorModel = vendorModel;
		_text = text3;
		_text2 = text4 ?? string.Empty;
		_text3 = GetCatalogIdModel().BuildText();
		_text4 = FormatTextCatalogIdModel(GetCatalogIdModel(), vendorModel, toolNameModel, text3, GetText2());
		_flag = GetCatalogIdModel().Matches(vendorModel, toolNameModel, text3);
		bool flag = schemaVersionModel4 != null && schemaVersionModel4.Validate3() && schemaVersionModel4.ScopeHash == GetText4() && GetText2().Length > 0;
		_flag2 = flag && schemaVersionModel4.Validate() && toolNameModel.IntegrityVerified;
		_flag3 = flag && schemaVersionModel4.Validate2();
		IReadOnlyList<string> collection;
		if (!GetFlag3())
		{
			IReadOnlyList<string> readOnlyList = Array.Empty<string>();
			collection = readOnlyList;
		}
		else
		{
			collection = schemaVersionModel4.QualifiedFieldKeys;
		}
		__set = new HashSet<string>(collection, StringComparer.Ordinal);
		_toolNameModel = new ToolNameModel
		{
			ToolName = toolNameModel.ToolName,
			Version = toolNameModel.Version,
			Sha256 = toolNameModel.Sha256,
			IntegrityVerified = toolNameModel.IntegrityVerified,
			LicenseStatus = (GetFlag2() ? NotVerifiedMode.Verified : NotVerifiedMode.Unknown)
		};
	}

	public BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel GetCatalogIdModel()
	{
		return _catalogIdModel;
	}

	public VendorModel GetVendorModel()
	{
		return _vendorModel;
	}

	public ToolNameModel GetToolNameModel()
	{
		return _toolNameModel;
	}

	public string GetText()
	{
		return _text;
	}

	public string GetText2()
	{
		return _text2;
	}

	public string GetText3()
	{
		return _text3;
	}

	public string GetText4()
	{
		return _text4;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	public bool Validate()
	{
		if (GetFlag())
		{
			return GetCatalogIdModel().CodecId == "AodSetupRpl-owner-4.20-v1";
		}
		return false;
	}

	public bool GetFlag2()
	{
		return _flag2;
	}

	public bool GetFlag3()
	{
		return _flag3;
	}

	public bool Validate2()
	{
		if (GetFlag() && Validate() && GetFlag2())
		{
			return GetFlag3();
		}
		return false;
	}

	public string GetText5()
	{
		if (GetFlag())
		{
			if (Validate())
			{
				if (GetFlag2())
				{
					if (GetFlag3())
					{
						return string.Empty;
					}
					return "AmdFirmwareMappingQualificationRequired";
				}
				return "AmdFirmwareToolLicenseUnverified";
			}
			return "AmdFirmwareMappingQualificationRequired";
		}
		return "AmdFirmwareMappingIdentityMismatch";
	}

	internal static CatalogIdModelManager Create(BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, VendorModel vendorModel, ToolNameModel toolNameModel, string text3, string text4, AmdFirmwareEvidenceNotReviewedService input5, string text6)
	{
		return new CatalogIdModelManager(catalogIdModel, vendorModel, toolNameModel, text3, text4, (text6 == null) ? null : (input5 ?? AmdFirmwareEvidenceNotReviewedService.GetInstance()).ReadFile(text6));
	}

	internal bool IsValidScalarModel2(ScalarModel2 scalarModel2, BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel)
	{
		if (scalarModel2 != null && GetVendorModel().Matches(scalarModel2.GetVendorModel()) && GetToolNameModel().MatchesToolNameModel(scalarModel2.GetToolNameModel()) && GetText() == scalarModel2.GetProvider() && GetText3() == catalogIdModel.BuildText() && GetText3() == GetCatalogIdModel().BuildText())
		{
			return GetText4() == FormatTextCatalogIdModel(catalogIdModel, scalarModel2.GetVendorModel(), scalarModel2.GetToolNameModel(), scalarModel2.GetProvider(), GetText2());
		}
		return false;
	}

	internal bool CreateBoolean(IEnumerable<FieldModel> items)
	{
		if (Validate2())
		{
			return items.All(ContainsItem);
		}
		return false;
	}

	internal static string FormatText(string value, string text, string text2, string text3, string text4)
	{
		return string.Join("/", value, text, text2, text3, text4).ToUpperInvariant();
	}

	internal static string FormatTextCatalogIdModel(BoosterX.Modules.AppFeatures.Modules.Bios.CatalogIdModel catalogIdModel, VendorModel vendorModel, ToolNameModel toolNameModel, string text3, string text4)
	{
		return CryptoHelper12.ComputeHash(string.Join("\n", vendorModel.GetBoard(), toolNameModel.ToolName, toolNameModel.Version, toolNameModel.Sha256.ToLowerInvariant(), text3, catalogIdModel.CatalogId, catalogIdModel.BuildText(), text4));
	}

	internal static string FormatTextCpuNameModel(BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.CpuNameModel cpuNameModel, NormalizedCoreIndexModelManager input1)
	{
		if (cpuNameModel != null && cpuNameModel.GetNullable().GetValueOrDefault() == 25 && cpuNameModel.GetNullable2().GetValueOrDefault() == 97 && cpuNameModel.GetFlag5() && AmdPmTableOffsetsHelper.Matches(cpuNameModel.CpuName) && input1 != null && input1.GetFlag() && input1.GetReadOnlyList().Count == 8 && input1.GetReadOnlyList().Select((NormalizedCoreIndexModel normalizedCore3) => $"{normalizedCore3.CcdIndex}:{normalizedCore3.CoreIndexWithinCcd}").OrderBy((string value4) => value4)
			.SequenceEqual(Enumerable.Range(0, 8).Select((int value5) => "0:" + value5)))
		{
			return string.Join("|", cpuNameModel.CpuName, cpuNameModel.GetNullable(), cpuNameModel.GetNullable2(), cpuNameModel.GetNullable3(), cpuNameModel.GetNullable4(), cpuNameModel.GetMatisseMode(), cpuNameModel.GetAm4V2Mode(), AmdPmTableOffsetsHelper.FormatText(input1));
		}
		return string.Empty;
	}

	private bool ContainsItem(FieldModel fieldModel)
	{
		return __set.Contains(FormatText(fieldModel.Variable, fieldModel.Guid, fieldModel.Token, fieldModel.Offset, fieldModel.Width));
	}
}
