using System;
using System.Collections.Generic;
using System.IO;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class AmdFirmwareEvidenceNotReviewedService
{
	private static readonly AmdFirmwareEvidenceNotReviewedService __value = new AmdFirmwareEvidenceNotReviewedService(Array.Empty<string>());

	private readonly HashSet<string> __set;

	internal AmdFirmwareEvidenceNotReviewedService(IEnumerable<string> items)
	{
		__set = new HashSet<string>(items, StringComparer.OrdinalIgnoreCase);
	}

	internal static AmdFirmwareEvidenceNotReviewedService GetInstance()
	{
		return __value;
	}

	internal SchemaVersionModel4 ReadFile(string value)
	{
		if (!File.Exists(value))
		{
			return null;
		}
		return ResolveSchemaVersionModel4(File.ReadAllText(value));
	}

	internal void RunAction(string value, string text)
	{
		ResolveSchemaVersionModel4(text);
		AmdJournalHelper.DeletePath(value, text, null);
	}

	private SchemaVersionModel4 ResolveSchemaVersionModel4(string value)
	{
		if (!__set.Contains(CryptoHelper12.ComputeHash(value)))
		{
			throw new InvalidDataException("AmdFirmwareEvidenceNotReviewed");
		}
		SchemaVersionModel4 schemaVersionModel = JsonConvert.DeserializeObject<SchemaVersionModel4>(value);
		if (schemaVersionModel == null || !schemaVersionModel.Validate3())
		{
			throw new InvalidDataException("AmdFirmwareEvidenceIncomplete");
		}
		return schemaVersionModel;
	}
}
