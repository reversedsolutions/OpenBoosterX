using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService5
{
	private sealed class VersionItem
	{
		[JsonProperty("version")]
		public int Version { get; set; } = 1;


		[JsonProperty("records")]
		public List<CapturePolicyRevisionModel> Records { get; set; } = new List<CapturePolicyRevisionModel>();

	}

	private static readonly object _syncRoot = new object();

	private readonly string _name;

	internal PcBenchmarkService5(string value = null)
	{
		_name = value ?? HistoryHelper.GetText5();
	}

	internal IReadOnlyList<CapturePolicyRevisionModel> GetCapturePolicyRevisionModel()
	{
		lock (_syncRoot)
		{
			return ReadFile().Records.OrderByDescending((CapturePolicyRevisionModel capturePolicyR5) => capturePolicyR5.TimestampUtc).ToArray();
		}
	}

	internal void AddEntry(CapturePolicyRevisionModel capturePolicyRevisionModel)
	{
		if (capturePolicyRevisionModel != null && !string.IsNullOrWhiteSpace(capturePolicyRevisionModel.RunId))
		{
			lock (_syncRoot)
			{
				VersionItem versionItem = ReadFile();
				CapturePolicyRevisionModel capturePolicyRevisionModel2 = versionItem.Records.FirstOrDefault((CapturePolicyRevisionModel capturePolicyR10) => string.Equals(capturePolicyR10.RunId, capturePolicyRevisionModel.RunId, StringComparison.OrdinalIgnoreCase));
				if (capturePolicyRevisionModel2 != null)
				{
					if (!string.Equals(capturePolicyRevisionModel2.BundlePath, capturePolicyRevisionModel.BundlePath, StringComparison.OrdinalIgnoreCase))
					{
						throw new InvalidDataException("History already contains this RunId with another bundle path.");
					}
				}
				else
				{
					versionItem.Records.Add(capturePolicyRevisionModel);
					DeletePath(versionItem);
				}
				return;
			}
		}
		throw new ArgumentException("A history record with RunId is required.", "record");
	}

	internal void CleanupResources(IEnumerable<CapturePolicyRevisionModel> items)
	{
		lock (_syncRoot)
		{
			IReadOnlyList<CapturePolicyRevisionModel> source;
			try
			{
				source = ReadFile().Records;
			}
			catch (InvalidDataException exception)
			{
				AppLogger.WarnString("[PCBenchmark] Rebuilding corrupt history without saved runtime metadata.", exception);
				source = Array.Empty<CapturePolicyRevisionModel>();
			}
			Dictionary<string, CapturePolicyRevisionModel> dictionary = new Dictionary<string, CapturePolicyRevisionModel>(StringComparer.OrdinalIgnoreCase);
			foreach (CapturePolicyRevisionModel capturePolicyRevisionModel in items ?? Array.Empty<CapturePolicyRevisionModel>())
			{
				if (capturePolicyRevisionModel != null && !string.IsNullOrWhiteSpace(capturePolicyRevisionModel.RunId))
				{
					CapturePolicyRevisionModel capturePolicyRevisionModel2 = source.FirstOrDefault((CapturePolicyRevisionModel capturePolicyR2) => string.Equals(capturePolicyR2.RunId, capturePolicyRevisionModel.RunId, StringComparison.OrdinalIgnoreCase) && string.Equals(capturePolicyR2.BundlePath, capturePolicyRevisionModel.BundlePath, StringComparison.OrdinalIgnoreCase));
					if (capturePolicyRevisionModel.Hardware != null && capturePolicyRevisionModel.Hardware.RuntimeEnvironment == null)
					{
						capturePolicyRevisionModel.Hardware.RuntimeEnvironment = capturePolicyRevisionModel2?.Hardware?.RuntimeEnvironment;
					}
					dictionary[capturePolicyRevisionModel.RunId] = capturePolicyRevisionModel;
				}
			}
			DeletePath(new VersionItem
			{
				Records = dictionary.Values.OrderBy((CapturePolicyRevisionModel capturePolicyR6) => capturePolicyR6.TimestampUtc).ToList()
			});
		}
	}

	internal void RemoveEntry(string value, string text)
	{
		lock (_syncRoot)
		{
			VersionItem versionItem = ReadFile();
			CapturePolicyRevisionModel capturePolicyRevisionModel = versionItem.Records.FirstOrDefault((CapturePolicyRevisionModel capturePolicyR8) => string.Equals(capturePolicyR8.RunId, value, StringComparison.OrdinalIgnoreCase));
			if (capturePolicyRevisionModel != null)
			{
				if (!string.Equals(capturePolicyRevisionModel.BundlePath, text, StringComparison.OrdinalIgnoreCase))
				{
					throw new InvalidDataException("History bundle identity does not match the deletion request.");
				}
				versionItem.Records.Remove(capturePolicyRevisionModel);
				DeletePath(versionItem);
			}
		}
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
				throw new InvalidDataException("The benchmark history index has an unsupported format.");
			}
			return versionItem;
		}
		catch (BoosterXException3 innerException)
		{
			throw new InvalidDataException("The benchmark history index is corrupt. Rebuild it from finalized bundles.", innerException);
		}
	}

	private void DeletePath(VersionItem versionItem)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_name) ?? throw new InvalidDataException("The benchmark history path has no directory."));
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
				int num = 0;
				while (true)
				{
					try
					{
						File.Replace(text, _name, null, ignoreMetadataErrors: true);
						break;
					}
					catch (IOException) when (num < 2)
					{
						Thread.Sleep(25 * (num + 1));
					}
					num++;
				}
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
