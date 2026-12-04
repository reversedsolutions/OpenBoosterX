using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using LibreHardwareMonitor.Hardware;
using LibreHardwareMonitor.PawnIo;

namespace BoosterX.Modules.Common.Utils.Hardware;

internal sealed class LibreHardwareService
{
	public sealed class SubEntry : IVisitor
	{
		private readonly PrimaryMode _primaryMode;

		internal SubEntry(bool enabled)
			: this(enabled ? PrimaryMode.All : PrimaryMode.Primary)
		{
		}

		internal SubEntry(PrimaryMode primaryMode)
		{
			_primaryMode = primaryMode;
		}

		public void VisitComputer(IComputer computer)
		{
			computer.Traverse(this);
		}

		void IVisitor.VisitComputer(IComputer computer)
		{

			this.VisitComputer(computer);
		}

		public void VisitHardware(IHardware hardware)
		{
			if (IsValidHardwareType(hardware.HardwareType, _primaryMode))
			{
				hardware.Update();
				IHardware[] subHardware = hardware.SubHardware;
				for (int i = 0; i < subHardware.Length; i++)
				{
					subHardware[i].Accept(this);
				}
			}
		}

		void IVisitor.VisitHardware(IHardware hardware)
		{

			this.VisitHardware(hardware);
		}

		public void VisitSensor(ISensor sensor)
		{
		}

		void IVisitor.VisitSensor(ISensor sensor)
		{

			this.VisitSensor(sensor);
		}

		public void VisitParameter(IParameter parameter)
		{
		}

		void IVisitor.VisitParameter(IParameter parameter)
		{

			this.VisitParameter(parameter);
		}
	}

	private sealed class SubEntry2
	{
		private readonly float? _nullable;

		private readonly float? _nullable2;

		private readonly float? _nullable3;

		private readonly float? _nullable4;

		private readonly IReadOnlyList<NameModel8> _readOnlyList;

		internal SubEntry2(float? value, float? amount, float? amount2, float? amount3, IReadOnlyList<NameModel8> items)
		{
			_nullable = value;
			_nullable2 = amount;
			_nullable3 = amount2;
			_nullable4 = amount3;
			_readOnlyList = items;
		}

		internal float? GetNullable()
		{
			return _nullable;
		}

		internal float? GetNullable2()
		{
			return _nullable2;
		}

		internal float? GetNullable3()
		{
			return _nullable3;
		}

		internal float? GetNullable4()
		{
			return _nullable4;
		}

		internal IReadOnlyList<NameModel8> GetReadOnlyList()
		{
			return _readOnlyList;
		}
	}

	public delegate void EventCallback();

	private sealed class SubEntry3
	{
		private readonly string _text;

		private readonly string _text2;

		internal SubEntry3(string value, string text)
		{
			_text = value;
			_text2 = text;
		}

		internal string GetText()
		{
			return _text;
		}

		internal string GetText2()
		{
			return _text2;
		}
	}

	private static EventCallback _eventCallback;

	public static bool IsEnabled;

	private static readonly object _syncRoot;

	private static readonly Dictionary<string, SubEntry3> _cache;

	private static readonly Dictionary<string, SubEntry2> _cache2;

	private static readonly SubEntry3 _subEntry3;

	private static readonly SubEntry2 _subEntry2;

	private static CancellationTokenSource _cts;

	private static Task _task;

	private static bool _isEnabled;

	private static bool _isEnabled2;

	private static int _count;

	private static int _count2;

	private static SensorTypeManager[] _sensorTypeManagerArray;

	private static readonly Int64Handler4 _int64Handler4;

	private static long _length;

	private static Int64Handler _int64Handler;

	public static bool IsEnabled2;

	private static bool _isEnabled3;

	private static Computer _computer;

	private static bool _isEnabled4;

	private static object _state;

