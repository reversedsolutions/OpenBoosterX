using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace BoosterX.Core;

internal sealed class CpuPerformanceStackService4 : IDisposable
{
	internal static readonly Guid _id = new Guid("961cc777-2547-4f9d-8174-7d86181b8a7a");

	internal static readonly Guid _id2 = new Guid("ded574b5-45a0-4f42-8737-46345c09c238");

	private static readonly object _syncRoot = new object();

	private static readonly string _name = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "BoosterX", "CpuPowerModeRecovery.txt");

	private readonly GuidManager3 _guidManager3;

	private readonly SystemManagerService7 _systemManagerService7;

	private Guid? _id3;

	private readonly IReadOnlyList<GuidManager2> _readOnlyList;

	private bool _isEnabled;

	private bool _isEnabled2;

	private bool _isEnabled3;

	private bool _isEnabled4;

	private bool _isEnabled5;

	private readonly PowerModeMode _powerModeMode;

	private readonly Guid? _nullable;

	private bool _flag = true;

	private CpuPerformanceStackService4(GuidManager3 guidManager3, PowerModeMode powerModeMode, Guid? id, SystemManagerService7 systemManagerService7, Guid? id2, IReadOnlyList<GuidManager2> items)
	{
		_guidManager3 = guidManager3;
		_systemManagerService7 = systemManagerService7;
		_id3 = id2;
		_readOnlyList = items ?? Array.Empty<GuidManager2>();
		_powerModeMode = powerModeMode;
		_nullable = id;
		_isEnabled = true;
	}

	public PowerModeMode GetPowerModeMode()
	{
		return _powerModeMode;
	}

	public Guid? GetNullable()
	{
		return _nullable;
	}

	public Guid GetGuid()
	{
		return _guidManager3.GetGuid();
	}

	public IReadOnlyList<GuidManager2> GetReadOnlyList()
	{
		return _readOnlyList;
	}

	public bool GetFlag()
	{
		return _flag;
	}

	private void SetFlag(bool enabled)
	{
		_flag = enabled;
	}

	public static bool TryGetValue(out CpuPerformanceStackService4 input, out string text)
	{
		input = null;
		text = null;
		if (!Monitor.TryEnter(_syncRoot))
		{
			text = "Другой тест CPU power policy уже выполняется.";
			return false;
		}
		try
		{
			if (!SystemManagerHelper3.TryGetValue(out var guidManager, out text))
			{
				return false;
			}
			GuidManager4 guidManager2 = SystemManagerHelper12.ResolveGuidManager4(guidManager.GetGuid());
			Guid? guid = ((guidManager.GetAcMode() == AcMode.Ac) ? guidManager2.GetNullable() : guidManager2.GetNullable2());
			bool flag = guid == SystemManagerHelper12._id6;
			string text2 = null;
			if (flag && guidManager.GetFlag() && SystemManagerService7.TryGetValue(out var systemManagerService, out text2))
			{
				input = new CpuPerformanceStackService4(guidManager, PowerModeMode.PowerMode, guid, systemManagerService, null, Array.Empty<GuidManager2>());
				return true;
			}
			if (TryGetValueGuidManager3(guidManager, guidManager2, guid, out input, out text))
			{
				return true;
			}
			return false;
		}
		catch (Exception ex)
		{
			text = "Не удалось подготовить безопасный CPU power policy test: " + ex.Message;
			AppLogger.Error("[CpuPerformanceStack] Power policy test preparation failed", ex);
			return false;
		}
		finally
		{
			if (input == null)
			{
				Monitor.Exit(_syncRoot);
			}
		}
	}

	public bool TryGetValueString(out string value)
	{
		return TryGetValueBoolean(enabled: true, out value);
	}

	public bool TryGetValue2(out string value)
	{
		return TryGetValueBoolean(enabled: false, out value);
	}

	public bool? GetBoolean()
	{
		if (!_isEnabled5)
		{
			return null;
		}
		if (GetPowerModeMode() == PowerModeMode.PowerMode)
		{
			Guid guid = (_isEnabled4 ? _id : _id2);
			Guid id;
			return _systemManagerService7.TryGetValueGuid(out id) && id == guid;
		}
		if (GetPowerModeMode() == PowerModeMode.EppTemporaryScheme && _id3.HasValue)
		{
			if (SystemManagerHelper12.TryGetValue(out var id2) && !(id2 != _id3.Value))
			{
				bool flag = _guidManager3.GetAcMode() == AcMode.Ac;
				foreach (GuidManager2 readOnly in _readOnlyList)
				{
					uint num = (_isEnabled4 ? readOnly.GetUInt322() : readOnly.GetUInt323());
					if (!SystemManagerHelper12.TryGetValueGuid(_id3.Value, readOnly.GetGuid(), flag, out var count) || count != num)
					{
						return false;
					}
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public bool TryGetValueGuid(out Guid id)
	{
		if (GetPowerModeMode() == PowerModeMode.PowerMode && _systemManagerService7 != null)
		{
			return _systemManagerService7.TryGetValueGuid(out id);
		}
		id = Guid.Empty;
		return false;
	}

	public bool Validate()
	{
		AcMode acMode;
		return !SystemManagerHelper3.TryGetValue4(out acMode) || acMode != _guidManager3.GetAcMode();
	}

	public bool Validate2()
	{
		Dispose();
		return GetFlag();
	}

	public void Dispose()
	{
		if (_isEnabled3)
		{
			return;
		}
		_isEnabled3 = true;
		try
		{
			if (GetPowerModeMode() == PowerModeMode.EppTemporaryScheme)
			{
				SetFlag(TryGetValue3(_guidManager3.GetGuid(), _id3, out var text));
				if (!GetFlag())
				{
					AppLogger.Error("[CpuPerformanceStack] Temporary EPP scheme restore failed: " + text);
				}
			}
			else if (_isEnabled2)
			{
				Guid id = ((_guidManager3.GetAcMode() == AcMode.Ac) ? _guidManager3.GetNullable().GetValueOrDefault() : _guidManager3.GetNullable2().GetValueOrDefault());
				SetFlag(SystemManagerHelper3.TryGetValue3(_guidManager3.GetAcMode(), id, out var text2));
				if (!GetFlag())
				{
					AppLogger.Error("[CpuPerformanceStack] Power Mode restore failed: " + text2);
				}
			}
			_systemManagerService7?.Dispose();
			if (GetFlag() && (GetPowerModeMode() == PowerModeMode.EppTemporaryScheme || _isEnabled2))
			{
				DeletePath();
			}
		}
		finally
		{
			if (_isEnabled)
			{
				_isEnabled = false;
				Monitor.Exit(_syncRoot);
			}
		}
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	public static void RunAction()
	{
		if (!File.Exists(_name))
		{
			return;
		}
		try
		{
			if (!PowerModeModeManager.TryGetValue(GetDictionary(), out var powerModeModeManager))
			{
				AppLogger.Error("[CpuPerformanceStack] CPU power policy recovery marker is invalid.");
				return;
			}
			string text = string.Empty;
			bool flag;
			if (powerModeModeManager.GetPowerModeMode() == PowerModeMode.EppTemporaryScheme)
			{
				flag = TryGetValue3(powerModeModeManager.GetGuid(), powerModeModeManager.GetNullable(), out text);
			}
			else
			{
				Guid? guid = ((powerModeModeManager.GetAcMode() == AcMode.Ac) ? powerModeModeManager.GetNullable2() : powerModeModeManager.GetNullable3());
				flag = guid.HasValue && SystemManagerHelper3.TryGetValue3(powerModeModeManager.GetAcMode(), guid.Value, out text);
				if (!guid.HasValue)
				{
					text = "Recovery marker не содержит исходный Power Mode.";
				}
			}
			if (flag)
			{
				DeletePath();
				AppLogger.Info("[CpuPerformanceStack] Restored CPU power policy left by an interrupted analysis.");
			}
			else
			{
				AppLogger.Error("[CpuPerformanceStack] Startup CPU power policy recovery failed: " + text);
			}
		}
		catch (Exception exception)
		{
			AppLogger.Error("[CpuPerformanceStack] Startup CPU power policy recovery failed", exception);
		}
	}

	private bool TryGetValueBoolean(bool enabled, out string text)
	{
		_isEnabled4 = enabled;
		_isEnabled5 = true;
		if (GetPowerModeMode() == PowerModeMode.PowerMode)
		{
			if (!_isEnabled2)
			{
				EnsureDirectory(_guidManager3, GetPowerModeMode(), null, "PowerModePrepared");
				_isEnabled2 = true;
				SetFlag(enabled: false);
			}
			Guid guid = (enabled ? _id : _id2);
			Guid id;
			bool result = SystemManagerHelper3.TryGetValue2(_guidManager3.GetAcMode(), guid, out text) && SystemManagerHelper3.TryGetValueAcMode(_guidManager3.GetAcMode(), out id, out text) && id == guid;
			CleanupResources(enabled ? "EfficiencyApplied" : "PerformanceApplied");
			return result;
		}
		if (!_id3.HasValue)
		{
			text = "Временная схема EPP не была создана.";
			return false;
		}
		bool flag = _guidManager3.GetAcMode() == AcMode.Ac;
		foreach (GuidManager2 readOnly in _readOnlyList)
		{
			uint num = (enabled ? readOnly.GetUInt322() : readOnly.GetUInt323());
			if (!SystemManagerHelper12.TryGetValue2(_id3.Value, readOnly.GetGuid(), flag, num, out text) || !SystemManagerHelper12.TryGetValueGuid(_id3.Value, readOnly.GetGuid(), flag, out var count) || count != num)
			{
				if (text == null)
				{
					text = "Windows не подтвердила EPP value для " + readOnly.GetText() + ".";
				}
				return false;
			}
		}
		if (SystemManagerHelper.TryGetValueGuid(_id3.Value, out text) && SystemManagerHelper12.TryGetValue(out var id2) && !(id2 != _id3.Value))
		{
			CleanupResources(enabled ? "EfficiencyApplied" : "PerformanceApplied");
			text = null;
			return true;
		}
		if (text == null)
		{
			text = "Windows не подтвердила активацию временной EPP-схемы.";
		}
		return false;
	}

	private static bool TryGetValueGuidManager3(GuidManager3 guidManager3, GuidManager4 guidManager4, Guid? id, out CpuPerformanceStackService4 input3, out string text4)
	{
		input3 = null;
		bool flag = guidManager3.GetAcMode() == AcMode.Ac;
		List<GuidManager2> list = new List<GuidManager2>();
		bool result;
		string text5;
		foreach (TitleModel item in guidManager4.GetReadOnlyList().Where((TitleModel titleModel7) => titleModel7.GetText().StartsWith("ppm.epp.", StringComparison.Ordinal)))
		{
			uint? num = (flag ? item.GetNullable() : item.GetNullable2());
			if (num.HasValue)
			{
				bool? flag2 = SystemManagerHelper12.ResolveBoolean(item.Id, flag);
				result = false;
				if (flag2 == false && SystemManagerHelper12.TryGetValue3(item.Id, out var count, out var count2, out text5) && count < count2)
				{
					GuidManager2 guidManager5 = new GuidManager2();
					guidManager5.SetGuid(item.Id);
					guidManager5.SetText(item.GetText());
					guidManager5.SetNumber(num.Value);
					guidManager5.SetNumberUInt32(count2);
					guidManager5.SetNumber2(count);
					list.Add(guidManager5);
				}
			}
		}
		if (list.Count == 0)
		{
			text4 = "Доступные EPP settings не найдены, имеют некорректный range или контролируются Group Policy.";
			return false;
		}
		Guid guid = Guid.NewGuid();
		EnsureDirectory(guidManager3, PowerModeMode.EppTemporaryScheme, guid, "Prepared");
		bool flag3 = false;
		try
		{
			if (!SystemManagerHelper.TryGetValue(guidManager3.GetGuid(), guid, out text4))
			{
				result = false;
			}
			else
			{
				flag3 = true;
				CleanupResources("TemporaryCreated");
				GuidManager4 guidManager6 = SystemManagerHelper12.ResolveGuidManager4(guid);
				Guid id2;
				if (!IsValidGuidManager4(guidManager4, guidManager6, flag))
				{
					text4 = "Временная схема не унаследовала processor settings исходной схемы.";
					result = false;
				}
				else if (SystemManagerHelper.TryGetValueGuid(guid, out text4) && SystemManagerHelper12.TryGetValue(out id2) && !(id2 != guid))
				{
					CleanupResources("TemporaryActive");
					CpuPerformanceStackService4 cpuPerformanceStackService = new CpuPerformanceStackService4(guidManager3, PowerModeMode.EppTemporaryScheme, id, null, guid, list);
					cpuPerformanceStackService._isEnabled2 = true;
					cpuPerformanceStackService.SetFlag(enabled: false);
					input3 = cpuPerformanceStackService;
					result = true;
				}
				else
				{
					if (text4 == null)
					{
						text4 = "Windows не подтвердила активацию временной схемы.";
					}
					result = false;
				}
			}
		}
		finally
		{
			if (input3 == null && ((SystemManagerHelper.TryGetValueGuid(guidManager3.GetGuid(), out text5) && SystemManagerHelper12.TryGetValue(out var id3) && id3 == guidManager3.GetGuid()) & (!flag3 || SystemManagerHelper.TryGetValue2(guid, out text5))))
			{
				DeletePath();
			}
		}
		return result;
	}

	private static bool IsValidGuidManager4(GuidManager4 guidManager4, GuidManager4 guidManager42, bool flag2)
	{
		Dictionary<Guid, uint> source = guidManager4.GetReadOnlyList().Select((TitleModel titleModel2) => new
		{
			Id = titleModel2.Id,
			Value = (flag2 ? titleModel2.GetNullable() : titleModel2.GetNullable2())
		}).Where(input8 => input8.Value.HasValue)
			.ToDictionary(input9 => input9.Id, input10 => input10.Value.Value);
		Dictionary<Guid, uint> cache = guidManager42.GetReadOnlyList().Select((TitleModel titleModel3) => new
		{
			Id = titleModel3.Id,
			Value = (flag2 ? titleModel3.GetNullable() : titleModel3.GetNullable2())
		}).Where(input11 => input11.Value.HasValue)
			.ToDictionary(input12 => input12.Id, input13 => input13.Value.Value);
		uint value;
		return source.All((KeyValuePair<Guid, uint> keyValuePair4) => cache.TryGetValue(keyValuePair4.Key, out value) && value == keyValuePair4.Value);
	}

	private static bool TryGetValue3(Guid id, Guid? id2, out string text2)
	{
		string text3 = null;
		Guid id3;
		bool num = SystemManagerHelper.TryGetValueGuid(id, out text2) && SystemManagerHelper12.TryGetValue(out id3) && id3 == id;
		bool flag = !id2.HasValue || SystemManagerHelper.TryGetValue2(id2.Value, out text3);
		if (!num)
		{
			if (text2 == null)
			{
				text2 = "Исходная схема не была подтверждена как активная.";
			}
		}
		else if (!flag)
		{
			text2 = text3;
		}
		return num && flag;
	}

	private string GetText()
	{
		if (_systemManagerService7 != null && _systemManagerService7.TryGetValueGuid(out var id))
		{
			return id.ToString("D");
		}
		return "unavailable";
	}

	private static Dictionary<string, string> GetDictionary()
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		string[] array = File.ReadAllLines(_name);
		foreach (string text in array)
		{
			int num = text.IndexOf('=');
			if (num > 0)
			{
				dictionary[text.Substring(0, num)] = text.Substring(num + 1);
			}
		}
		return dictionary;
	}

	private static void EnsureDirectory(GuidManager3 guidManager3, PowerModeMode powerModeMode, Guid? id, string text3)
	{
		Directory.CreateDirectory(Path.GetDirectoryName(_name));
		FileStream fileStream = new FileStream(_name, FileMode.Create, FileAccess.Write, FileShare.Read);
		try
		{
			StreamWriter streamWriter = new StreamWriter(fileStream);
			try
			{
				streamWriter.WriteLine("version=2");
				streamWriter.WriteLine($"method={powerModeMode}");
				streamWriter.WriteLine("phase=" + text3);
				streamWriter.WriteLine($"scheme={guidManager3.GetGuid():D}");
				string text4;
				if (id.HasValue)
				{
					text4 = id.GetValueOrDefault().ToString("D");
					if (text4 != null)
					{
						goto IL_00ae;
					}
				}
				text4 = Guid.Empty.ToString("D");
				goto IL_00ae;
				IL_00fb:
				string text5;
				streamWriter.WriteLine("ac=" + (string)text5);
				Guid? nullable = guidManager3.GetNullable2();
				string text6;
				if (nullable.HasValue)
				{
					text6 = nullable.GetValueOrDefault().ToString("D");
					if (text6 != null)
					{
						goto IL_0148;
					}
				}
				text6 = Guid.Empty.ToString("D");
				goto IL_0148;
				IL_0148:
				streamWriter.WriteLine("dc=" + text6);
				streamWriter.WriteLine($"source={guidManager3.GetAcMode()}");
				streamWriter.Flush();
				fileStream.Flush(flushToDisk: true);
				return;
				IL_00ae:
				streamWriter.WriteLine("temporaryScheme=" + text4);
				nullable = guidManager3.GetNullable();
				if (nullable.HasValue)
				{
					text5 = nullable.GetValueOrDefault().ToString("D");
					if (text5 != null)
					{
						goto IL_00fb;
					}
				}
				text5 = Guid.Empty.ToString("D");
				goto IL_00fb;
			}
			finally
			{
				((IDisposable)streamWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	private static void CleanupResources(string value)
	{
		if (!File.Exists(_name))
		{
			return;
		}
		Dictionary<string, string> dictionary = GetDictionary();
		dictionary["phase"] = value;
		FileStream fileStream = new FileStream(_name, FileMode.Create, FileAccess.Write, FileShare.Read);
		try
		{
			StreamWriter streamWriter = new StreamWriter(fileStream);
			try
			{
				foreach (KeyValuePair<string, string> item in dictionary)
				{
					streamWriter.WriteLine(item.Key + "=" + item.Value);
				}
				streamWriter.Flush();
				fileStream.Flush(flushToDisk: true);
			}
			finally
			{
				((IDisposable)streamWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	private static void DeletePath()
	{
		try
		{
			File.Delete(_name);
		}
		catch (Exception exception)
		{
			AppLogger.WarnString("[CpuPerformanceStack] Could not remove the completed recovery marker", exception);
		}
	}
}
