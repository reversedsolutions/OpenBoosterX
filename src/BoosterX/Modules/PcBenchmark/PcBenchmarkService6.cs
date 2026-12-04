using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService6
{
	private sealed class VersionItem
	{
		[JsonProperty("version")]
		public int Version { get; set; } = 1;


		[JsonProperty("records")]
		public List<RunIdDto> Records { get; set; } = new List<RunIdDto>();

	}

	private static readonly object _syncRoot = new object();

	private readonly string _name;

	internal PcBenchmarkService6(string value = null)
	{
		_name = value ?? HistoryHelper.GetText7();
	}

	internal RunIdDto ResolveRunIdDto(string value)
	{
		lock (_syncRoot)
		{
			return ReadFile().Records.FirstOrDefault((RunIdDto runIdDto2) => string.Equals(runIdDto2.RunId, value, StringComparison.OrdinalIgnoreCase));
		}
	}

	internal void AddEntry(RunIdDto runIdDto)
	{
		if (runIdDto != null && !string.IsNullOrWhiteSpace(runIdDto.RunId))
		{
			lock (_syncRoot)
			{
				VersionItem versionItem = ReadFile();
				versionItem.Records.RemoveAll((RunIdDto runIdDto4) => string.Equals(runIdDto4.RunId, runIdDto.RunId, StringComparison.OrdinalIgnoreCase));
				versionItem.Records.Add(runIdDto);
				DeletePath(versionItem);
				return;
			}
		}
		throw new ArgumentException("Submission metadata with RunId is required.", "metadata");
	}

	private VersionItem ReadFile()
	{
		if (!File.Exists(_name))
		{
			return new VersionItem();
		}
		try
		{
			VersionItem versionItem = JsonConvert.DeserializeObject<VersionItem>(File.ReadAllText(_name, Encoding.UTF8));
			if (versionItem == null || versionItem.Version != 1 || versionItem.Records == null)
			{
				throw new InvalidDataException("Submission metadata has an unsupported format.");
			}
			return versionItem;
		}
		catch (Exception ex) when (((ex is BoosterXException3 || ex is InvalidDataException || ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			AppLogger.WarnString("[PCBenchmark] Submission metadata is unreadable and was reset; quarantine=" + GetQuarantine() + ".", ex);
			return new VersionItem();
		}
	}

	private string GetQuarantine()
	{
		string text = _name + ".corrupt-" + DateTime.UtcNow.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
		try
		{
			if (File.Exists(_name))
			{
				File.Move(_name, text);
			}
			return text;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
		{
			return "failed:" + ex.GetType().Name;
		}
	}

	private void DeletePath(VersionItem versionItem)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_name) ?? throw new InvalidDataException("Submission metadata path has no directory."));
		string text = _name + "." + Guid.NewGuid().ToString("N") + ".tmp";
		try
		{
			byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(JsonConvert.FormatText13(versionItem, (JsonSerializerResult3)1));
			FileStream fileStream = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None, 4096, FileOptions.WriteThrough);
			try
			{
				fileStream.Write(bytes, 0, bytes.Length);
				fileStream.Flush(flushToDisk: true);
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			if (File.Exists(_name))
			{
				File.Replace(text, _name, null, ignoreMetadataErrors: true);
			}
			else
			{
				File.Move(text, _name);
			}
		}
		finally
		{
			if (File.Exists(text))
			{
				File.Delete(text);
			}
		}
	}
}
