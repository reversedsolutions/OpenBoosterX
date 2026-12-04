using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Modules.PcBenchmark;

internal sealed class PcBenchmarkService7
{
	private sealed class ResponseItem : VersionItem
	{
		[JsonProperty("response")]
		public FilteredDto Response { get; set; }
	}

	private abstract class VersionItem
	{
		[JsonProperty("version")]
		public int Version { get; set; } = 2;


		[JsonProperty("stored_utc")]
		public DateTime StoredUtc { get; set; }

		protected internal VersionItem()
		{
		}
	}

	private sealed class ResponseItem2 : VersionItem
	{
		[JsonProperty("response")]
		public ProtocolVersionDto Response { get; set; }
	}

	private sealed class ResponseItem3 : VersionItem
	{
		[JsonProperty("response")]
		public ProtocolVersionDto2 Response { get; set; }
	}

	internal static readonly TimeSpan _duration = TimeSpan.FromMinutes(10.0);

	private static readonly object _syncRoot = new object();

	private readonly string _name;

	private readonly Dictionary<string, ResponseItem> _cache = new Dictionary<string, ResponseItem>(StringComparer.Ordinal);

	private readonly Dictionary<string, ResponseItem3> _cache2 = new Dictionary<string, ResponseItem3>(StringComparer.Ordinal);

	private readonly Dictionary<string, ResponseItem2> _cache3 = new Dictionary<string, ResponseItem2>(StringComparer.Ordinal);

	internal PcBenchmarkService7(string value = null)
	{
		_name = value ?? Path.Combine(HistoryHelper.GetString(), "LeaderboardCache");
		CleanupResources();
	}

	internal void ResetState()
	{
		lock (_syncRoot)
		{
			_cache.Clear();
			_cache2.Clear();
			_cache3.Clear();
		}
	}

	internal bool TryGetValue(GlobalMode globalMode, BoosterX.Core.CandidateMode candidateMode, int count2, int count3, out FilteredDto filteredDto, string text5)
	{
		string text6 = FormatTextGlobalMode(globalMode, candidateMode, count2, count3, text5);
		lock (_syncRoot)
		{
			if (_cache.TryGetValue(text6, out var value) && IsValidDateTime(value.StoredUtc))
			{
				filteredDto = value.Response;
				return IsValidFilteredDto(filteredDto);
			}
			_cache.Remove(text6);
			ResponseItem responseItem = ReadFile<ResponseItem>(FormatText("leaderboard", text6));
			if (responseItem != null)
			{
				_cache[text6] = responseItem;
			}
			filteredDto = responseItem?.Response;
			if (!IsValidFilteredDto(filteredDto))
			{
				DeletePath(FormatText("leaderboard", text6));
				filteredDto = null;
				return false;
			}
			return true;
		}
	}

	internal void ApplyGlobalMode(GlobalMode globalMode, BoosterX.Core.CandidateMode candidateMode, int count2, int count3, FilteredDto filteredDto, string text5)
	{
		if (IsValidFilteredDto(filteredDto))
		{
			string value = FormatTextGlobalMode(globalMode, candidateMode, count2, count3, text5);
			WriteFile(value, "leaderboard", new ResponseItem
			{
				StoredUtc = DateTime.UtcNow,
				Response = filteredDto
			}, _cache);
		}
	}

	internal bool TryGetValueString(string value, out ProtocolVersionDto2 protocolVersionDto2)
	{
		string text = FormatTextString(value);
		if (text == null)
		{
			protocolVersionDto2 = null;
			return false;
		}
		lock (_syncRoot)
		{
			if (_cache2.TryGetValue(text, out var value2) && IsValidDateTime(value2.StoredUtc))
			{
				protocolVersionDto2 = value2.Response;
				return protocolVersionDto2 != null;
			}
			_cache2.Remove(text);
			ResponseItem3 responseItem = ReadFile<ResponseItem3>(FormatText("details", text));
			if (responseItem != null)
			{
				_cache2[text] = responseItem;
			}
			protocolVersionDto2 = responseItem?.Response;
			if (protocolVersionDto2 == null)
			{
				DeletePath(FormatText("details", text));
				protocolVersionDto2 = null;
				return false;
			}
			return true;
		}
	}

	internal void RunAction(string value, ProtocolVersionDto2 protocolVersionDto2)
	{
		string text = FormatTextString(value);
		if (text != null && protocolVersionDto2 != null)
		{
			WriteFile(text, "details", new ResponseItem3
			{
				StoredUtc = DateTime.UtcNow,
				Response = protocolVersionDto2
			}, _cache2);
		}
	}

	internal bool TryGetValueCandidateMode(BoosterX.Core.CandidateMode candidateMode, out ProtocolVersionDto protocolVersionDto, string text2)
	{
		string text3 = candidateMode.ToString() + "|" + text2;
		lock (_syncRoot)
		{
			if (_cache3.TryGetValue(text3, out var value) && IsValidDateTime(value.StoredUtc))
			{
				protocolVersionDto = value.Response;
				return protocolVersionDto != null;
			}
			_cache3.Remove(text3);
			ResponseItem2 responseItem = ReadFile<ResponseItem2>(FormatText("my-rank", text3));
			if (responseItem != null)
			{
				_cache3[text3] = responseItem;
			}
			protocolVersionDto = responseItem?.Response;
			return protocolVersionDto != null;
		}
	}

