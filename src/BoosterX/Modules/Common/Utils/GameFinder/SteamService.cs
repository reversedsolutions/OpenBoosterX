using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;
using Gameloop.Vdf;
using Microsoft.Win32;

namespace BoosterX.Modules.Common.Utils.GameFinder;

internal sealed class SteamService
{
	internal sealed class SubEntry
	{
		public IReadOnlyDictionary<string, IReadOnlyDictionary<string, ExistsModel>> ReadOnlyDictionary;
	}

	internal sealed class TextItem
	{
		private readonly Encoding _encoding;

		private readonly bool _flag;

		private readonly long _number;

		private readonly DateTime _dateTime;

		internal string Text { get; }

		private TextItem(string value, Encoding encoding, bool flag2, long count3, DateTime timestamp)
		{
			Text = value;
			_encoding = encoding;
			_flag = flag2;
			_number = count3;
			_dateTime = timestamp;
		}

		internal Encoding GetEncoding()
		{
			return _encoding;
		}

		internal bool GetFlag()
		{
			return _flag;
		}

		internal long GetNumber()
		{
			return _number;
		}

		internal DateTime GetDateTime()
		{
			return _dateTime;
		}

		internal static TextItem Create(string value)
		{
			FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			byte[] array;
			try
			{
				if (fileStream.Length > 8388608L)
				{
					throw new InvalidDataException("Steam VDF is too large.");
				}
				array = new byte[fileStream.Length];
				int num;
				for (int i = 0; i < array.Length; i += num)
				{
					num = fileStream.Read(array, i, array.Length - i);
					if (num == 0)
					{
						break;
					}
				}
			}
			finally
			{
				((IDisposable)fileStream).Dispose();
			}
			Encoding encoding = _uTF8Encoding;
			bool flag;
			int num2 = ((flag = array.Length >= 3 && array[0] == 239 && array[1] == 187 && array[2] == 191) ? 3 : 0);
			if (array.Length >= 2 && array[0] == byte.MaxValue && array[1] == 254)
			{
				encoding = Encoding.Unicode;
				flag = true;
				num2 = 2;
			}
			else if (array.Length >= 2 && array[0] == 254 && array[1] == byte.MaxValue)
			{
				encoding = Encoding.BigEndianUnicode;
				flag = true;
				num2 = 2;
			}
			return new TextItem(encoding.GetString(array, num2, array.Length - num2), encoding, flag, array.LongLength, File.GetLastWriteTimeUtc(value));
		}

