using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using DevicesHelper;

namespace BoosterX.Core;

internal static class CryptoHelper
{
	private static readonly string[] _entries = new string[5] { "DEFAULT", "OPTIMAL", "BEST", "ON", "OFF" };

	internal static bool IsValidIsEditableDto(IsEditableDto isEditableDto)
	{
		if (isEditableDto?.Tweaks != null && isEditableDto.Tweaks.All((TweakTypeDto tweakTypeDto5) => tweakTypeDto5?.TweakType != "POWER"))
		{
			return !TweakCheckerService.CreateBoolean(isEditableDto);
		}
		return false;
	}

	internal static CryptoResult TryResolve(IsEditableDto isEditableDto, string text, out ByteManager byteManager, out string text3)
	{
		byteManager = null;
		text3 = null;
		if (isEditableDto?.Tweaks != null && isEditableDto.Tweaks.Count != 0)
		{
			bool flag;
			switch (isEditableDto.Type)
			{
			default:
				flag = false;
				break;
			case "IMPORT":
			case "DEBLOAT":
			case "SCRIPT":
				flag = true;
				break;
			}
			if (flag)
			{
				return (CryptoResult)1;
			}
			bool flag2 = isEditableDto.Tweaks.Any((TweakTypeDto tweakTypeDto6) => tweakTypeDto6.TweakType == "CHECK");
			byte[] array = new byte[isEditableDto.Tweaks.Count * 2];
			Dictionary<int, string> dictionary = new Dictionary<int, string>();
			int num = 0;
			string text4;
			while (true)
			{
				if (num < isEditableDto.Tweaks.Count)
				{
					TweakTypeDto tweakTypeDto7 = isEditableDto.Tweaks[num];
					byte byteValue;
					byte byteValue2;
					if (tweakTypeDto7.TweakType == "CHECK")
					{
						byteValue = ResolveByteString(text);
						if (byteValue == 0)
						{
							text3 = $"step {num}: detector returned unrecognized state '{text}'";
							return (CryptoResult)2;
						}
						byteValue2 = byte.MaxValue;
					}
					else if (Validate(tweakTypeDto7.TweakType))
					{
						if (!flag2)
						{
							text3 = $"step {num}: command type {tweakTypeDto7.TweakType} has no CHECK detector";
							return (CryptoResult)1;
						}
						if (!TryGetValue4(tweakTypeDto7, text, out byteValue2, out byteValue))
						{
							if (!IsValidIsEditableDto2(isEditableDto, tweakTypeDto7))
							{
								text3 = $"step {num}: detector state '{text}' has no matching value";
								return (CryptoResult)2;
							}
							byteValue = ResolveByteString(text);
							if (byteValue == 0)
							{
								text3 = $"step {num}: detector returned unrecognized state '{text}'";
								return (CryptoResult)2;
							}
							byteValue2 = byte.MaxValue;
						}
					}
					else
					{
						if (!TryGetValueTweakTypeDto(tweakTypeDto7, out text4, out var text5, out var text6, out var flag3))
						{
							if (flag3)
							{
								array[num * 2] = 0;
								array[num * 2 + 1] = byte.MaxValue;
								goto IL_01f9;
							}
							text3 = $"step {num} ({tweakTypeDto7.TweakType}): {text6}";
							return (CryptoResult)2;
						}
						if (!string.IsNullOrWhiteSpace(text5))
						{
							if (!TryGetValue4(tweakTypeDto7, text5, out byteValue2, out byteValue))
							{
								text3 = $"step {num}: state '{text5}' has no matching value";
								return (CryptoResult)2;
							}
						}
						else if (!TryGetValue3(tweakTypeDto7, text4, out byteValue2, out byteValue))
						{
							if (isEditableDto.Type == "CUSTOM_VALUE" && IsValidTweakTypeDto(tweakTypeDto7) && TryGetValue6(text4, out var text7))
							{
								byteValue2 = byte.MaxValue;
								byteValue = 0;
								dictionary[num] = text7;
							}
							else
							{
								if (!IsValidTweakTypeDto2(tweakTypeDto7))
								{
									break;
								}
								byteValue2 = byte.MaxValue;
								byteValue = ResolveByteString(text);
								dictionary[num] = text4;
							}
						}
					}
					array[num * 2] = byteValue;
					array[num * 2 + 1] = byteValue2;
					goto IL_01f9;
				}
				ByteManager byteManager2 = new ByteManager();
				byteManager2.SetByte(ComputeHash(isEditableDto));
				byteManager2.SetByte2(array);
				byteManager2.SetText(FormatTextReadOnlyDictionary(dictionary));
				byteManager = byteManager2;
				return (CryptoResult)0;
				IL_01f9:
				num++;
			}
			text3 = $"step {num}: readable value '{text4}' is not declared in JSON";
			return (CryptoResult)2;
		}
		text3 = "tweak has no steps";
		return (CryptoResult)2;
	}

