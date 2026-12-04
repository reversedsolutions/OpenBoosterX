using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BoosterX.Domain.Tweaks;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class BackupService
{
	public static byte[] ResolveByte(DateTimeManager3 dateTimeManager3)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			try
			{
				binaryWriter.Write(dateTimeManager3.Timestamp.CalculateValue());
				List<(ushort, TypeDto2)> list = new List<(ushort, TypeDto2)>();
				int num = 0;
				foreach (TypeDto2 item in dateTimeManager3.Items)
				{
					if (item == null || item.State == null || item.Name == null)
					{
						continue;
					}
					binaryWriter.Write(item.State);
					binaryWriter.Write(item.Name);
					binaryWriter.Write((byte)item.Type);
					if (item.Type == AutorunsMode.Json)
					{
						byte[] @byte = item.Byte;
						if (@byte != null && @byte.Length == 8)
						{
							byte[] byte2 = item.Byte2;
							if (byte2 != null)
							{
								int num2 = byte2.Length;
								if (num2 > 0 && num2 <= 65535 && num <= 65535)
								{
									list.Add(((ushort)num, item));
								}
							}
						}
					}
					num++;
				}
				if (list.Count > 0)
				{
					binaryWriter.Write(FormatText(list));
					binaryWriter.Write("__JsonStateV2");
					binaryWriter.Write(byte.MaxValue);
				}
				if (!string.IsNullOrWhiteSpace(dateTimeManager3.Name))
				{
					binaryWriter.Write(dateTimeManager3.Name);
					binaryWriter.Write("__BoosterXVersion");
					binaryWriter.Write(byte.MaxValue);
				}
				if (dateTimeManager3.IsEnabled)
				{
					binaryWriter.Write(dateTimeManager3.TweakingMode.Value.ToString());
					binaryWriter.Write("__TweakingMode");
					binaryWriter.Write(byte.MaxValue);
				}
				return ByteHelper3.ResolveByte(memoryStream.ToArray()).ResolveByte(2);
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	public static DateTimeManager3 ResolveDateTimeManager3(byte[] bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		if (bytes.Length > 1048576)
		{
			throw new InvalidDataException($"Backup payload exceeds {1048576} bytes.");
		}
		MemoryStream memoryStream = new MemoryStream(ByteHelper3.ResolveByte3(bytes.ResolveByte(2), 1048576), writable: false);
		try
		{
			BinaryReader binaryReader = new BinaryReader(memoryStream);
			try
			{
				DateTimeManager3 dateTimeManager = new DateTimeManager3
				{
					Timestamp = binaryReader.ReadInt64().ResolveDateTime()
				};
				string text = null;
				while (memoryStream.Position < memoryStream.Length)
				{
					string text2 = binaryReader.ReadString();
					string text3 = binaryReader.ReadString();
					byte b = binaryReader.ReadByte();
					if (b == byte.MaxValue)
					{
						TweakingMode result;
						if (string.Equals(text3, "__BoosterXVersion", StringComparison.Ordinal))
						{
							dateTimeManager.Name = text2;
						}
						else if (string.Equals(text3, "__TweakingMode", StringComparison.Ordinal) && Enum.TryParse<TweakingMode>(text2, out result) && Enum.IsDefined(typeof(TweakingMode), result))
						{
							dateTimeManager.TweakingMode = result;
						}
						else if (string.Equals(text3, "__JsonStateV2", StringComparison.Ordinal))
						{
							text = text2;
						}
					}
					else
					{
						dateTimeManager.Items.Add(new TypeDto2
						{
							State = text2,
							Name = text3,
							Type = (AutorunsMode)b
						});
					}
				}
				AddEntry(dateTimeManager, text);
				return dateTimeManager;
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

	private static string FormatText(IReadOnlyCollection<(ushort, TypeDto2)> items)
	{
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			try
			{
				binaryWriter.Write((byte)1);
				binaryWriter.Write((ushort)items.Count);
				foreach (var (value, typeDto) in items)
				{
					binaryWriter.Write(value);
					binaryWriter.Write(typeDto.Byte);
					binaryWriter.Write((ushort)typeDto.Byte2.Length);
					binaryWriter.Write(typeDto.Byte2);
					binaryWriter.Write(typeDto.Name2 != null);
					if (typeDto.Name2 != null)
					{
						binaryWriter.Write(typeDto.Name2);
					}
				}
				return Convert.ToBase64String(memoryStream.ToArray());
			}
			finally
			{
				((IDisposable)binaryWriter).Dispose();
			}
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private static void AddEntry(DateTimeManager3 dateTimeManager3, string text)
	{
		if (string.IsNullOrWhiteSpace(text))
		{
			return;
		}
		try
		{
			MemoryStream memoryStream = new MemoryStream(Convert.FromBase64String(text), writable: false);
			try
			{
				BinaryReader binaryReader = new BinaryReader(memoryStream);
				try
				{
					if (binaryReader.ReadByte() != 1)
					{
						throw new InvalidDataException("Unsupported JSON state metadata version.");
					}
					int num = binaryReader.ReadUInt16();
					HashSet<int> hashSet = new HashSet<int>();
					int num2 = 0;
					while (true)
					{
						if (num2 < num)
						{
							int num3 = binaryReader.ReadUInt16();
							byte[] array = binaryReader.ReadBytes(8);
							int num4 = binaryReader.ReadUInt16();
							byte[] array2 = binaryReader.ReadBytes(num4);
							string name = (binaryReader.ReadBoolean() ? binaryReader.ReadString() : null);
							if (array.Length == 8 && array2.Length == num4 && num4 != 0 && num4 % 2 == 0 && num3 < dateTimeManager3.Items.Count && hashSet.Add(num3))
							{
								TypeDto2 typeDto24 = dateTimeManager3.Items[num3];
								if (typeDto24.Type == AutorunsMode.Json)
								{
									typeDto24.Byte = array;
									typeDto24.Byte2 = array2;
									typeDto24.Name2 = name;
									num2++;
									continue;
								}
								throw new InvalidDataException("JSON state metadata points to another profile type.");
							}
							throw new InvalidDataException("Invalid JSON state metadata.");
						}
						if (memoryStream.Position != memoryStream.Length)
						{
							throw new InvalidDataException("Unexpected trailing JSON state metadata.");
						}
						break;
					}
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
		catch (Exception exception)
		{
			foreach (TypeDto2 item in dateTimeManager3.Items.Where((TypeDto2 typeDto23) => typeDto23.Type == AutorunsMode.Json))
			{
				item.Byte = null;
				item.Byte2 = null;
				item.Name2 = null;
			}
			AppLogger.WarnString("[BackUp] Invalid JSON state metadata was ignored; legacy State will be used", exception);
		}
	}
}
