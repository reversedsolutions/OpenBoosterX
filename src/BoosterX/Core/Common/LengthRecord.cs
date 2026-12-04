using System;
using System.IO;
using System.Text;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

public struct LengthRecord : IEquatable<LengthRecord>
{
	public static readonly int Count = 16384;

	private HandshakeMode _handshakeMode;

	private byte[] __byte;

	public uint Length => (uint)GetByte().Length;

	public string Message
	{
		get
		{
			return GetText();
		}
		set
		{
			RunAction(value);
		}
	}

	public LengthRecord(HandshakeMode handshakeMode, object target)
	{
		SetHandshakeMode(handshakeMode);
		SetByte(null);
		RunAction2(target);
	}

	public readonly HandshakeMode GetHandshakeMode()
	{
		return _handshakeMode;
	}

	public void SetHandshakeMode(HandshakeMode handshakeMode)
	{
		_handshakeMode = handshakeMode;
	}

	public readonly byte[] GetByte()
	{
		return __byte;
	}

	public void SetByte(byte[] bytes)
	{
		__byte = bytes;
	}

	public Encoding GetEncoding()
	{
		return Encoding.UTF8;
	}

	private void RunAction(string value)
	{
		SetByte(GetEncoding().GetBytes(value));
	}

	private string GetText()
	{
		return GetEncoding().GetString(GetByte());
	}

	public void RunAction2(object value)
	{
		string value2 = JsonConvert.SerializeObject2(value);
		RunAction(value2);
	}

	public void ApplyHandshakeMode(HandshakeMode handshakeMode, object target)
	{
		SetHandshakeMode(handshakeMode);
		RunAction2(target);
	}

	public T Compute<T>()
	{
		return JsonConvert.DeserializeObject<T>(GetText());
	}

	public bool IsValidStream(Stream stream)
	{
		if (!TryGetValue(stream, out var count))
		{
			return false;
		}
		if (!TryGetValue(stream, out var count2))
		{
			return false;
		}
		uint num = count2;
		MemoryStream memoryStream = new MemoryStream();
		try
		{
			uint num2 = (uint)CalculateValue(2048, count2);
			byte[] array = new byte[num2];
			int count3;
			while ((count3 = stream.Read(array, 0, CalculateValue(array.Length, num))) > 0)
			{
				num -= num2;
				memoryStream.Write(array, 0, count3);
			}
			byte[] array2 = memoryStream.ToArray();
			if (array2.LongLength != count2)
			{
				return false;
			}
			SetHandshakeMode((HandshakeMode)count);
			SetByte(array2);
			return true;
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	private int CalculateValue(int value, uint count)
	{
		if (count >= value)
		{
			return value;
		}
		return (int)count;
	}

	private bool TryGetValue(Stream stream, out uint count)
	{
		byte[] array = new byte[4];
		if (stream.Read(array, 0, array.Length) != 4)
		{
			count = 0u;
			return false;
		}
		count = BitConverter.ToUInt32(array, 0);
		return true;
	}

	public void ApplyStream(Stream stream)
	{
		byte[] bytes = BitConverter.GetBytes((uint)GetHandshakeMode());
		byte[] bytes2 = BitConverter.GetBytes(Length);
		byte[] array = new byte[bytes.Length + bytes2.Length + GetByte().Length];
		bytes.CopyTo(array, 0);
		bytes2.CopyTo(array, bytes.Length);
		GetByte().CopyTo(array, bytes.Length + bytes2.Length);
		stream.Write(array, 0, array.Length);
	}

	public bool Equals(LengthRecord lengthRecord)
	{
		if (GetHandshakeMode() == lengthRecord.GetHandshakeMode() && Length == lengthRecord.Length)
		{
			return GetByte() == lengthRecord.GetByte();
		}
		return false;
	}

	bool IEquatable<LengthRecord>.Equals(LengthRecord lengthRecord)
	{

		return this.Equals(lengthRecord);
	}
}
