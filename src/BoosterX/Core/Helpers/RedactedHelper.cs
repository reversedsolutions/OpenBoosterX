using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace BoosterX.Core;

internal static class RedactedHelper
{
	private static readonly HashSet<string> __set = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
	{
		"user", "username", "pid", "commandline", "commandLine", "path", "fullPath", "serial", "serialNumber", "deviceSerial",
		"uninstallString", "uninstallCommand", "registryDump"
	};

	private static readonly Regex _regex = new Regex("(?i)(?:[a-z]:\\\\|\\\\\\\\)[^\\r\\n·|]+", RegexOptions.Compiled);

	private static readonly Regex _regex2 = new Regex("S-1-(?:\\d+-){2,}\\d+", RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static SchemaVersionDto2 ResolveSchemaVersionDto2(SchemaVersionDto2 schemaVersionDto2)
	{
		if (schemaVersionDto2 == null)
		{
			throw new ArgumentNullException("source");
		}
		return new SchemaVersionDto2
		{
			SchemaVersion = schemaVersionDto2.SchemaVersion,
			CapturedAtUtc = schemaVersionDto2.CapturedAtUtc,
			BoosterXVersion = NormalizeText(schemaVersionDto2.BoosterXVersion),
			Sections = (schemaVersionDto2.Sections ?? new List<KindDto>()).Where((KindDto kindDto3) => kindDto3 != null).Select(ResolveKindDto).ToList()
		};
	}

	private static KindDto ResolveKindDto(KindDto kindDto)
	{
		return new KindDto
		{
			Kind = kindDto.Kind,
			State = kindDto.State,
			ErrorCode = NormalizeText(kindDto.ErrorCode),
			Entries = (kindDto.Entries ?? new List<NameDto6>()).Where((NameDto6 nameDto64) => nameDto64 != null).Select(ResolveNameDto6).ToList()
		};
	}

	private static NameDto6 ResolveNameDto6(NameDto6 nameDto6)
	{
		string text = NormalizeText(nameDto6.Id);
		if (MatchPattern(text))
		{
			text = "sha256:" + ComputeHash(text);
		}
		Dictionary<string, string> dictionary = nameDto6.Fields?.Where((KeyValuePair<string, string> keyValuePair5) => !__set.Contains(keyValuePair5.Key)).ToDictionary((KeyValuePair<string, string> keyValuePair6) => NormalizeText(keyValuePair6.Key), (KeyValuePair<string, string> keyValuePair7) => NormalizeText(keyValuePair7.Value), StringComparer.OrdinalIgnoreCase);
		return new NameDto6
		{
			Id = text,
			Name = NormalizeText(nameDto6.Name),
			Value = NormalizeText(nameDto6.Value),
			Format = NormalizeText(nameDto6.Format),
			Semantic = nameDto6.Semantic,
			Fields = ((dictionary == null || dictionary.Count <= 0) ? null : dictionary)
		};
	}

	private static bool MatchPattern(string value)
	{
		if (!_regex.IsMatch(value ?? string.Empty))
		{
			return _regex2.IsMatch(value ?? string.Empty);
		}
		return true;
	}

	private static string NormalizeText(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return string.Empty;
		}
		string input = _regex.Replace(value, "[redacted]");
		return _regex2.Replace(input, (Match match8) => "sha256:" + ComputeHash(match8.Value)).Trim();
	}

	private static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty))).Replace("-", string.Empty).ToLowerInvariant();
	}
}