		internal static void DeletePath(string value, string text, Encoding encoding, bool flag3, long count4, DateTime timestamp)
		{
			if (new FileInfo(value).Length == count4 && !(File.GetLastWriteTimeUtc(value) != timestamp))
			{
				string text2 = value + ".boosterx." + Guid.NewGuid().ToString("N") + ".tmp";
				try
				{
					byte[] bytes = encoding.GetBytes(text);
					byte[] array = (flag3 ? encoding.GetPreamble() : Array.Empty<byte>());
					FileStream fileStream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None);
					try
					{
						if (array.Length != 0)
						{
							fileStream.Write(array, 0, array.Length);
						}
						fileStream.Write(bytes, 0, bytes.Length);
						fileStream.Flush(flushToDisk: true);
					}
					finally
					{
						((IDisposable)fileStream).Dispose();
					}
					File.Replace(text2, value, null, ignoreMetadataErrors: true);
					return;
				}
				finally
				{
					if (File.Exists(text2))
					{
						File.Delete(text2);
					}
				}
			}
			throw new IOException(LocalizationService.GetString("SteamOptimizationConfigChanged"));
		}
	}

	private static readonly UTF8Encoding _uTF8Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);

	private static readonly string[] _entries = new string[3] { "UserLocalConfigStore", "friends", "PersonaName" };

	internal Int64Handler2Manager GetInt64Handler2Manager()
	{
		Int64Handler2 int64Handler = GetInt64Handler2();
		Int64Handler2Manager int64Handler2Manager = new Int64Handler2Manager(int64Handler);
		if (!int64Handler.Validate())
		{
			return int64Handler2Manager;
		}
		CleanupResources(int64Handler2Manager);
		try
		{
			string path = Path.Combine(int64Handler.GetText(), "userdata");
			if (!Directory.Exists(path))
			{
				return int64Handler2Manager;
			}
			ulong result;
			foreach (string item in Directory.EnumerateDirectories(path).Where((string value11) => ulong.TryParse(Path.GetFileName(value11), out result)).OrderBy((string value12) => value12, StringComparer.OrdinalIgnoreCase))
			{
				string text = Path.Combine(item, "config", "localconfig.vdf");
				if (File.Exists(text))
				{
					int64Handler2Manager.GetList().Add(ResolveDictionaryManager6(int64Handler.GetText(), item, text));
				}
			}
		}
		catch (Exception exception)
		{
			int64Handler2Manager.SetText("SteamOptimizationReadFailed");
			AppLogger.WarnString("Steam accounts could not be enumerated.", exception);
		}
		return int64Handler2Manager;
	}

	internal DictionaryEntry7 ResolveDictionaryEntry7(Int64Handler2Manager int64Handler2Manager, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ExistsModel>> map)
	{
		SubEntry subEntry2 = new SubEntry();
		subEntry2.ReadOnlyDictionary = map;
		DictionaryEntry7 dictionaryEntry = new DictionaryEntry7();
		if (int64Handler2Manager == null || !(int64Handler2Manager.GetInt64Handler2()?.Validate()).GetValueOrDefault())
		{
			dictionaryEntry.SetText("SteamOptimizationNotFound");
			return dictionaryEntry;
		}
		if (Validate())
		{
			dictionaryEntry.SetText("SteamOptimizationCloseSteam");
			return dictionaryEntry;
		}
		Int64Handler2Manager int64Handler2Manager2 = GetInt64Handler2Manager();
		if (!int64Handler2Manager2.GetInt64Handler2().Validate())
		{
			dictionaryEntry.SetText("SteamOptimizationNotFound");
			return dictionaryEntry;
		}
		SchemaVersionModel3 schemaVersionModel = GetSchemaVersionModel3();
		bool flag = false;
		foreach (DictionaryManager6 item in int64Handler2Manager2.GetList())
		{
			flag |= ContainsItem(schemaVersionModel, item.GetText(), item.GetDictionary2());
		}
		if ((flag |= ContainsItem(schemaVersionModel, "@global", int64Handler2Manager2.GetDictionary2())) && !Matches(schemaVersionModel))
		{
			dictionaryEntry.SetText("SteamOptimizationBaselineFailed");
			return dictionaryEntry;
		}
		using (List<DictionaryManager6>.Enumerator enumerator = int64Handler2Manager2.GetList().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SubEntry subEntry = subEntry2;
				DictionaryManager6 dictionaryManager6 = enumerator.Current;
				DictionaryManager6 dictionaryManager7 = int64Handler2Manager.GetList().FirstOrDefault((DictionaryManager6 dictionaryMana6) => string.Equals(dictionaryMana6.GetText(), dictionaryManager6.GetText(), StringComparison.OrdinalIgnoreCase));
				if (dictionaryManager7 == null)
				{
					CleanupResourcesDictionaryEntry7(dictionaryEntry, "SteamOptimizationConfigChanged");
					continue;
				}
				foreach (LocalModeEntry localModeEntry in dictionaryManager6.GetDictionary().Values)
				{
					IReadOnlyDictionary<string, ExistsModel> value3;
					MaterialIconKindManager[] array = SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where((MaterialIconKindManager materialIconKi2) => materialIconKi2.GetBoosterXOptionKind31() == (BoosterXOptionKind31)0 && materialIconKi2.GetLocalMode() == localModeEntry.GetLocalMode() && subEntry.ReadOnlyDictionary.TryGetValue(materialIconKi2.GetText(), out value3) && value3.ContainsKey(dictionaryManager6.GetText())).ToArray();
					if (array.Length == 0)
					{
						continue;
					}
					try
					{
						if (!dictionaryManager7.GetDictionary().TryGetValue(localModeEntry.GetLocalMode(), out var value) || value.GetNumber() != localModeEntry.GetNumber() || value.GetDateTime() != localModeEntry.GetDateTime())
						{
							throw new IOException(LocalizationService.GetString("SteamOptimizationConfigChanged"));
						}
						CleanupResourcesString(dictionaryManager6.GetText(), localModeEntry, array, subEntry.ReadOnlyDictionary);
					}
					catch (Exception ex)
					{
						AppLogger.WarnString("Steam configuration could not be updated: " + dictionaryManager6.GetText(), ex);
						MaterialIconKindManager[] array2 = array;
						foreach (MaterialIconKindManager materialIconKindManager in array2)
						{
							dictionaryEntry.GetDictionary()[materialIconKindManager.GetText()] = ex.Message;
						}
					}
				}
			}
		}
		ApplyInt64Handler2Manager(int64Handler2Manager, int64Handler2Manager2, subEntry2.ReadOnlyDictionary, dictionaryEntry);
		WriteRegistryValue(int64Handler2Manager, int64Handler2Manager2, subEntry2.ReadOnlyDictionary, dictionaryEntry);
		Int64Handler2Manager int64Handler2Manager3 = GetInt64Handler2Manager();
		foreach (MaterialIconKindManager item2 in SteamLibrarySettingsCatalog.GetMaterialIconKindManager())
		{
			if (!subEntry2.ReadOnlyDictionary.TryGetValue(item2.GetText(), out var value2))
			{
				continue;
			}
			bool flag2 = true;
			foreach (KeyValuePair<string, ExistsModel> item3 in value2)
			{
				if (!TryGetValue(int64Handler2Manager3, item2, item3.Key, out var existsModel) || !existsModel.Equals(item3.Value))
				{
					flag2 = false;
					break;
				}
			}
			if (flag2 && !dictionaryEntry.GetDictionary().ContainsKey(item2.GetText()))
			{
				dictionaryEntry.GetHashSet().Add(item2.GetText());
			}
			else if (!dictionaryEntry.GetDictionary().ContainsKey(item2.GetText()))
			{
				dictionaryEntry.GetDictionary()[item2.GetText()] = "SteamOptimizationVerificationFailed";
			}
		}
		return dictionaryEntry;
	}

	private static bool ContainsItem(SchemaVersionModel3 schemaVersionModel3, string text, IReadOnlyDictionary<string, ExistsModel> map)
	{
		if (!schemaVersionModel3.Accounts.TryGetValue(text, out var value))
		{
			value = new Dictionary<string, ExistsModel>(StringComparer.OrdinalIgnoreCase);
			schemaVersionModel3.Accounts[text] = value;
		}
		bool result = false;
		foreach (KeyValuePair<string, ExistsModel> item in map)
		{
			if (!value.ContainsKey(item.Key))
			{
				value[item.Key] = item.Value.CreateExistsModel();
				result = true;
			}
		}
		return result;
	}

	private static bool TryGetValue(Int64Handler2Manager int64Handler2Manager, MaterialIconKindManager materialIconKindManager, string text2, out ExistsModel existsModel)
	{
		existsModel = null;
		if (materialIconKindManager.GetBoosterXOptionKind31() != 0)
		{
			if (string.Equals(text2, "@global", StringComparison.Ordinal))
			{
				return int64Handler2Manager.GetDictionary2().TryGetValue(materialIconKindManager.GetText(), out existsModel);
			}
			return false;
		}
		DictionaryManager6 dictionaryManager = int64Handler2Manager.GetList().FirstOrDefault((DictionaryManager6 dictionaryMana17) => string.Equals(dictionaryMana17.GetText(), text2, StringComparison.OrdinalIgnoreCase));
		if (dictionaryManager != null && dictionaryManager.GetText3() != null)
		{
			return false;
		}
		return dictionaryManager.GetDictionary2().TryGetValue(materialIconKindManager.GetText(), out existsModel);
	}

	internal static bool Validate()
	{
		Process[] processesByName = Process.GetProcessesByName("steam");
		try
		{
			return processesByName.Length != 0;
		}
		finally
		{
			Process[] array = processesByName;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Dispose();
			}
		}
	}

	private static Int64Handler2 GetInt64Handler2()
	{
		foreach (string item in GetString())
		{
			string text = item?.Trim().Trim('"').Replace('/', '\\');
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = Path.Combine(text, "steam.exe");
				if (File.Exists(text2))
				{
					FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text2);
					return new Int64Handler2(text, text2, versionInfo.FileVersion ?? string.Empty, ReadRegistryValue());
				}
			}
		}
		return new Int64Handler2(null, null, null);
	}

	private static long? ReadRegistryValue()
	{
		RegistryView[] array = new RegistryView[2]
		{
			RegistryView.Registry32,
			RegistryView.Registry64
		};
		foreach (RegistryView view in array)
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Valve\\Steam");
			object obj = registryKey2?.GetValue("Version");
			if (obj != null)
			{
				try
				{
					return Convert.ToInt64(obj, CultureInfo.InvariantCulture);
				}
				catch (Exception ex) when (ex is FormatException || ex is InvalidCastException || ex is OverflowException)
				{
					AppLogger.WarnString("Steam build ID could not be read from the registry.", ex);
				}
			}
		}
		return null;
	}

	private static IEnumerable<string> GetString()
	{
		using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Valve\\Steam"))
		{
			yield return registryKey?.GetValue("SteamPath") as string;
		}
		RegistryView[] array = new RegistryView[2]
		{
			RegistryView.Registry32,
			RegistryView.Registry64
		};
		foreach (RegistryView view in array)
		{
			using RegistryKey registryKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view);
			using RegistryKey registryKey2 = registryKey.OpenSubKey("SOFTWARE\\Valve\\Steam");
			yield return registryKey2?.GetValue("InstallPath") as string;
		}
	}

	private static void CleanupResources(Int64Handler2Manager int64Handler2Manager)
	{
		try
		{
			string text = Path.Combine(int64Handler2Manager.GetInt64Handler2().GetText(), "config", "config.vdf");
			if (File.Exists(text))
			{
				TextItem textItem = TextItem.Create(text);
				RunAction(textItem.Text);
				DictionaryManager3 dictionaryManager = new DictionaryManager3(textItem.Text);
				int64Handler2Manager.GetDictionary()[LocalMode.Global] = new LocalModeEntry(LocalMode.Global, text, textItem.GetNumber(), textItem.GetDateTime());
				foreach (MaterialIconKindManager item in SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where((MaterialIconKindManager materialIconKi13) => materialIconKi13.GetBoosterXOptionKind31() != 0 && !materialIconKi13.Validate() && materialIconKi13.GetLocalMode() == LocalMode.Global))
				{
					int64Handler2Manager.GetDictionary2()[item.GetText()] = item.ResolveExistsModelDictionaryManager3(dictionaryManager);
				}
			}
			foreach (MaterialIconKindManager item2 in SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where((MaterialIconKindManager materialIconKi14) => materialIconKi14.GetBoosterXOptionKind31() != 0 && materialIconKi14.Validate()))
			{
				int64Handler2Manager.GetDictionary2()[item2.GetText()] = ReadRegistryValueMaterialIconKindManager(item2);
			}
		}
		catch (Exception exception)
		{
			int64Handler2Manager.SetText("SteamOptimizationReadFailed");
			AppLogger.WarnString("Steam global configuration could not be read.", exception);
		}
	}

	private static ExistsModel ReadRegistryValueMaterialIconKindManager(MaterialIconKindManager materialIconKindManager)
	{
		using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(materialIconKindManager.GetText8());
		object obj = registryKey?.GetValue(materialIconKindManager.GetText9(), null, RegistryValueOptions.DoNotExpandEnvironmentNames);
		if (materialIconKindManager.GetBoosterXOptionKind39() == (BoosterXOptionKind39)1)
		{
			return ExistsModel.CreateString((!(obj is string value) || string.IsNullOrWhiteSpace(value)) ? "0" : "1", 0);
		}
		return (obj == null) ? ExistsModel.Create(0) : ExistsModel.CreateString(Convert.ToInt64(obj, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture), 0);
	}

	private static DictionaryManager6 ResolveDictionaryManager6(string value, string text, string text2)
	{
		string text3 = text2.Substring(value.TrimEnd('\\').Length + 1);
		DictionaryManager6 dictionaryManager = new DictionaryManager6(text3);
		LocalMode[] array = new LocalMode[2]
		{
			LocalMode.Local,
			LocalMode.Shared
		};
		foreach (LocalMode localMode in array)
		{
			string text4 = ((localMode == LocalMode.Local) ? text2 : Path.Combine(text, "7", "remote", "sharedconfig.vdf"));
			if (!File.Exists(text4))
			{
				continue;
			}
			try
			{
				TextItem textItem = TextItem.Create(text4);
				RunAction(textItem.Text);
				DictionaryManager3 dictionaryManager2 = new DictionaryManager3(textItem.Text);
				if (localMode == LocalMode.Local && dictionaryManager2.TryGetValue(_entries, out var text5) && !string.IsNullOrWhiteSpace(text5))
				{
					dictionaryManager.SetText(text5.Trim());
				}
				dictionaryManager.GetDictionary()[localMode] = new LocalModeEntry(localMode, text4, textItem.GetNumber(), textItem.GetDateTime());
				foreach (MaterialIconKindManager item in SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where((MaterialIconKindManager materialIconKi4) => materialIconKi4.GetBoosterXOptionKind31() == (BoosterXOptionKind31)0 && materialIconKi4.GetLocalMode() == localMode))
				{
					dictionaryManager.GetDictionary2()[item.GetText()] = item.ResolveExistsModelDictionaryManager3(dictionaryManager2);
				}
			}
			catch (Exception exception)
			{
				dictionaryManager.SetTextString("SteamOptimizationReadFailed");
				AppLogger.WarnString($"Steam configuration could not be read: {text3} ({localMode})", exception);
			}
		}
		return dictionaryManager;
	}

	private static void CleanupResourcesString(string value, LocalModeEntry localModeEntry, IReadOnlyList<MaterialIconKindManager> items, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ExistsModel>> map)
	{
		TextItem textItem = TextItem.Create(localModeEntry.GetText());
		if (textItem.GetNumber() == localModeEntry.GetNumber() && !(textItem.GetDateTime() != localModeEntry.GetDateTime()))
		{
			if ((File.GetAttributes(localModeEntry.GetText()) & FileAttributes.ReadOnly) != 0)
			{
				throw new UnauthorizedAccessException(LocalizationService.GetString("SteamOptimizationReadOnly"));
			}
			string text = textItem.Text;
			foreach (MaterialIconKindManager item in items)
			{
				if (map.TryGetValue(item.GetText(), out var value2) && value2.TryGetValue(value, out var value3))
				{
					text = item.FormatText(text, value3);
				}
			}
			if (!string.Equals(text, textItem.Text, StringComparison.Ordinal))
			{
				RunAction(text);
				if (Validate())
				{
					throw new IOException(LocalizationService.GetString("SteamOptimizationCloseSteam"));
				}
				TextItem.DeletePath(localModeEntry.GetText(), text, textItem.GetEncoding(), textItem.GetFlag(), textItem.GetNumber(), textItem.GetDateTime());
			}
			return;
		}
		throw new IOException(LocalizationService.GetString("SteamOptimizationConfigChanged"));
	}

	private static void ApplyInt64Handler2Manager(Int64Handler2Manager int64Handler2Manager, Int64Handler2Manager int64Handler2Manager2, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ExistsModel>> map, DictionaryEntry7 dictionaryEntry7)
	{
		IReadOnlyDictionary<string, ExistsModel> value3;
		MaterialIconKindManager[] array = SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where((MaterialIconKindManager materialIconKi8) => materialIconKi8.GetBoosterXOptionKind31() != 0 && !materialIconKi8.Validate() && materialIconKi8.GetLocalMode() == LocalMode.Global && map.TryGetValue(materialIconKi8.GetText(), out value3) && value3.ContainsKey("@global")).ToArray();
		if (array.Length == 0)
		{
			return;
		}
		try
		{
			if (!int64Handler2Manager2.GetDictionary().TryGetValue(LocalMode.Global, out var value) || !int64Handler2Manager.GetDictionary().TryGetValue(LocalMode.Global, out var value2) || value2.GetNumber() != value.GetNumber() || value2.GetDateTime() != value.GetDateTime())
			{
				throw new IOException(LocalizationService.GetString("SteamOptimizationConfigChanged"));
			}
			CleanupResourcesString("@global", value, array, map);
		}
		catch (Exception ex)
		{
			AppLogger.WarnString("Steam global VDF configuration could not be updated.", ex);
			MaterialIconKindManager[] array2 = array;
			foreach (MaterialIconKindManager materialIconKindManager in array2)
			{
				dictionaryEntry7.GetDictionary()[materialIconKindManager.GetText()] = ex.Message;
			}
		}
	}

	private static void WriteRegistryValue(Int64Handler2Manager int64Handler2Manager, Int64Handler2Manager int64Handler2Manager2, IReadOnlyDictionary<string, IReadOnlyDictionary<string, ExistsModel>> map, DictionaryEntry7 dictionaryEntry7)
	{
		IReadOnlyDictionary<string, ExistsModel> value3;
		foreach (MaterialIconKindManager item in SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where((MaterialIconKindManager materialIconKi19) => materialIconKi19.Validate() && map.TryGetValue(materialIconKi19.GetText(), out value3) && value3.ContainsKey("@global")))
		{
			try
			{
				ExistsModel existsModel = map[item.GetText()]["@global"];
				if (int64Handler2Manager.GetDictionary2().TryGetValue(item.GetText(), out var value) && int64Handler2Manager2.GetDictionary2().TryGetValue(item.GetText(), out var value2) && value.Equals(value2))
				{
					if (value2.Equals(existsModel))
					{
						continue;
					}
					using (RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(item.GetText8(), writable: true) ?? throw new UnauthorizedAccessException(LocalizationService.GetString("SteamOptimizationReadOnly")))
					{
						if (!existsModel.Exists)
						{
							registryKey.DeleteValue(item.GetText9(), throwOnMissingValue: false);
							continue;
						}
						if (!item.TryGetValue(existsModel, out var flag))
						{
							throw new InvalidDataException(LocalizationService.GetString("SteamOptimizationVerificationFailed"));
						}
						if (item.GetBoosterXOptionKind39() == (BoosterXOptionKind39)1)
						{
							if (flag)
							{
								registryKey.SetValue(item.GetText9(), "\"" + int64Handler2Manager2.GetInt64Handler2().GetText2() + "\" -silent", RegistryValueKind.String);
							}
							else
							{
								registryKey.DeleteValue(item.GetText9(), throwOnMissingValue: false);
							}
						}
						else
						{
							registryKey.SetValue(item.GetText9(), flag ? 1 : 0, RegistryValueKind.DWord);
						}
					}
					continue;
				}
				throw new IOException(LocalizationService.GetString("SteamOptimizationConfigChanged"));
			}
			catch (Exception ex)
			{
				AppLogger.WarnString("Steam registry setting could not be updated: " + item.GetText(), ex);
				dictionaryEntry7.GetDictionary()[item.GetText()] = ex.Message;
			}
		}
	}

	private static void RunAction(string value)
	{
		VdfSerializerSettings settings = new VdfSerializerSettings
		{
			UsesEscapeSequences = true,
			UsesConditionals = true,
			MaximumTokenSize = 4194304
		};
		VdfConvert.Deserialize(value, settings);
	}

	private static SchemaVersionModel3 GetSchemaVersionModel3()
	{
		string value = RegistryStorageService.ReadString("SteamOptimizationBaselineV1", "BoosterX");
		if (string.IsNullOrWhiteSpace(value))
		{
			return SchemaVersionModel3.GetInstance();
		}
		try
		{
			SchemaVersionModel3 schemaVersionModel = JsonConvert.DeserializeObject<SchemaVersionModel3>(value);
			if (schemaVersionModel != null && schemaVersionModel.SchemaVersion == 1 && schemaVersionModel.Accounts != null)
			{
				schemaVersionModel.Accounts = new Dictionary<string, Dictionary<string, ExistsModel>>(schemaVersionModel.Accounts, StringComparer.OrdinalIgnoreCase);
				string[] array = schemaVersionModel.Accounts.Keys.ToArray();
				foreach (string key in array)
				{
					schemaVersionModel.Accounts[key] = new Dictionary<string, ExistsModel>(schemaVersionModel.Accounts[key] ?? new Dictionary<string, ExistsModel>(), StringComparer.OrdinalIgnoreCase);
				}
				return schemaVersionModel;
			}
			return SchemaVersionModel3.GetInstance();
		}
		catch (BoosterXException3 exception)
		{
			AppLogger.WarnString("Steam optimization baseline could not be read.", exception);
			return SchemaVersionModel3.GetInstance();
		}
	}

	private static bool Matches(SchemaVersionModel3 schemaVersionModel3)
	{
		string text = JsonConvert.FormatText13(schemaVersionModel3, (JsonSerializerResult3)0);
		RegistryStorageService.WriteString("SteamOptimizationBaselineV1", text, "BoosterX");
		return string.Equals(RegistryStorageService.ReadString("SteamOptimizationBaselineV1", "BoosterX"), text, StringComparison.Ordinal);
	}

	private static void CleanupResourcesDictionaryEntry7(DictionaryEntry7 dictionaryEntry7, string text)
	{
		foreach (MaterialIconKindManager item in SteamLibrarySettingsCatalog.GetMaterialIconKindManager().Where((MaterialIconKindManager materialIconKi15) => materialIconKi15.GetBoosterXOptionKind31() == (BoosterXOptionKind31)0))
		{
			dictionaryEntry7.GetDictionary()[item.GetText()] = text;
		}
	}
}
