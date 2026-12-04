using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace BoosterX.Core;

internal static class CryptoHelper12
{
	internal static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		byte[] bytes = Encoding.UTF8.GetBytes(value ?? string.Empty);
		return BitConverter.ToString(sHA.ComputeHash(bytes)).Replace("-", string.Empty).ToLowerInvariant();
	}

	private static string FormatText(GuidModel3 guidModel3)
	{
		long count;
		string text;
		return string.Join("/", guidModel3.GetText7(), guidModel3.Guid, guidModel3.GetText8(), guidModel3.GetText9(), guidModel3.Width, AmdFirmwareExportEmptyService.TryGetValue(guidModel3.GetText3(), out count, out text) ? count.ToString(CultureInfo.InvariantCulture) : (guidModel3.GetText2() + ":" + guidModel3.GetText3().Trim()));
	}

	internal static string FormatTextScalarModel2(ScalarModel2 scalarModel2)
	{
		if (scalarModel2 == null)
		{
			return string.Empty;
		}
		List<string> list = new List<string>
		{
			"schema=" + scalarModel2.GetSchema(),
			"catalog=" + scalarModel2.GetCatalog(),
			"catalogFp=" + scalarModel2.GetCatalogFp(),
			"provider=" + scalarModel2.GetProvider(),
			"board=" + scalarModel2.GetVendorModel().GetBoard(),
			"tool=" + scalarModel2.GetToolNameModel().GetTool(),
			"synthetic=" + scalarModel2.GetFlag()
		};
		foreach (GuidModel3 item in scalarModel2.CreateGuidModel3().OrderBy((GuidModel3 guidModel33) => guidModel33.GetPboModeMode()))
		{
			list.Add($"f{item.GetPboModeMode()}={item.State}/{FormatText(item)}/{item.GetNullable()}/{item.GetScewinCurrentSelectionMode()}/{item.GetModerateMode()}/{item.GetDisabledMode2()}/{item.GetZeroMode()}");
		}
		list.Add($"coAll={scalarModel2.GetStateModel11().State}/{scalarModel2.GetStateModel11().GetNullable()}/{scalarModel2.GetStateModel11().GetZeroMode()}/{scalarModel2.GetStateModel11().GetNullable2()}/{scalarModel2.GetStateModel11().GetScewinCurrentSelectionMode()}");
		foreach (KeyValuePair<string, GuidModel3> item2 in scalarModel2.GetReadOnlyDictionary().OrderBy((KeyValuePair<string, GuidModel3> keyValuePair4) => keyValuePair4.Key, StringComparer.Ordinal))
		{
			list.Add($"coreSign{item2.Key}={item2.Value.State}/{FormatText(item2.Value)}/{item2.Value.GetZeroMode()}/{item2.Value.GetScewinCurrentSelectionMode()}");
		}
		foreach (KeyValuePair<string, GuidModel3> item3 in scalarModel2.GetReadOnlyDictionary2().OrderBy((KeyValuePair<string, GuidModel3> keyValuePair5) => keyValuePair5.Key, StringComparer.Ordinal))
		{
			list.Add($"coreMag{item3.Key}={item3.Value.State}/{FormatText(item3.Value)}/{item3.Value.GetNullable()}/{item3.Value.GetScewinCurrentSelectionMode()}");
		}
		foreach (KeyValuePair<string, StateModel11> item4 in scalarModel2.GetReadOnlyDictionary3().OrderBy((KeyValuePair<string, StateModel11> keyValuePair6) => keyValuePair6.Key, StringComparer.Ordinal))
		{
			list.Add($"core{item4.Key}={item4.Value.State}/{item4.Value.GetNullable()}/{item4.Value.GetZeroMode()}/{item4.Value.GetNullable2()}/{item4.Value.GetScewinCurrentSelectionMode()}");
		}
		foreach (DetailModel item5 in scalarModel2.GetReadOnlyList().OrderBy((DetailModel detailModel7) => detailModel7.GetText(), StringComparer.Ordinal).ThenBy((DetailModel detailModel8) => detailModel8.GetText2(), StringComparer.Ordinal))
		{
			list.Add($"note={item5.GetText()}:{item5.GetPboModeMode()}:{item5.GetText2()}");
		}
		return string.Join(";", list);
	}
}