	internal void ApplyCandidateMode(BoosterX.Core.CandidateMode candidateMode, ProtocolVersionDto protocolVersionDto, string text2)
	{
		if (IsValidProtocolVersionDto(protocolVersionDto, "Current"))
		{
			string value = candidateMode.ToString() + "|" + text2;
			WriteFile(value, "my-rank", new ResponseItem2
			{
				StoredUtc = DateTime.UtcNow,
				Response = protocolVersionDto
			}, _cache3);
		}
	}

	internal void RemoveEntry(GlobalMode globalMode, BoosterX.Core.CandidateMode candidateMode, int count2, int count3, string text4)
	{
		string text5 = FormatTextGlobalMode(globalMode, candidateMode, count2, count3, text4);
		lock (_syncRoot)
		{
			_cache.Remove(text5);
			DeletePath(FormatText("leaderboard", text5));
		}
	}

	internal void RemoveEntryCandidateMode(BoosterX.Core.CandidateMode candidateMode, string text)
	{
		string text2 = candidateMode.ToString() + "|" + text;
		lock (_syncRoot)
		{
			_cache3.Remove(text2);
			DeletePath(FormatText("my-rank", text2));
		}
	}

	internal void ResetState2()
	{
		lock (_syncRoot)
		{
			_cache.Clear();
			_cache2.Clear();
			_cache3.Clear();
			try
			{
				if (!Directory.Exists(_name))
				{
					return;
				}
				foreach (string item in Directory.EnumerateFiles(_name, "*.json"))
				{
					DeletePath(item);
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				AppLogger.WarnString("[PCBenchmark] Leaderboard cache invalidation failed.", ex);
			}
		}
	}

	private void WriteFile<T>(string value, string text, T item3, IDictionary<string, T> map) where T : VersionItem
	{
		lock (_syncRoot)
		{
			map[value] = item3;
			try
			{
				Directory.CreateDirectory(_name);
				string text2 = FormatText(text, value);
				string text3 = text2 + "." + Guid.NewGuid().ToString("N") + ".tmp";
				try
				{
					File.WriteAllText(text3, JsonConvert.FormatText13(item3, (JsonSerializerResult3)1), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
					if (File.Exists(text2))
					{
						File.Replace(text3, text2, null, ignoreMetadataErrors: true);
					}
					else
					{
						File.Move(text3, text2);
					}
				}
				finally
				{
					DeletePath(text3);
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3) ? 1 : 0) != 0)
			{
				AppLogger.WarnString("[PCBenchmark] Leaderboard cache could not be written.", ex);
			}
		}
		CleanupResources();
	}

	private T ReadFile<T>(string value) where T : VersionItem
	{
		if (!File.Exists(value))
		{
			return null;
		}
		try
		{
			T val = JsonConvert.DeserializeObject<T>(File.ReadAllText(value, Encoding.UTF8));
			if (val != null && val.Version == 2 && IsValidDateTime(val.StoredUtc))
			{
				return val;
			}
			DeletePath(value);
			return null;
		}
		catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is BoosterXException3) ? 1 : 0) != 0)
		{
			AppLogger.WarnString("[PCBenchmark] Invalid leaderboard cache entry was ignored.", ex);
			DeletePath(value);
			return null;
		}
	}

	private void CleanupResources()
	{
		lock (_syncRoot)
		{
			try
			{
				if (!Directory.Exists(_name))
				{
					return;
				}
				DateTime dateTime = DateTime.UtcNow - _duration;
				foreach (string item in Directory.EnumerateFiles(_name, "*.json"))
				{
					if (File.GetLastWriteTimeUtc(item) < dateTime)
					{
						DeletePath(item);
					}
				}
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException) ? 1 : 0) != 0)
			{
				AppLogger.WarnString("[PCBenchmark] Leaderboard cache cleanup failed.", ex);
			}
		}
	}

	private string FormatText(string value, string text)
	{
		return Path.Combine(_name, value + "-" + ComputeHash(text + "|policy=" + (PcBenchmarkService.GetInstance().GetInt64Handler3()?.GetNumber() ?? 0L)) + ".json");
	}

	private static string FormatTextGlobalMode(GlobalMode globalMode, BoosterX.Core.CandidateMode candidateMode, int count2, int count3, string text4)
	{
		return string.Join("|", globalMode, candidateMode, count2, count3, text4);
	}

	private static string FormatTextString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			return value.Trim();
		}
		return null;
	}

	private static bool IsValidFilteredDto(FilteredDto filteredDto)
	{
		if (filteredDto == null)
		{
			return false;
		}
		return filteredDto.Items2?.Count > 0;
	}

	private static bool IsValidProtocolVersionDto(ProtocolVersionDto protocolVersionDto, string text)
	{
		if (protocolVersionDto == null)
		{
			return false;
		}
		return protocolVersionDto.Items?.Count > 0;
	}

	private static string ComputeHash(string value)
	{
		using SHA256 sHA = SHA256.Create();
		return BitConverter.ToString(sHA.ComputeHash(Encoding.UTF8.GetBytes(value ?? string.Empty))).Replace("-", string.Empty).ToLowerInvariant();
	}

	private static bool IsValidDateTime(DateTime timestamp)
	{
		return timestamp > DateTime.UtcNow - _duration;
	}

	private static void DeletePath(string value)
	{
		try
		{
			if (File.Exists(value))
			{
				File.Delete(value);
			}
		}
		catch (IOException)
		{
			AppLogger.Warn("[PCBenchmark] Leaderboard cache file could not be deleted due to an I/O error.");
		}
		catch (UnauthorizedAccessException)
		{
			AppLogger.Warn("[PCBenchmark] Leaderboard cache file could not be deleted due to access restrictions.");
		}
	}
}
