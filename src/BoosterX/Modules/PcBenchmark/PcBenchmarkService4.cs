using System;
using System.IO;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService4
{
	private static readonly object _syncRoot = new object();

	private readonly string _name;

	internal PcBenchmarkService4(string value = null)
	{
		_name = value ?? Path.Combine(HistoryHelper.GetString(), "online-settings.json");
	}

	internal VersionDto ReadFile()
	{
		lock (_syncRoot)
		{
			if (File.Exists(_name))
			{
				try
				{
					VersionDto versionDto = JsonConvert.DeserializeObject<VersionDto>(File.ReadAllText(_name, Encoding.UTF8));
					int? num = versionDto?.Version;
					bool flag;
					if (num.HasValue)
					{
						int valueOrDefault = num.GetValueOrDefault();
						if ((uint)(valueOrDefault - 1) <= 1u)
						{
							flag = true;
							goto IL_0075;
						}
					}
					flag = false;
					goto IL_0075;
					IL_0075:
					return flag ? versionDto : new VersionDto();
				}
				catch (Exception ex) when (((ex is IOException || ex is BoosterXException3 || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
				{
					AppLogger.WarnString("[PCBenchmark] Online privacy settings could not be read.", ex);
					return new VersionDto();
				}
			}
			return new VersionDto();
		}
	}

	internal void WriteFile(VersionDto versionDto)
	{
		if (versionDto == null)
		{
			versionDto = new VersionDto();
		}
		versionDto.Version = 2;
		versionDto.PublicAlias = AZHelper.NormalizeText(versionDto.PublicAlias);
		if (!versionDto.PublishAlias)
		{
			versionDto.PublicAlias = null;
		}
		lock (_syncRoot)
		{
			Directory.CreateDirectory(Path.GetDirectoryName(_name) ?? throw new InvalidDataException("Online settings path has no directory."));
			string text = _name + "." + Guid.NewGuid().ToString("N") + ".tmp";
			try
			{
				File.WriteAllText(text, JsonConvert.FormatText13(versionDto, (JsonSerializerResult3)1), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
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
}
