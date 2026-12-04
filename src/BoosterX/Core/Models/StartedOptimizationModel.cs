using System;
using System.Globalization;
using System.Threading;

namespace BoosterX.Core;

internal static class StartedOptimizationModel
{
	private static readonly TimeSpan _duration = TimeSpan.FromHours(24.0);

	private static readonly TimeSpan _duration2 = TimeSpan.FromMinutes(3.0);

	private static EventHandler _eventHandler;

	public static bool StartedOptimization => AppSettings.Stored.GetWelcomeTodoStartedOptimization().GetValueOrDefault();

	public static bool AppliedOptimization => AppSettings.Stored.GetWelcomeTodoAppliedOptimization().GetValueOrDefault();

	public static bool VisitedBackUp => AppSettings.Stored.GetWelcomeTodoVisitedBackUp().GetValueOrDefault();

	public static bool VisitedApps => AppSettings.Stored.GetWelcomeTodoVisitedApps().GetValueOrDefault();

	public static bool ComparisonCompleted
	{
		get
		{
			if (Validate5())
			{
				return !string.IsNullOrWhiteSpace(GetText2());
			}
			return false;
		}
	}

	public static bool ComparisonRebooted
	{
		get
		{
			if (Validate5() && TryGetValue(out var timestamp))
			{
				return SystemManagerHelper10.GetDateTimeOffset().ToUniversalTime() > timestamp;
			}
			return false;
		}
	}

	public static bool ComparisonDelayElapsed
	{
		get
		{
			if (!ComparisonRebooted)
			{
				return false;
			}
			DateTimeOffset dateTimeOffset = SystemManagerHelper10.GetDateTimeOffset().ToUniversalTime();
			return DateTimeOffset.UtcNow - dateTimeOffset >= _duration2;
		}
	}

