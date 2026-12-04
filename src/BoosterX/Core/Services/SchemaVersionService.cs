using System;
using System.IO;
using System.Text;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class SchemaVersionService
{
	private readonly string _text;

	internal SchemaVersionService(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			throw new ArgumentException("A firmware journal path is required.", "value");
		}
		_text = Path.GetFullPath(value);
	}

	internal string GetText()
	{
		return _text;
	}

	internal SchemaVersionModel2 ReadFile()
	{
		string value;
		try
		{
			value = File.ReadAllText(_text, Encoding.UTF8);
		}
		catch (FileNotFoundException)
		{
			return null;
		}
		catch (DirectoryNotFoundException)
		{
			return null;
		}
		SchemaVersionModel2 schemaVersionModel;
		try
		{
			if (JObject.CreateString(value).Compute<int?>("SchemaVersion").GetValueOrDefault() != 1)
			{
				throw new InvalidDataException("Unsupported or missing firmware journal schema version.");
			}
			schemaVersionModel = JsonConvert.DeserializeObject<SchemaVersionModel2>(value);
		}
		catch (BoosterXException3 innerException)
		{
			throw new InvalidDataException("Firmware journal is corrupted.", innerException);
		}
		if (schemaVersionModel == null)
		{
			throw new InvalidDataException("Firmware journal is empty or unreadable.");
		}
		if (schemaVersionModel.SchemaVersion != 1)
		{
			throw new InvalidDataException($"Unsupported firmware journal schema version {schemaVersionModel.SchemaVersion}.");
		}
		return schemaVersionModel;
	}

	internal IDisposable EnsureDirectory()
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_text));
		try
		{
			return new FileStream(_text + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
		}
		catch (IOException)
		{
			return null;
		}
	}

	internal bool Validate()
	{
		SchemaVersionModel2 schemaVersionModel = ReadFile();
		if (schemaVersionModel != null)
		{
			return schemaVersionModel.State != IntentRecordedMode.Verified;
		}
		return false;
	}

	internal void ApplySchemaVersionModel2(SchemaVersionModel2 schemaVersionModel2)
	{
		if (schemaVersionModel2 == null)
		{
			throw new ArgumentNullException("intent");
		}
		ApplySchemaVersionModel23(schemaVersionModel2);
	}

	internal void ApplySchemaVersionModel22(SchemaVersionModel2 schemaVersionModel2, IntentRecordedMode intentRecordedMode, string text2)
	{
		if (schemaVersionModel2 == null)
		{
			throw new ArgumentNullException("intent");
		}
		IntentRecordedMode state = schemaVersionModel2.State;
		DateTime? updatedUtc = schemaVersionModel2.UpdatedUtc;
		string outcomeReason = schemaVersionModel2.OutcomeReason;
		try
		{
			schemaVersionModel2.State = intentRecordedMode;
			schemaVersionModel2.UpdatedUtc = DateTime.UtcNow;
			schemaVersionModel2.OutcomeReason = text2 ?? string.Empty;
			ApplySchemaVersionModel23(schemaVersionModel2);
		}
		catch
		{
			schemaVersionModel2.State = state;
			schemaVersionModel2.UpdatedUtc = updatedUtc;
			schemaVersionModel2.OutcomeReason = outcomeReason;
			throw;
		}
	}

	private void ApplySchemaVersionModel23(SchemaVersionModel2 schemaVersionModel2)
	{
		string text = JsonConvert.FormatText13(schemaVersionModel2, (JsonSerializerResult3)1);
		AmdJournalHelper.DeletePath(_text, text, null);
	}
}
