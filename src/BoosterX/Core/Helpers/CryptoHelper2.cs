using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.Protocol;

namespace BoosterX.Core;

internal static class CryptoHelper2
{
	internal static VersionModel20 ResolveVersionModel20(VersionModel17 versionModel17, bool flag)
	{
		if (versionModel17 == null)
		{
			throw new ArgumentNullException("profile");
		}
		return new VersionModel20
		{
			ExplicitUserOptIn = flag,
			ProfileName = versionModel17.Name,
			CpuName = versionModel17.CpuName,
			Family = versionModel17.Family,
			Model = versionModel17.Model,
			Stepping = versionModel17.Stepping,
			PackageType = versionModel17.PackageType,
			CodeName = versionModel17.CodeName,
			ProtocolGroup = versionModel17.ProtocolGroup,
			SmuVersion = versionModel17.SmuVersion,
			Topology = versionModel17.Topology,
			Controls = ((versionModel17.Controls == null) ? new Dictionary<AmdPboControl, int>() : new Dictionary<AmdPboControl, int>(versionModel17.Controls)),
			QualifiedControls = (versionModel17.QualifiedControls ?? Array.Empty<AmdPboControl>()).OrderBy((AmdPboControl amdPboControl3) => (int)amdPboControl3).ToArray(),
			CurveOptimizer = new Dictionary<string, int>(versionModel17.CurveOptimizer ?? new Dictionary<string, int>())
		};
	}

	internal static string BuildText(VersionModel20 versionModel20)
	{
		if (versionModel20 == null)
		{
			throw new ArgumentNullException("snapshot");
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(versionModel20.PolicyVersion).Append('|').Append(versionModel20.Version)
			.Append('|')
			.Append(versionModel20.ExplicitUserOptIn ? '1' : '0')
			.Append('|');
		stringBuilder.Append(versionModel20.ProfileName ?? string.Empty).Append('|').Append(versionModel20.CpuName ?? string.Empty)
			.Append('|')
			.Append(FormatText(versionModel20.Family))
			.Append('|')
			.Append(FormatText(versionModel20.Model))
			.Append('|')
			.Append(FormatText(versionModel20.Stepping))
			.Append('|')
			.Append(FormatText(versionModel20.PackageType))
			.Append('|')
			.Append((int)versionModel20.CodeName)
			.Append('|')
			.Append((int)versionModel20.ProtocolGroup)
			.Append('|')
			.Append(versionModel20.SmuVersion.HasValue ? versionModel20.SmuVersion.Value.ToString(CultureInfo.InvariantCulture) : "-")
			.Append('|');
		StringBuilder stringBuilder2 = stringBuilder.Append(versionModel20.Topology?.PhysicalCoreCount ?? (-1)).Append('|').Append(versionModel20.Topology?.LogicalProcessorCount ?? (-1))
			.Append('|')
			.Append(versionModel20.Topology?.CcdCount ?? (-1))
			.Append('|');
		PhysicalCoreCountModel topology = versionModel20.Topology;
		string text;
		if (topology != null)
		{
			text = topology.SelectorMap;
			if (text != null)
			{
				goto IL_01c1;
			}
		}
		text = string.Empty;
		goto IL_01c1;
		IL_01c1:
		stringBuilder2.Append(text).Append('|');
		stringBuilder.Append(string.Join(";", (versionModel20.Controls ?? new Dictionary<AmdPboControl, int>()).OrderBy((KeyValuePair<AmdPboControl, int> keyValuePair4) => (int)keyValuePair4.Key).Select((KeyValuePair<AmdPboControl, int> keyValuePair5) => $"{(int)keyValuePair5.Key}:{keyValuePair5.Value.ToString(CultureInfo.InvariantCulture)}")));
		stringBuilder.Append('|');
		stringBuilder.Append(string.Join(",", (versionModel20.QualifiedControls ?? Array.Empty<AmdPboControl>()).OrderBy((AmdPboControl amdPboControl6) => (int)amdPboControl6).Select(delegate(AmdPboControl amdPboControl7)
		{
			int num = (int)amdPboControl7;
			return num.ToString(CultureInfo.InvariantCulture);
		})));
		Dictionary<string, int> curveOptimizer = versionModel20.CurveOptimizer;
		if (curveOptimizer != null && curveOptimizer.Count > 0)
		{
			stringBuilder.Append("|co:").Append(string.Join(";", versionModel20.CurveOptimizer.OrderBy((KeyValuePair<string, int> keyValuePair8) => keyValuePair8.Key, StringComparer.Ordinal).Select((KeyValuePair<string, int> keyValuePair9) => keyValuePair9.Key + ":" + keyValuePair9.Value.ToString(CultureInfo.InvariantCulture))));
		}
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(stringBuilder.ToString()))).Replace("-", string.Empty).ToLowerInvariant();
	}

	private static string FormatText(int? value)
	{
		if (!value.HasValue)
		{
			return "-";
		}
		return value.Value.ToString(CultureInfo.InvariantCulture);
	}
}
