using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;

namespace BoosterX.Core;

internal sealed class CharManager
{
	private readonly char[] _chars = new char[76];

	private readonly TextWriter _writer;

	private byte[] _buffer;

	private int _count;

	public CharManager(TextWriter writer)
	{
		ValidationUtils.ArgumentNotNull(writer, "writer");
		_writer = writer;
	}

	private void ApplyByte(byte[] bytes, int count, int count2)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		if (count < 0)
		{
			throw new ArgumentOutOfRangeException("count");
		}
		if (count2 < 0)
		{
			throw new ArgumentOutOfRangeException("count2");
		}
		if (count2 > bytes.Length - count)
		{
			throw new ArgumentOutOfRangeException("count2");
		}
	}

	public void ApplyByte2(byte[] bytes, int count, int count2)
	{
		ApplyByte(bytes, count, count2);
		if (_count > 0)
		{
			if (IsValidByte(bytes, count, ref count2))
			{
				return;
			}
			int count3 = Convert.ToBase64CharArray(_buffer, 0, 3, _chars, 0);
			ApplyChar(_chars, 0, count3);
		}
		ApplyByte3(bytes, count, ref count2);
		int num = count + count2;
		int num2 = 57;
		while (count < num)
		{
			if (count + num2 > num)
			{
				num2 = num - count;
			}
			int count4 = Convert.ToBase64CharArray(bytes, count, num2, _chars, 0);
			ApplyChar(_chars, 0, count4);
			count += num2;
		}
	}

	private void ApplyByte3(byte[] bytes, int count, ref int count2)
	{
		int num = count2 % 3;
		if (num > 0)
		{
			count2 -= num;
			if (_buffer == null)
			{
				_buffer = new byte[3];
			}
			for (int i = 0; i < num; i++)
			{
				_buffer[i] = bytes[count + count2 + i];
			}
		}
		_count = num;
	}

	private bool IsValidByte(byte[] bytes, int count, ref int count2)
	{
		int count3 = _count;
		while (count3 < 3 && count2 > 0)
		{
			_buffer[count3++] = bytes[count++];
			count2--;
		}
		if (count2 == 0 && count3 < 3)
		{
			_count = count3;
			return true;
		}
		return false;
	}

	public void RunAction()
	{
		if (_count > 0)
		{
			int count = Convert.ToBase64CharArray(_buffer, 0, _count, _chars, 0);
			ApplyChar(_chars, 0, count);
			_count = 0;
		}
	}

	private void ApplyChar(char[] chars, int count, int count2)
	{
		_writer.Write(chars, count, count2);
	}

	public async Task ApplyByteAsync(byte[] bytes, int count, int count2, CancellationToken cancellationToken)
	{
		ApplyByte(bytes, count, count2);
		if (_count > 0)
		{
			if (IsValidByte(bytes, count, ref count2))
			{
				return;
			}
			int count3 = Convert.ToBase64CharArray(_buffer, 0, 3, _chars, 0);
			await ApplyCharAsync(_chars, 0, count3, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		}
		ApplyByte3(bytes, count, ref count2);
		int num = count + count2;
		int num2 = 57;
		while (count < num)
		{
			if (count + num2 > num)
			{
				num2 = num - count;
			}
			int count4 = Convert.ToBase64CharArray(bytes, count, num2, _chars, 0);
			await ApplyCharAsync(_chars, 0, count4, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			count += num2;
		}
	}

	private Task ApplyCharAsync(char[] chars, int count, int count2, CancellationToken cancellationToken)
	{
		return _writer.ApplyTextWriterAsync2(chars, count, count2, cancellationToken);
	}

	public Task ApplyCancellationTokenAsync(CancellationToken cancellationToken)
	{
		if (cancellationToken.IsCancellationRequested)
		{
			return cancellationToken.ApplyCancellationTokenAsyncCancellationToken();
		}
		if (_count > 0)
		{
			int count = Convert.ToBase64CharArray(_buffer, 0, _count, _chars, 0);
			_count = 0;
			return ApplyCharAsync(_chars, 0, count, cancellationToken);
		}
		return BooleanExtensions._task;
	}
}
