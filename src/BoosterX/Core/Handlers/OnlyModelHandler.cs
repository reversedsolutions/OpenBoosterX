using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.Modules.PcBenchmark;
using BoosterX.Modules.PcBenchmark.Domain;

namespace BoosterX.Core;

internal sealed class OnlyModelHandler
{
	private sealed class VersionItem
	{
		[JsonProperty("version")]
		public int Version { get; set; } = 1;


		[JsonProperty("profiles")]
		public List<OnlyModel> Profiles { get; set; } = new List<OnlyModel>();

	}

	private static readonly object _syncRoot = new object();

	private readonly string _name;

	internal OnlyModelHandler(string value = null)
	{
		_name = value ?? BoosterX.Modules.PcBenchmark.HistoryHelper.GetText6();
	}

	internal IReadOnlyList<OnlyModel> ReadFile()
	{
		lock (_syncRoot)
		{
			if (File.Exists(_name))
			{
				try
				{
					VersionItem versionItem = JsonConvert.DeserializeObject<VersionItem>(File.ReadAllText(_name, Encoding.UTF8));
					return (versionItem == null || versionItem.Version != 1 || versionItem.Profiles == null) ? Array.Empty<OnlyModel>() : versionItem.Profiles.Where(IsValidOnlyModel).OrderBy((OnlyModel onlyModel3) => onlyModel3.Name, StringComparer.CurrentCultureIgnoreCase).ToArray();
				}
				catch (BoosterXException3)
				{
					return Array.Empty<OnlyModel>();
				}
				catch (IOException)
				{
					return Array.Empty<OnlyModel>();
				}
			}
			return Array.Empty<OnlyModel>();
		}
	}

	internal void DeletePath(IReadOnlyCollection<OnlyModel> items)
	{
		if (items == null)
		{
			items = (IReadOnlyCollection<OnlyModel>)(object)Array.Empty<OnlyModel>();
		}
		if (items.Any((OnlyModel onlyModel4) => !IsValidOnlyModel(onlyModel4)))
		{
			throw new InvalidDataException("One or more benchmark profiles are invalid.");
		}
		lock (_syncRoot)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_name) ?? throw new InvalidDataException("The profile store path has no directory."));
			string text = _name + "." + Guid.NewGuid().ToString("N") + ".tmp";
			try
			{
				byte[] bytes = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false).GetBytes(JsonConvert.FormatText13(new VersionItem
				{
					Profiles = items.ToList()
				}, (JsonSerializerResult3)1));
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

	internal static bool IsValidOnlyModel(OnlyModel onlyModel)
	{
		if (onlyModel != null && !string.IsNullOrWhiteSpace(onlyModel.Id) && !string.IsNullOrWhiteSpace(onlyModel.Name) && onlyModel.Name.Length <= 80 && !onlyModel.Name.Any(char.IsControl))
		{
			try
			{
				KindModel5 kindModel = new KindModel5();
				kindModel.Kind = PcBenchmarkExecutionProfileKind.Custom;
				kindModel.SetText2(onlyModel.Only);
				kindModel.SetTransitionModel(onlyModel.Durations);
				kindModel.RunAction();
				return true;
			}
			catch (ArgumentException)
			{
				return false;
			}
		}
		return false;
	}
}