	static LibreHardwareService()
	{
		IsEnabled = false;
		_syncRoot = new object();
		_cache = new Dictionary<string, SubEntry3>();
		_cache2 = new Dictionary<string, SubEntry2>();
		_subEntry3 = new SubEntry3(string.Empty, string.Empty);
		_subEntry2 = new SubEntry2(null, null, null, null, Array.Empty<NameModel8>());
		_count = 1000;
		_sensorTypeManagerArray = Array.Empty<SensorTypeManager>();
		_int64Handler4 = new Int64Handler4();
		IsEnabled2 = false;
		_computer = new Computer
		{
			IsCpuEnabled = true,
			IsGpuEnabled = true
		};
		_isEnabled4 = false;
		_state = new object();
		PawnIo.DiagnosticLogger = delegate(string value6)
		{
			AppLogger.Debug("[PawnIO] " + value6);
		};
	}

	public static void Subscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Combine(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	public static void Unsubscribe(EventCallback eventCallback)
	{
		EventCallback eventCallback2 = _eventCallback;
		EventCallback eventCallback3;
		do
		{
			eventCallback3 = eventCallback2;
			EventCallback value = (EventCallback)Delegate.Remove(eventCallback3, eventCallback);
			eventCallback2 = Interlocked.CompareExchange(ref _eventCallback, value, eventCallback3);
		}
		while ((object)eventCallback2 != eventCallback3);
	}

	internal static Int64Handler GetInt64Handler()
	{
		return Volatile.Read(ref _int64Handler);
	}

	internal static void ApplyInt64Handler(Int64Handler int64Handler)
	{
		Volatile.Write(ref _int64Handler, int64Handler);
	}

	public static bool GetBoolean()
	{
		return _isEnabled3;
	}

	private static void SetBoolean(bool enabled)
	{
		_isEnabled3 = enabled;
	}

	internal static bool Validate()
	{
		return IsValidCancellationTokenSource(Volatile.Read(ref _cts));
	}

	internal static bool IsValidCancellationTokenSource(CancellationTokenSource cancellationTokenSource)
	{
		if (cancellationTokenSource != null)
		{
			return !cancellationTokenSource.IsCancellationRequested;
		}
		return false;
	}

	internal static int CalculateValue()
	{
		return Volatile.Read(ref _count);
	}

	internal static PrimaryMode GetPrimaryMode()
	{
		return (PrimaryMode)Volatile.Read(ref _count2);
	}

	internal static bool Validate2()
	{
		return GetPrimaryMode() == PrimaryMode.All;
	}

	public static float GetSingle()
	{
		return GetDateTimeManager4().GetNullable2().GetValueOrDefault();
	}

	public static float GetSingle2()
	{
		return GetDateTimeManager4().GetNullable3().GetValueOrDefault();
	}

	public static float GetSingle3()
	{
		return GetDateTimeManager4().GetNullable4().GetValueOrDefault();
	}

	public static float GetSingle4()
	{
		return GetDateTimeManager4().GetNullable5().GetValueOrDefault();
	}

	public static float GetSingle5()
	{
		return GetDateTimeManager4().GetNullable6().GetValueOrDefault();
	}

	public static float GetSingle6()
	{
		return GetDateTimeManager4().GetNullable7().GetValueOrDefault();
	}

	public static float GetSingle7()
	{
		return GetDateTimeManager4().GetNullable8().GetValueOrDefault();
	}

	public static float GetSingle8()
	{
		return GetDateTimeManager4().GetNullable9().GetValueOrDefault();
	}

	public static void Open()
	{
		lock (_state)
		{
			AppLogger.Debug($"[LibreHardware] Open requested; already_open={_isEnabled4}.");
			if (!_isEnabled4)
			{
				long num = _int64Handler4.CalculateValue(DateTime.UtcNow);
				Volatile.Write(ref _length, num);
				AppLogger.Debug($"[LibreHardware][Telemetry] session={num}; sequence={_int64Handler4.GetDateTimeManager4().GetNumber2()}; " + "refresh_result=Initializing.");
				try
				{
					_computer.Open();
					_computer.Accept(new SubEntry(GetPrimaryMode()));
					_isEnabled4 = true;
					IsEnabled2 = false;
					SetBoolean(Validate3());
					AppLogger.Debug($"[LibreHardware] Open completed; pawnio_open={GetBoolean()}.");
					return;
				}
				catch (Exception ex)
				{
					IsEnabled2 = true;
					SetBoolean(enabled: false);
					_int64Handler4.IsValidInt64(num, ex.GetType().Name, DateTime.UtcNow);
					AppLogger.WarnString("[LibreHardware] Open failed", ex);
					return;
				}
			}
			IsEnabled2 = false;
			SetBoolean(Validate3());
			AppLogger.Debug($"[LibreHardware] Existing computer reused; pawnio_open={GetBoolean()}.");
		}
	}

	private static bool Validate3()
	{
		return PawnIo.IsOpen;
	}

	public static void Close()
	{
		lock (_state)
		{
			try
			{
				AppLogger.Debug($"[LibreHardware] Close requested; was_open={_isEnabled4}; pawnio_open={GetBoolean()}.");
				_isEnabled4 = false;
				SetBoolean(enabled: false);
				Volatile.Write(ref _sensorTypeManagerArray, Array.Empty<SensorTypeManager>());
				long num = _int64Handler4.CalculateValueDateTime(DateTime.UtcNow);
				Volatile.Write(ref _length, num);
				_computer.Close();
				AppLogger.Debug($"[LibreHardware][Telemetry] session={num}; refresh_result=Closed.");
				AppLogger.Debug("[LibreHardware] Close completed.");
			}
			catch (Exception exception)
			{
				AppLogger.WarnString("[LibreHardware] Close failed", exception);
			}
		}
	}

	public static void RunAction()
	{
		RunAction2(1000, flag: false);
	}

	public static void RunActionInt32(int value)
	{
		RunAction2(value, flag: false);
	}

	public static void RunAction2(int value, bool flag)
	{
		RunAction4(value, flag ? PrimaryMode.All : PrimaryMode.Primary);
	}

	internal static void RunAction3(int value)
	{
		RunAction4(value, PrimaryMode.CpuOnly);
	}

	internal static void RunAction4(int value, PrimaryMode primaryMode)
	{
		if ((uint)primaryMode > 2u)
		{
			throw new ArgumentOutOfRangeException("scope");
		}
		if (primaryMode == PrimaryMode.All)
		{
			RunAction6();
		}
		lock (_syncRoot)
		{
			if (_isEnabled2 || (primaryMode == PrimaryMode.CpuOnly && (IsValidCancellationTokenSource(_cts) || _isEnabled) && GetPrimaryMode() != PrimaryMode.CpuOnly))
			{
				return;
			}
			Interlocked.Exchange(ref _count, Math.Max(100, Math.Min(10000, value)));
			Volatile.Write(ref _count2, (int)primaryMode);
			if (_cts != null)
			{
				if (_cts.IsCancellationRequested)
				{
					_isEnabled = true;
				}
				return;
			}
			_cts = new CancellationTokenSource();
			CancellationToken cancellationToken = _cts.Token;
			_task = Task.Run(() => CleanupResourcesAsync(cancellationToken));
		}
	}

	public static void CancelOperation()
	{
		CancellationTokenSource cts;
		lock (_syncRoot)
		{
			_isEnabled = false;
			cts = _cts;
		}
		cts?.Cancel();
	}

	internal static void CancelOperation2()
	{
		lock (_syncRoot)
		{
			if (GetPrimaryMode() == PrimaryMode.CpuOnly)
			{
				_isEnabled = false;
				_cts?.Cancel();
			}
		}
	}

	internal static bool CancelOperationTimeSpan(TimeSpan timeout)
	{
		CancellationTokenSource cts;
		Task task;
		lock (_syncRoot)
		{
			_isEnabled2 = true;
			_isEnabled = false;
			cts = _cts;
			task = _task;
		}
		cts?.Cancel();
		if (task == null)
		{
			return true;
		}
		try
		{
			return task.Wait(timeout);
		}
		catch (AggregateException ex) when (ex.InnerExceptions.All((Exception exception7) => exception7 is OperationCanceledException))
		{
			return true;
		}
		catch (AggregateException exception8)
		{
			AppLogger.WarnString("[LibreHardware] Monitoring task failed while stopping", exception8);
			return false;
		}
	}

	public static void RunAction5()
	{
		RunAction();
	}

	internal static IReadOnlyList<SensorTypeManager> GetSensorTypeManager()
	{
		return Volatile.Read(ref _sensorTypeManagerArray);
	}

	internal static DateTimeManager4 GetDateTimeManager4()
	{
		return _int64Handler4.GetDateTimeManager4();
	}

	internal static async Task<DateTimeManager4> ResolveDateTimeManager4Async(Func<DateTimeManager4> selector, Action callback, TimeSpan timeout, TimeSpan timeout2, CancellationToken cancellationToken)
	{
		DateTimeManager4 dateTimeManager = selector();
		callback();
		Stopwatch stopwatch = Stopwatch.StartNew();
		DateTimeManager4 dateTimeManager2;
		while (true)
		{
			if (stopwatch.Elapsed < timeout2)
			{
				cancellationToken.ThrowIfCancellationRequested();
				dateTimeManager2 = selector();
				if (dateTimeManager2 != null && dateTimeManager2.Validate() && dateTimeManager2.GetUnavailableMode() == UnavailableMode.Success)
				{
					double? num = dateTimeManager2.ResolveDouble(DateTime.UtcNow);
					if (num.HasValue)
					{
						double valueOrDefault = num.GetValueOrDefault();
						if (valueOrDefault <= timeout.TotalMilliseconds && (dateTimeManager == null || dateTimeManager2.GetNumber() != dateTimeManager.GetNumber() || dateTimeManager2.GetNumber2() > dateTimeManager.GetNumber2()))
						{
							break;
						}
					}
				}
				await Task.Delay(100, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				continue;
			}
			throw new TimeoutException($"FreshCpuTelemetryTimeout:{selector()?.GetUnavailableMode()}");
		}
		return dateTimeManager2;
	}

	private static async Task CleanupResourcesAsync(CancellationToken cancellationToken)
	{
		long num = 0L;
		try
		{
			if (IsEnabled2)
			{
				return;
			}
			if (!_isEnabled4)
			{
				Open();
			}
			if (IsEnabled2)
			{
				return;
			}
			num = Volatile.Read(ref _length);
			bool flag = false;
			while (!cancellationToken.IsCancellationRequested)
			{
				Int64Handler int64Handler = GetInt64Handler();
				long num2 = ((int64Handler == null) ? 0L : Stopwatch.GetTimestamp());
				PrimaryMode primaryMode = GetPrimaryMode();
				bool flag2 = primaryMode == PrimaryMode.All;
				bool flag3 = primaryMode == PrimaryMode.CpuOnly;
				_computer.Accept(new SubEntry(primaryMode));
				long num3 = ((int64Handler == null) ? 0L : Stopwatch.GetTimestamp());
				List<SensorTypeManager> list = new List<SensorTypeManager>();
				float? single = null;
				float? single2 = null;
				float? single3 = null;
				float? single4 = null;
				float? single5 = null;
				float? single6 = null;
				float? single7 = null;
				float? single8 = null;
				foreach (IHardware item in _computer.Hardware)
				{
					if (!IsValidHardwareType(item.HardwareType, primaryMode))
					{
						continue;
					}
					AddEntry(item, null, list, flag2, flag3);
					if (item.HardwareType == HardwareType.Cpu)
					{
						single = ResolveSingle(item.Sensors, SensorType.Temperature, (LibreHardwareOption)0);
						single2 = ResolveSingle(item.Sensors, SensorType.Load, (LibreHardwareOption)1);
						single3 = ResolveSingle(item.Sensors, SensorType.Power, (LibreHardwareOption)2);
						single4 = ResolveSingle(item.Sensors, SensorType.Clock, (LibreHardwareOption)3);
					}
					if (!item.HardwareType.ToString().StartsWith("Gpu", StringComparison.Ordinal))
					{
						continue;
					}
					ISensor[] sensors = item.Sensors;
					foreach (ISensor sensor in sensors)
					{
						if (sensor.SensorType == SensorType.Temperature && sensor.Name.Contains("GPU Core"))
						{
							single5 = sensor.Value;
						}
						else if (sensor.SensorType == SensorType.Load && sensor.Name.Contains("GPU Core"))
						{
							single6 = sensor.Value;
						}
						else if (sensor.SensorType == SensorType.Clock && sensor.Name.Contains("GPU Core"))
						{
							single7 = sensor.Value;
						}
						else if (sensor.SensorType == SensorType.Clock && sensor.Name.Contains("GPU Memory"))
						{
							single8 = sensor.Value;
						}
					}
				}
				DateTime utcNow = DateTime.UtcNow;
				Volatile.Write(ref _sensorTypeManagerArray, list.ToArray());
				Int64Handler4 int64Handler2 = _int64Handler4;
				long value = num;
				SingleManager6 singleManager = new SingleManager6();
				singleManager.SetSingle(single);
				singleManager.SetSingle2(single2);
				singleManager.SetSingle3(single3);
				singleManager.SetSingle4(single4);
				singleManager.SetSingle5(single5);
				singleManager.SetSingle6(single6);
				singleManager.SetSingle7(single7);
				singleManager.SetSingle8(single8);
				if (int64Handler2.TryGetValue(value, singleManager, utcNow, DateTime.UtcNow, out var dateTimeManager))
				{
					long num4 = ((int64Handler == null) ? 0L : Stopwatch.GetTimestamp());
					if (!flag)
					{
						flag = true;
						AppLogger.Debug($"[LibreHardware][Telemetry] session={dateTimeManager.GetNumber()}; sequence={dateTimeManager.GetNumber2()}; " + $"captured={dateTimeManager.GetNullable():O}; published={dateTimeManager.GetDateTime():O}; " + $"temp_valid={dateTimeManager.GetNullable2().HasValue}; load_valid={dateTimeManager.GetNullable3().HasValue}; " + $"clock_valid={dateTimeManager.GetNullable5().HasValue}; refresh_result={dateTimeManager.GetUnavailableMode()}.");
					}
					_eventCallback?.Invoke();
					int64Handler?.ApplyInt64(num3 - num2, num4 - num3, Stopwatch.GetTimestamp() - num4, flag2, flag3);
					await Task.Delay(Volatile.Read(ref _count), cancellationToken);
					continue;
				}
				break;
			}
		}
		catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
		{
		}
		catch (Exception ex2)
		{
			IsEnabled2 = true;
			if (num != 0L)
			{
				_int64Handler4.IsValidInt64(num, ex2.GetType().Name, DateTime.UtcNow);
			}
			AppLogger.WarnString("[LibreHardware] Monitoring loop failed", ex2);
		}
		finally
		{
			lock (_syncRoot)
			{
				bool flag4 = false;
				CancellationTokenSource cts = _cts;
				if (cts != null && cts.Token == cancellationToken)
				{
					_cts.Dispose();
					_cts = null;
					_task = null;
					flag4 = _isEnabled && !_isEnabled2;
					_isEnabled = false;
				}
				if (flag4)
				{
					RunAction4(CalculateValue(), GetPrimaryMode());
				}
			}
		}
	}

	private static void RunAction6()
	{
		lock (_state)
		{
			_computer.IsBatteryEnabled = true;
			_computer.IsControllerEnabled = true;
			_computer.IsMemoryEnabled = true;
			_computer.IsMotherboardEnabled = true;
			_computer.IsNetworkEnabled = true;
			_computer.IsPowerMonitorEnabled = true;
			_computer.IsPsuEnabled = true;
			_computer.IsStorageEnabled = true;
		}
	}

	internal static bool IsValidHardwareType(HardwareType hardwareType, PrimaryMode primaryMode)
	{
		return primaryMode switch
		{
			PrimaryMode.Primary => hardwareType == HardwareType.Cpu || hardwareType.ToString().StartsWith("Gpu", StringComparison.Ordinal),
			PrimaryMode.All => true,
			PrimaryMode.CpuOnly => hardwareType == HardwareType.Cpu,
			_ => false,
		};
	}

	private static void AddEntry(IHardware hardware, string text, ICollection<SensorTypeManager> items, bool flag3, bool flag4)
	{
		if (!flag4 || hardware.HardwareType == HardwareType.Cpu)
		{
			string text2 = (string.IsNullOrEmpty(text) ? hardware.Name : (text + " / " + hardware.Name));
			SubEntry3 subEntry = (flag3 ? ResolveSubEntry3(hardware) : _subEntry3);
			ISensor[] sensors = hardware.Sensors;
			foreach (ISensor sensor in sensors)
			{
				SubEntry2 subEntry2 = (flag3 ? ResolveSubEntry2(sensor) : _subEntry2);
				items.Add(new SensorTypeManager(hardware.Identifier.ToString(), text2, hardware.HardwareType.ToString(), subEntry.GetText(), subEntry.GetText2(), sensor.Identifier.ToString(), sensor.Name, sensor.SensorType, sensor.Value, sensor.IsDefaultHidden, subEntry2.GetNullable(), subEntry2.GetNullable2(), subEntry2.GetNullable3(), subEntry2.GetNullable4(), subEntry2.GetReadOnlyList(), (sensor as ICpuCoreSensor)?.ApicIds));
			}
			IHardware[] subHardware = hardware.SubHardware;
			for (int i = 0; i < subHardware.Length; i++)
			{
				AddEntry(subHardware[i], text2, items, flag3, flag4);
			}
		}
	}

	private static SubEntry3 ResolveSubEntry3(IHardware hardware)
	{
		string text = hardware.Identifier.ToString();
		if (_cache.TryGetValue(text, out var value))
		{
			return value;
		}
		try
		{
			value = new SubEntry3(string.Join(Environment.NewLine, hardware.Properties.Select((KeyValuePair<string, string> keyValuePair8) => keyValuePair8.Key + ": " + keyValuePair8.Value)), string.Empty);
		}
		catch (Exception ex)
		{
			AppLogger.Debug("[LibreHardware] Failed to read metadata for " + text + ": " + ex.Message);
			value = new SubEntry3(string.Empty, string.Empty);
		}
		_cache[text] = value;
		return value;
	}

	private static SubEntry2 ResolveSubEntry2(ISensor sensor)
	{
		string text = sensor.Identifier.ToString();
		if (_cache2.TryGetValue(text, out var value))
		{
			return value;
		}
		try
		{
			ISensorLimits sensorLimits = sensor as ISensorLimits;
			ICriticalSensorLimits criticalSensorLimits = sensor as ICriticalSensorLimits;
			NameModel8[] items = sensor.Parameters.Select((IParameter parameter9) => new NameModel8(parameter9.Identifier.ToString(), parameter9.Name, parameter9.Description, parameter9.Value, parameter9.DefaultValue, parameter9.IsDefault)).ToArray();
			value = new SubEntry2(sensorLimits?.LowLimit, sensorLimits?.HighLimit, criticalSensorLimits?.CriticalLowLimit, criticalSensorLimits?.CriticalHighLimit, items);
		}
		catch (Exception ex)
		{
			AppLogger.Debug("[LibreHardware] Failed to read sensor metadata for " + text + ": " + ex.Message);
			value = new SubEntry2(null, null, null, null, Array.Empty<NameModel8>());
		}
		_cache2[text] = value;
		return value;
	}

	private static float? ResolveSingle(ISensor[] iSensorArray, SensorType sensorType, LibreHardwareOption libreHardwareOption)
	{
		return iSensorArray.Where((ISensor sensor2) => sensor2.SensorType == sensorType && sensor2.Value.HasValue).Select((ISensor sensor3) => new
		{
			Sensor = sensor3,
			Priority = CoreUtility7.CalculateValue(libreHardwareOption, sensor3.Name)
		}).Where(input10 => input10.Priority > 0)
			.OrderByDescending(input11 => input11.Priority)
			.Select(input12 => (float?)input12.Sensor.Value.Value)
			.FirstOrDefault();
	}
}