	public static void Subscribe(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Combine(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public static void Unsubscribe(EventHandler eventHandler)
	{
		EventHandler eventHandler2 = _eventHandler;
		EventHandler eventHandler3;
		do
		{
			eventHandler3 = eventHandler2;
			EventHandler value = (EventHandler)Delegate.Remove(eventHandler3, eventHandler);
			eventHandler2 = Interlocked.CompareExchange(ref _eventHandler, value, eventHandler3);
		}
		while ((object)eventHandler2 != eventHandler3);
	}

	public static bool Validate()
	{
		return AppSettings.Stored.GetWelcomeTodoFinished().GetValueOrDefault();
	}

	public static bool Validate2()
	{
		return AppSettings.Stored.GetWelcomeTodoSkipped().GetValueOrDefault();
	}

	public static bool Validate3()
	{
		return AppSettings.Stored.GetWelcomeTodoShowFirstSteps() != false;
	}

	public static bool Validate4()
	{
		if (Validate3() && !Validate())
		{
			return !Validate2();
		}
		return false;
	}

	public static string GetText()
	{
		return AppSettings.Stored.GetPreOptimizationBenchmarkRunId();
	}

	public static string GetText2()
	{
		return AppSettings.Stored.GetWelcomeTodoComparisonAfterRunId();
	}

	public static bool Validate5()
	{
		if (Matches() && AppliedOptimization)
		{
			if (TryGetValue(out var timestamp))
			{
				return DateTimeOffset.UtcNow - timestamp <= _duration;
			}
			return false;
		}
		return false;
	}

	public static TimeSpan GetTimeSpan()
	{
		if (!ComparisonRebooted)
		{
			return _duration2;
		}
		TimeSpan timeSpan = _duration2 - (DateTimeOffset.UtcNow - SystemManagerHelper10.GetDateTimeOffset().ToUniversalTime());
		if (!(timeSpan > TimeSpan.Zero))
		{
			return TimeSpan.Zero;
		}
		return timeSpan;
	}

	public static bool Validate6()
	{
		if (Validate5() && !ComparisonCompleted && ComparisonRebooted)
		{
			return ComparisonDelayElapsed;
		}
		return false;
	}

	public static int CalculateValue()
	{
		int num = 0;
		if (StartedOptimization)
		{
			num++;
		}
		if (AppliedOptimization)
		{
			num++;
		}
		if (VisitedBackUp)
		{
			num++;
		}
		if (VisitedApps)
		{
			num++;
		}
		if (ComparisonCompleted)
		{
			num++;
		}
		return num;
	}

	public static int CalculateValue2()
	{
		return 4 + (Validate5() ? 1 : 0);
	}

	public static bool Validate7()
	{
		return CalculateValue() == CalculateValue2();
	}

	public static void RunAction()
	{
		ApplyStartedOptimizationOption((StartedOptimizationOption)0);
	}

	public static void RunAction2()
	{
		ApplyStartedOptimizationOption((StartedOptimizationOption)1);
		Matches2();
		RunAction7();
	}

	public static void RunAction3()
	{
		ApplyStartedOptimizationOption((StartedOptimizationOption)2);
	}

	public static void RunAction4()
	{
		ApplyStartedOptimizationOption((StartedOptimizationOption)3);
	}

	public static void ApplyStartedOptimizationOption(StartedOptimizationOption startedOptimizationOption)
	{
		if (startedOptimizationOption switch
		{
			(StartedOptimizationOption)0 => CreateBoolean(AppSettings.Stored.GetWelcomeTodoStartedOptimization(), delegate(bool? enabled3)
			{
				AppSettings.Stored.SetWelcomeTodoStartedOptimization(enabled3);
			}), 
			(StartedOptimizationOption)1 => CreateBoolean(AppSettings.Stored.GetWelcomeTodoAppliedOptimization(), delegate(bool? enabled4)
			{
				AppSettings.Stored.SetWelcomeTodoAppliedOptimization(enabled4);
			}), 
			(StartedOptimizationOption)2 => CreateBoolean(AppSettings.Stored.GetWelcomeTodoVisitedBackUp(), delegate(bool? enabled5)
			{
				AppSettings.Stored.SetWelcomeTodoVisitedBackUp(enabled5);
			}), 
			(StartedOptimizationOption)3 => CreateBoolean(AppSettings.Stored.GetWelcomeTodoVisitedApps(), delegate(bool? enabled6)
			{
				AppSettings.Stored.SetWelcomeTodoVisitedApps(enabled6);
			}), 
			_ => false, 
		})
		{
			RunAction7();
		}
	}

	public static void RunActionString(string value)
	{
		if (!string.IsNullOrWhiteSpace(value))
		{
			AppSettings.Stored.SetWelcomeTodoComparisonAfterRunId(value);
			RunAction7();
		}
	}

	public static void RunAction5()
	{
		if (Validate7() && !Validate())
		{
			AppSettings.Stored.SetWelcomeTodoFinished(true);
			AppSettings.Stored.SetWelcomeTodoSkipped(false);
			AppSettings.Stored.SetWelcomeTodoShowFirstSteps(false);
			RunAction7();
		}
	}

	public static void RunAction6()
	{
		if (false | ValidateBoolean(AppSettings.Stored.GetWelcomeTodoSkipped(), flag: true, delegate(bool? enabled7)
		{
			AppSettings.Stored.SetWelcomeTodoSkipped(enabled7);
		}) | ValidateBoolean(AppSettings.Stored.GetWelcomeTodoShowFirstSteps(), flag: false, delegate(bool? enabled8)
		{
			AppSettings.Stored.SetWelcomeTodoShowFirstSteps(enabled8);
		}))
		{
			RunAction7();
		}
	}

	public static void RunActionBoolean(bool enabled)
	{
		bool flag = false;
		flag = false | ValidateBoolean(AppSettings.Stored.GetWelcomeTodoShowFirstSteps(), enabled, delegate(bool? enabled9)
		{
			AppSettings.Stored.SetWelcomeTodoShowFirstSteps(enabled9);
		});
		if (enabled)
		{
			flag = (flag |= ValidateBoolean(AppSettings.Stored.GetWelcomeTodoFinished(), flag: false, delegate(bool? enabled10)
			{
				AppSettings.Stored.SetWelcomeTodoFinished(enabled10);
			})) | ValidateBoolean(AppSettings.Stored.GetWelcomeTodoSkipped(), flag: false, delegate(bool? enabled11)
			{
				AppSettings.Stored.SetWelcomeTodoSkipped(enabled11);
			});
		}
		else if (!Validate())
		{
			flag |= ValidateBoolean(AppSettings.Stored.GetWelcomeTodoSkipped(), flag: true, delegate(bool? enabled12)
			{
				AppSettings.Stored.SetWelcomeTodoSkipped(enabled12);
			});
		}
		if (flag)
		{
			RunAction7();
		}
	}

	private static bool ValidateBoolean(bool? enabled, bool flag, Action<bool?> callback)
	{
		if (enabled == flag)
		{
			return false;
		}
		callback(flag);
		return true;
	}

	private static bool CreateBoolean(bool? enabled, Action<bool?> callback)
	{
		if (enabled.GetValueOrDefault())
		{
			return false;
		}
		callback(true);
		return true;
	}

	private static bool Matches()
	{
		if (string.Equals(AppSettings.Stored.GetPreOptimizationBenchmarkState(), "Completed", StringComparison.OrdinalIgnoreCase))
		{
			return !string.IsNullOrWhiteSpace(GetText());
		}
		return false;
	}

	private static bool Matches2()
	{
		if (Matches() && AppliedOptimization)
		{
			if (string.Equals(AppSettings.Stored.GetWelcomeTodoComparisonBaselineRunId(), GetText(), StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(AppSettings.Stored.GetWelcomeTodoComparisonOfferUtc()))
			{
				return false;
			}
			AppSettings.Stored.SetWelcomeTodoComparisonBaselineRunId(GetText());
			AppSettings.Stored.SetWelcomeTodoComparisonAfterRunId(null);
			AppSettings.Stored.SetWelcomeTodoComparisonOfferUtc(DateTimeOffset.UtcNow.ToString("O"));
			return true;
		}
		return false;
	}

	private static bool TryGetValue(out DateTimeOffset timestamp)
	{
		if (!Matches2() && string.IsNullOrWhiteSpace(AppSettings.Stored.GetWelcomeTodoComparisonOfferUtc()))
		{
			timestamp = default(DateTimeOffset);
			return false;
		}
		return DateTimeOffset.TryParse(AppSettings.Stored.GetWelcomeTodoComparisonOfferUtc(), null, DateTimeStyles.RoundtripKind, out timestamp);
	}

	private static void RunAction7()
	{
		_eventHandler?.Invoke(null, EventArgs.Empty);
	}
}
