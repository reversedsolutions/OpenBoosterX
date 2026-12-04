using System;
using BoosterX.UI;

namespace BoosterX.Core;

internal sealed class StatusModel
{
	private SuccessMode _successMode;

	private Exception _exception;

	private uint _uInt32;

	private ulong _uInt64;

	private ulong? _nullable;

	private Exception _exception2;

	private Exception _exception3;

	public NotFirstControlledRefreshMode Status { get; set; }

	public bool Validate()
	{
		return Status == NotFirstControlledRefreshMode.RetryAttempted;
	}

	public SuccessMode GetSuccessMode()
	{
		return _successMode;
	}

	public void SetSuccessMode(SuccessMode successMode)
	{
		_successMode = successMode;
	}

	public Exception GetException()
	{
		return _exception;
	}

	public void SetException(Exception exception)
	{
		_exception = exception;
	}

	public uint GetUInt32()
	{
		return _uInt32;
	}

	public void SetNumber(uint value)
	{
		_uInt32 = value;
	}

	public ulong GetUInt64()
	{
		return _uInt64;
	}

	public void SetNumberUInt64(ulong value)
	{
		_uInt64 = value;
	}

	public ulong? GetNullable()
	{
		return _nullable;
	}

	public void SetUInt64(ulong? value)
	{
		_nullable = value;
	}

	public Exception GetException2()
	{
		return _exception2;
	}

	public void SetException2(Exception exception)
	{
		_exception2 = exception;
	}

	public Exception GetException3()
	{
		return _exception3;
	}

	public void SetException3(Exception exception)
	{
		_exception3 = exception;
	}
}