	internal static BoosterXOptionKind14Manager ResolveBoosterXOptionKind14Manager(IsEditableDto isEditableDto, string text, byte[] bytes, byte[] bytes2, string text4)
	{
		if (TryResolve(isEditableDto, text, out var byteManager, out var text5) != 0)
		{
			return CreateBoosterXOptionKind14Manager(text5 ?? "current state cannot be captured");
		}
		if (bytes != null && bytes.Length == 8 && bytes2 != null && bytes2.Length != 0)
		{
			if (ByteHelper.IsValidByte(bytes, byteManager.GetByte()))
			{
				if (!TryGetValue2(isEditableDto, bytes2, text4, out var text6))
				{
					return CreateBoosterXOptionKind14Manager(text6);
				}
				bool flag = ByteHelper.IsValidByte(bytes2, byteManager.GetByte2()) && string.Equals(text4 ?? string.Empty, byteManager.GetText() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
				BoosterXOptionKind14Manager boosterXOptionKind14Manager = new BoosterXOptionKind14Manager();
				boosterXOptionKind14Manager.SetBoosterXOptionKind14((!flag) ? ((BoosterXOptionKind14)1) : ((BoosterXOptionKind14)0));
				boosterXOptionKind14Manager.SetByte(bytes2.ToArray());
				boosterXOptionKind14Manager.SetText(text4);
				return boosterXOptionKind14Manager;
			}
			if (!TryGetValueByte(bytes2, out var text7))
			{
				return CreateBoosterXOptionKind14Manager("JSON changed and saved steps have no common DEFAULT/OPTIMAL/BEST/ON/OFF state");
			}
			if (!TryGetValue(isEditableDto, text7, out var bytes3, out var text8))
			{
				return CreateBoosterXOptionKind14Manager("JSON changed and " + text7 + " fallback is unavailable: " + text8);
			}
			BoosterXOptionKind14Manager boosterXOptionKind14Manager2 = new BoosterXOptionKind14Manager();
			boosterXOptionKind14Manager2.SetBoosterXOptionKind14((!ByteHelper.IsValidByte(bytes3, byteManager.GetByte2())) ? ((BoosterXOptionKind14)1) : ((BoosterXOptionKind14)0));
			boosterXOptionKind14Manager2.SetFlag(enabled: true);
			boosterXOptionKind14Manager2.SetByte(bytes3);
			boosterXOptionKind14Manager2.SetTextString(text7);
			return boosterXOptionKind14Manager2;
		}
		return CreateBoosterXOptionKind14Manager("profile H/V payload is invalid");
	}

	internal static bool TryGetValue(IsEditableDto isEditableDto, string text, out byte[] bytes, out string text3)
	{
		bytes = null;
		text3 = null;
		if (isEditableDto?.Tweaks != null && isEditableDto.Tweaks.Count != 0)
		{
			byte b = ResolveByteString(text);
			if (b == 0)
			{
				text3 = "unsupported semantic '" + text + "'";
				return false;
			}
			byte[] array = new byte[isEditableDto.Tweaks.Count * 2];
			int num = 0;
			TweakTypeDto tweakTypeDto;
			while (true)
			{
				if (num < isEditableDto.Tweaks.Count)
				{
					tweakTypeDto = isEditableDto.Tweaks[num];
					if (tweakTypeDto.TweakType == "CHECK")
					{
						array[num * 2] = b;
						array[num * 2 + 1] = byte.MaxValue;
					}
					else
					{
						if (!TryGetValue4(tweakTypeDto, text, out var byteValue, out var byteValue2))
						{
							if (!IsValidIsEditableDto2(isEditableDto, tweakTypeDto))
							{
								break;
							}
							byteValue = byte.MaxValue;
							byteValue2 = b;
						}
						array[num * 2] = byteValue2;
						array[num * 2 + 1] = byteValue;
					}
					num++;
					continue;
				}
				bytes = array;
				return true;
			}
			text3 = $"step {num} ({tweakTypeDto.TweakType}) has no {text} value";
			return false;
		}
		text3 = "tweak has no steps";
		return false;
	}

	internal static bool TryGetValueIsEditableDto(IsEditableDto isEditableDto, string text, out byte[] bytes, out string text3)
	{
		bytes = null;
		text3 = null;
		if (isEditableDto?.Tweaks != null && isEditableDto.Tweaks.Count != 0)
		{
			byte[] array = new byte[isEditableDto.Tweaks.Count * 2];
			int num = 0;
			while (true)
			{
				if (num < isEditableDto.Tweaks.Count)
				{
					TweakTypeDto tweakTypeDto = isEditableDto.Tweaks[num];
					if (!(tweakTypeDto.TweakType == "CHECK"))
					{
						int num2 = tweakTypeDto.Values?.FindIndex((ValueTypesDto valueTypesDto11) => string.Equals(valueTypesDto11.ValueName, text, StringComparison.Ordinal)) ?? (-1);
						if (num2 < 0 || num2 >= 255)
						{
							break;
						}
						array[num * 2] = ResolveByte(tweakTypeDto.Values[num2].ValueTypes);
						array[num * 2 + 1] = (byte)num2;
						num++;
						continue;
					}
					text3 = $"step {num}: named value cannot drive a CHECK detector";
					return false;
				}
				bytes = array;
				return true;
			}
			text3 = $"step {num}: value '{text}' is not declared";
			return false;
		}
		text3 = "tweak has no steps";
		return false;
	}

	internal static bool TryGetValue2(IsEditableDto isEditableDto, byte[] bytes, string text2, out string text3)
	{
		text3 = null;
		if (isEditableDto?.Tweaks != null && bytes != null && bytes.Length == isEditableDto.Tweaks.Count * 2)
		{
			if (!TryGetValueString(text2, out var map))
			{
				text3 = "profile exact-value payload is invalid";
				return false;
			}
			if (map.Keys.Any((int value2) => value2 >= isEditableDto.Tweaks.Count))
			{
				text3 = "profile exact-value step index is out of range";
				return false;
			}
			int num = 0;
			byte b2;
			while (true)
			{
				if (num < isEditableDto.Tweaks.Count)
				{
					TweakTypeDto tweakTypeDto = isEditableDto.Tweaks[num];
					byte b = bytes[num * 2];
					b2 = bytes[num * 2 + 1];
					bool flag = map.ContainsKey(num);
					if (tweakTypeDto.TweakType == "CHECK")
					{
						if (b2 != byte.MaxValue || FormatText2(b) == null || flag)
						{
							text3 = $"step {num}: CHECK state is invalid";
							return false;
						}
					}
					else if (b2 == byte.MaxValue)
					{
						if ((!flag || !IsValidTweakTypeDto2(tweakTypeDto)) && (!(tweakTypeDto.TweakType == "TASK") || b != 0 || flag) && (!IsValidIsEditableDto2(isEditableDto, tweakTypeDto) || FormatText2(b) == null) && (isEditableDto.Type != "CUSTOM_VALUE" || !IsValidTweakTypeDto(tweakTypeDto) || b != 0 || !TryGetValue6(text2, out var _)))
						{
							text3 = $"step {num}: custom value is invalid or unsupported";
							return false;
						}
					}
					else
					{
						if (flag)
						{
							break;
						}
						if (tweakTypeDto.Values == null || b2 >= tweakTypeDto.Values.Count)
						{
							text3 = $"step {num}: value index {b2} is out of range";
							return false;
						}
						if (b != ResolveByte(tweakTypeDto.Values[b2].ValueTypes))
						{
							text3 = $"step {num}: semantic mask does not match value index {b2}";
							return false;
						}
					}
					num++;
					continue;
				}
				return true;
			}
			text3 = $"step {num}: exact value conflicts with value index {b2}";
			return false;
		}
		text3 = "profile V length does not match current tweak steps";
		return false;
	}

	internal static ValueTypesDto ResolveValueTypesDto(IsEditableDto isEditableDto, byte[] bytes, int count2)
	{
		byte b = bytes[count2 * 2 + 1];
		if (b != byte.MaxValue)
		{
			return isEditableDto.Tweaks[count2].Values[b];
		}
		return null;
	}

	internal static IReadOnlyDictionary<int, string> CreateReadOnlyDictionary(string value)
	{
		if (!TryGetValueString(value, out var map))
		{
			throw new InvalidDataException("Invalid JSON profile exact-value payload.");
		}
		return map;
	}

	internal static bool ContainsItem(IsEditableDto isEditableDto, byte[] bytes, IReadOnlyDictionary<int, string> map, int count3)
	{
		TweakTypeDto tweakTypeDto = isEditableDto.Tweaks[count3];
		if (tweakTypeDto.TweakType == "TASK")
		{
			if (!TweakCheckerService.IsValidTweakTypeDto(tweakTypeDto))
			{
				if (bytes[count3 * 2 + 1] == byte.MaxValue)
				{
					return !map.ContainsKey(count3);
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal static string FormatText(byte[] bytes, int count)
	{
		return FormatText2(bytes[count * 2]);
	}

	internal static bool IsValidByte(byte[] bytes, string text)
	{
		if (bytes != null && bytes.Length != 0 && bytes.Length % 2 == 0)
		{
			byte byteValue = ResolveByteString(text);
			if (byteValue != 0)
			{
				return Enumerable.Range(0, bytes.Length / 2).All((int value17) => (bytes[value17 * 2] & byteValue) != 0);
			}
			return false;
		}
		return false;
	}

	internal static string FormatTextByte(byte[] bytes)
	{
		if (!TryGetValueByte(bytes, out var text))
		{
			return null;
		}
		return text;
	}

	internal static byte[] ComputeHash(IsEditableDto isEditableDto)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			try
			{
				ApplyBinaryWriter(binaryWriter, isEditableDto.Type);
				binaryWriter.Write(isEditableDto.Tweaks?.Count ?? 0);
				foreach (TweakTypeDto item in isEditableDto.Tweaks ?? new List<TweakTypeDto>())
				{
					ApplyBinaryWriter(binaryWriter, item.TweakType);
					ApplyBinaryWriter(binaryWriter, item.Path);
					ApplyBinaryWriter(binaryWriter, item.Key);
					ApplyBinaryWriter(binaryWriter, item.ValueFormat);
					binaryWriter.Write(item.Values?.Count ?? 0);
					foreach (ValueTypesDto item2 in item.Values ?? new List<ValueTypesDto>())
					{
						ApplyBinaryWriter(binaryWriter, item2.Value);
						binaryWriter.Write(item2.LocValue);
						string[] array = (item2.ValueTypes ?? new List<string>()).OrderBy((string value7) => value7, StringComparer.Ordinal).ToArray();
						binaryWriter.Write(array.Length);
						string[] array2 = array;
						foreach (string text in array2)
						{
							ApplyBinaryWriter(binaryWriter, text);
						}
					}
				}
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
			using SHA256 sHA = SHA256.Create();
			return sHA.ComputeHash(memoryStream.ToArray()).Take(8).ToArray();
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	internal static bool TryGetValueTweakTypeDto(TweakTypeDto tweakTypeDto, out string text, out string text2, out string text3, out bool flag4)
	{
		text = null;
		text2 = null;
		text3 = null;
		flag4 = false;
		try
		{
			switch (tweakTypeDto.TweakType)
			{
			case "MDM":
			{
				CoreController17 coreController = WmiQueryHelper4.ReadRegistryValue(tweakTypeDto.Path, tweakTypeDto.Key);
				if (!coreController.Validate())
				{
					text3 = coreController.GetText();
					return false;
				}
				text = coreController.GetNullable().Value.ToString(CultureInfo.InvariantCulture);
				return true;
			}
			case "WABF":
			{
				if (!uint.TryParse(tweakTypeDto.Path, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
				{
					text3 = "invalid feature id '" + tweakTypeDto.Path + "'";
					return false;
				}
				bool? flag7 = WinABFeatureService.ResolveBoolean(result);
				if (!flag7.HasValue)
				{
					text3 = "Windows A/B feature state is unavailable";
					return false;
				}
				text = (flag7.Value ? "Enable" : "Disable");
				return true;
			}
			case "TASK":
			{
				if (!TaskManagerService.TryGetValue(tweakTypeDto.Path, out var flag6))
				{
					text3 = "scheduled task state could not be read";
					return false;
				}
				if (!flag6.HasValue)
				{
					text3 = "scheduled task does not exist";
					flag4 = true;
					return false;
				}
				text = (flag6.Value ? "Enable" : "Disable");
				return true;
			}
			case "DISM":
				text2 = WinFeaturesService2.FormatTextString(tweakTypeDto.Path, tweakTypeDto.CreateBoolean());
				if (text2 == null)
				{
					text3 = "DISM feature state is unavailable";
					return false;
				}
				return true;
			case "DEVICE":
			{
				DEVICE_INFO dEVICE_INFO22 = RegistryService2.GetInstance().GetDEVICE_INFO().FirstOrDefault((DEVICE_INFO dEVICE_INFO21) => string.Equals(dEVICE_INFO21.id, tweakTypeDto.Path, StringComparison.OrdinalIgnoreCase));
				if (string.IsNullOrWhiteSpace(dEVICE_INFO22.id))
				{
					text3 = "device was not found";
					return false;
				}
				text = ((dEVICE_INFO22.status == DeviceStatus.Enabled) ? "Enable" : "Disable");
				return true;
			}
			case "WEVTUTIL":
			{
				bool? flag5 = WevtutilService.LaunchProcess(tweakTypeDto.Path);
				if (!flag5.HasValue)
				{
					text3 = "event log state is unavailable";
					return false;
				}
				text = (flag5.Value ? "Enable" : "Disable");
				return true;
			}
			case "REG":
			case "REG_SZ":
			case "REG_BINARY":
			case "REG_MULTI_SZ":
			case "REG_EXPAND_SZ":
				if (!RegistryService3.ReadRegistryValue(tweakTypeDto.Path, tweakTypeDto.Key, out text))
				{
					text3 = "registry value could not be read";
					return false;
				}
				if (IsValidTweakTypeDto(tweakTypeDto) && !string.Equals(text, "Null", StringComparison.Ordinal) && !TryGetValue5(text, out text))
				{
					text3 = "registry DWORD '" + text + "' is invalid";
					return false;
				}
				return true;
			default:
				text3 = "reader for " + tweakTypeDto.TweakType + " is not reversible";
				return false;
			}
		}
		catch (Exception ex)
		{
			text3 = ex.Message;
			return false;
		}
	}

	private static bool TryGetValue3(TweakTypeDto tweakTypeDto, string text, out byte byteValue2, out byte byteValue3)
	{
		byteValue2 = 0;
		byteValue3 = 0;
		if (tweakTypeDto.Values != null && tweakTypeDto.Values.Count <= 255)
		{
			int num = 0;
			ValueTypesDto valueTypesDto;
			while (true)
			{
				if (num < tweakTypeDto.Values.Count)
				{
					valueTypesDto = tweakTypeDto.Values[num];
					string text2 = (valueTypesDto.LocValue ? LocalizationService.GetString(valueTypesDto.Value) : valueTypesDto.Value);
					if (IsValidTweakTypeDto(tweakTypeDto) && !string.Equals(text2, "Null", StringComparison.Ordinal) && TryGetValue6(text2, out var text3))
					{
						text2 = text3;
					}
					if (Matches(tweakTypeDto, text2, text))
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			byteValue2 = (byte)num;
			byteValue3 = ResolveByte(valueTypesDto.ValueTypes);
			return true;
		}
		return false;
	}

	internal static bool Matches(TweakTypeDto tweakTypeDto, string text, string text2)
	{
		if (string.Equals(text, text2, StringComparison.Ordinal))
		{
			return true;
		}
		string tweakType = tweakTypeDto.TweakType;
		bool flag = ((tweakType == "REG_SZ" || tweakType == "REG_EXPAND_SZ") ? true : false);
		if (flag && !string.Equals(text, "Null", StringComparison.Ordinal))
		{
			string a = Environment.ExpandEnvironmentVariables(text);
			if (!string.Equals(a, text, StringComparison.Ordinal))
			{
				return string.Equals(a, text2, StringComparison.OrdinalIgnoreCase);
			}
			return false;
		}
		return false;
	}

	internal static string FormatTextReadOnlyDictionary(IReadOnlyDictionary<int, string> map)
	{
		if (map != null && map.Count != 0)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
				try
				{
					binaryWriter.Write(map.Count);
					foreach (KeyValuePair<int, string> item in map.OrderBy((KeyValuePair<int, string> keyValuePair8) => keyValuePair8.Key))
					{
						binaryWriter.Write(item.Key);
						binaryWriter.Write(item.Value ?? string.Empty);
					}
				}
				finally
				{
					((IDisposable)binaryWriter).Dispose();
				}
				return "BXJV2:" + Convert.ToBase64String(memoryStream.ToArray());
			}
		}
		return null;
	}

	private static bool TryGetValueString(string value, out Dictionary<int, string> map)
	{
		map = new Dictionary<int, string>();
		if (!string.IsNullOrEmpty(value) && value.StartsWith("BXJV2:", StringComparison.Ordinal))
		{
			if (value.Length > 1048576)
			{
				return false;
			}
			try
			{
				MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(value.Substring(6)), writable: false);
				try
				{
					BinaryReader binaryReader = new BinaryReader(memoryStream);
					try
					{
						int num = binaryReader.ReadInt32();
						if (num >= 0 && num <= 4096)
						{
							int num2 = 0;
							while (true)
							{
								if (num2 < num)
								{
									int num3 = binaryReader.ReadInt32();
									if (num3 < 0 || map.ContainsKey(num3))
									{
										break;
									}
									map.Add(num3, binaryReader.ReadString());
									num2++;
									continue;
								}
								return memoryStream.Position == memoryStream.Length;
							}
							return false;
						}
						return false;
					}
					finally
					{
						((IDisposable)binaryReader).Dispose();
					}
				}
				finally
				{
					((IDisposable)memoryStream).Dispose();
				}
			}
			catch (Exception)
			{
				map.Clear();
				return false;
			}
		}
		return true;
	}

	private static bool IsValidIsEditableDto2(IsEditableDto isEditableDto, TweakTypeDto tweakTypeDto)
	{
		if (tweakTypeDto.TweakType == "EMBEDDEDTWEAK")
		{
			return isEditableDto.Tweaks.Any((TweakTypeDto tweakTypeDto9) => tweakTypeDto9.TweakType == "CHECK");
		}
		return false;
	}

	private static bool TryGetValue4(TweakTypeDto tweakTypeDto, string text, out byte byteValue2, out byte byteValue3)
	{
		byteValue2 = 0;
		byteValue3 = 0;
		if (tweakTypeDto.Values != null && tweakTypeDto.Values.Count <= 255)
		{
			int num = 0;
			ValueTypesDto valueTypesDto;
			while (true)
			{
				if (num < tweakTypeDto.Values.Count)
				{
					valueTypesDto = tweakTypeDto.Values[num];
					List<string> valueTypes = valueTypesDto.ValueTypes;
					if (valueTypes != null && valueTypes.Any((string value13) => string.Equals(value13, text, StringComparison.OrdinalIgnoreCase)))
					{
						break;
					}
					num++;
					continue;
				}
				return false;
			}
			byteValue2 = (byte)num;
			byteValue3 = ResolveByte(valueTypesDto.ValueTypes);
			return true;
		}
		return false;
	}

	private static bool TryGetValueByte(byte[] bytes, out string text)
	{
		text = _entries.FirstOrDefault((string value19) => IsValidByte(bytes, value19));
		return text != null;
	}

	private static string FormatText2(byte data)
	{
		return _entries.FirstOrDefault((string value15) => (data & ResolveByteString(value15)) != 0);
	}

	private static byte ResolveByte(IEnumerable<string> items)
	{
		byte b = 0;
		foreach (string item in items ?? Array.Empty<string>())
		{
			b |= ResolveByteString(item);
		}
		return b;
	}

	private static byte ResolveByteString(string value)
	{
		return value?.ToUpperInvariant() switch
		{
			"OFF" => 16, 
			"ON" => 8, 
			"BEST" => 4, 
			"OPTIMAL" => 2, 
			"DEFAULT" => 1, 
			_ => 0, 
		};
	}

	private static bool Validate(string value)
	{
		switch (value)
		{
		default:
			return false;
		case "EMBEDDEDTWEAK":
		case "BAT":
		case "EMBEDDED_FILE":
		case "BCDEDIT":
		case "POWER":
			return true;
		}
	}

	private static bool IsValidTweakTypeDto(TweakTypeDto tweakTypeDto)
	{
		if (tweakTypeDto.TweakType == "REG")
		{
			return tweakTypeDto.Validate();
		}
		return false;
	}

	private static bool IsValidTweakTypeDto2(TweakTypeDto tweakTypeDto)
	{
		switch (tweakTypeDto.TweakType)
		{
		default:
			return false;
		case "REG":
		case "REG_SZ":
		case "REG_BINARY":
		case "REG_EXPAND_SZ":
		case "REG_MULTI_SZ":
			return true;
		}
	}

	private static bool TryGetValue5(string value, out string text)
	{
		text = null;
		if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			uint num = (uint)result;
			text = num.ToString("x", CultureInfo.InvariantCulture);
			return true;
		}
		if (uint.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result2))
		{
			text = result2.ToString("x", CultureInfo.InvariantCulture);
			return true;
		}
		return TryGetValue6(value, out text);
	}

	internal static bool TryGetValue6(string value, out string text)
	{
		text = null;
		string text2 = value?.Trim();
		if (text2 != null && text2.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text2 = text2.Substring(2);
		}
		if (!string.IsNullOrWhiteSpace(text2) && text2.Length <= 8 && uint.TryParse(text2, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var result))
		{
			text = result.ToString("x", CultureInfo.InvariantCulture);
			return true;
		}
		return false;
	}

	private static BoosterXOptionKind14Manager CreateBoosterXOptionKind14Manager(string value)
	{
		BoosterXOptionKind14Manager boosterXOptionKind14Manager = new BoosterXOptionKind14Manager();
		boosterXOptionKind14Manager.SetBoosterXOptionKind14((BoosterXOptionKind14)2);
		boosterXOptionKind14Manager.SetText2(value);
		return boosterXOptionKind14Manager;
	}

	private static void ApplyBinaryWriter(BinaryWriter binaryWriter, string text)
	{
		binaryWriter.Write(text ?? string.Empty);
	}
}
