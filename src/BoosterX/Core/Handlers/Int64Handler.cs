using System.Diagnostics;

namespace BoosterX.Core;

internal sealed class Int64Handler
{
	internal sealed class SubEntry
	{
		private long _number;

		private long _number2;

		private long _number3;

		private double _amount;

		private double _amount2;

		private double _amount3;

		internal long GetNumber()
		{
			return _number;
		}

		internal void SetNumber(long value)
		{
			_number = value;
		}

		internal long GetNumber2()
		{
			return _number2;
		}

		internal void SetNumberInt64(long value)
		{
			_number2 = value;
		}

		internal long GetNumber3()
		{
			return _number3;
		}

		internal void SetNumber2(long value)
		{
			_number3 = value;
		}

		internal double GetAmount()
		{
			return _amount;
		}

		internal void SetAmount(double value)
		{
			_amount = value;
		}

		internal double GetAmount2()
		{
			return _amount2;
		}

		internal void SetAmountDouble(double value)
		{
			_amount2 = value;
		}

		internal double GetAmount3()
		{
			return _amount3;
		}

		internal void SetAmount2(double value)
		{
			_amount3 = value;
		}
	}

	private readonly object _syncRoot = new object();

	private SubEntry _subEntry = new SubEntry();

	internal SubEntry GetSubEntry()
	{
		lock (_syncRoot)
		{
			return _subEntry;
		}
	}

	internal void ApplyInt64(long value, long count, long count2, bool flag3, bool flag4)
	{
		lock (_syncRoot)
		{
			SubEntry subEntry = new SubEntry();
			subEntry.SetNumber(_subEntry.GetNumber() + 1L);
			subEntry.SetNumberInt64(_subEntry.GetNumber2() + (flag3 ? 1 : 0));
			subEntry.SetNumber2(_subEntry.GetNumber3() + (flag4 ? 1 : 0));
			subEntry.SetAmount(_subEntry.GetAmount() + (double)value * 1000.0 / (double)Stopwatch.Frequency);
			subEntry.SetAmountDouble(_subEntry.GetAmount2() + (double)count * 1000.0 / (double)Stopwatch.Frequency);
			subEntry.SetAmount2(_subEntry.GetAmount3() + (double)count2 * 1000.0 / (double)Stopwatch.Frequency);
			_subEntry = subEntry;
		}
	}
}
