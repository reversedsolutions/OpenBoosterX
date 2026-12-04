using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Core;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.StresserX;
using PIManagerX;

namespace BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;

internal sealed class StresserXService : IDisposable
{
	private static readonly BoosterX.Modules.AppFeatures.Modules.StresserX.StresserXService _stresserXService = new BoosterX.Modules.AppFeatures.Modules.StresserX.StresserXService(delegate
	{
		using Process process2 = Process.GetCurrentProcess();
		return process2.PriorityClass;
	}, delegate(ProcessPriorityClass processPriorit21)
	{
		using Process process = Process.GetCurrentProcess();
		process.PriorityClass = processPriorit21;
	});

	private IDisposable _disposable;

	private readonly Process _process;

	private readonly JobObjectGuard _jobObjectGuard;

	private readonly StreamWriter _writer;

	private readonly ExceptionHandler _exceptionHandler;

	private readonly string _name;

	private readonly string _name2;

	private readonly string _name3;

	private readonly object _syncRoot = new object();

	private readonly CancellationTokenSource _cts;

	private readonly Thread _thread;

	private Thread _thread2;

	private readonly TaskCompletionSource<JObject> _taskCompletionSource;

	private long _length;

	private long _length2;

	private int _count;

	private int _count2;

	private int _count3;

	private int _count4;

	private int _count5;

	private WorkerIndexModel _workerIndexModel;

	private Exception _exception;

	private volatile bool _isEnabled = true;

	private volatile bool _isEnabled2;

	private volatile bool _isEnabled3;

	private int _count6;

	private volatile bool _isEnabled4;

	private string _text;

	private string _text2;

	private string _text3;

	private JObject _jObject;

	private IReadOnlyList<GroupModel> _items;

	private long _length3;

	private JObject _jObject2;

	private bool _isEnabled5;

	private IReadOnlyList<GroupModel> _list2 = Array.Empty<GroupModel>();

	private StresserXService(Process process, JobObjectGuard jobObjectGuard, StreamWriter writer, string text3, string text4, string text5, int count6, ExceptionHandler exceptionHandler, int count8)
	{
		StresserXService stresserXService = this;
		_process = process;
		_jobObjectGuard = jobObjectGuard;
		_writer = writer;
		_name = text3;
		_name2 = text4;
		_name3 = text5;
		_count5 = count6;
		_exceptionHandler = exceptionHandler;
		_taskCompletionSource = new TaskCompletionSource<JObject>();
		_cts = new CancellationTokenSource();
		_thread = new Thread((ThreadStart)delegate
		{
			stresserXService.RunAction(count8);
		})
		{
			IsBackground = true,
			Name = "StresserX host lease"
		};
		_thread.Start();
	}

	internal IReadOnlyList<GroupModel> GetGroupModel()
	{
		lock (_syncRoot)
		{
			return _list2;
		}
	}

	internal int CalculateValue()
	{
		lock (_syncRoot)
		{
			return _count5;
		}
	}

	internal bool Validate()
	{
		return _isEnabled;
	}

	internal Exception GetException()
	{
		lock (_syncRoot)
		{
			return _exception;
		}
	}

	internal long CalculateValue2()
	{
		lock (_syncRoot)
		{
			return _length;
		}
	}

	internal long CalculateValue3()
	{
		lock (_syncRoot)
		{
			return _length2;
		}
	}

	internal int CalculateValue4()
	{
		lock (_syncRoot)
		{
			return _count;
		}
	}

	internal WorkerIndexModel GetWorkerIndexModel()
	{
		lock (_syncRoot)
		{
			return _workerIndexModel;
		}
	}

	internal int CalculateValue5()
	{
		lock (_syncRoot)
		{
			return _count2;
		}
	}

	internal int CalculateValue6()
	{
		lock (_syncRoot)
		{
			return _count3;
		}
	}

	internal int CalculateValue7()
	{
		lock (_syncRoot)
		{
			return _count4;
		}
	}

	internal string GetText()
	{
		lock (_syncRoot)
		{
			return _text;
		}
	}

	internal string GetText2()
	{
		lock (_syncRoot)
		{
			return _text2;
		}
	}

	internal string GetText3()
	{
		lock (_syncRoot)
		{
			return _text3;
		}
	}

	internal JObject GetJObject()
	{
		lock (_syncRoot)
		{
			return _jObject;
		}
	}

	internal static StresserXService Create(DevelopmentUnsignedService developmentUnsignedService, IReadOnlyList<GroupModel> items, IntegerMode integerMode, TimeSpanManager timeSpanManager, CancellationToken cancellationToken, bool flag5, ExceptionHandler exceptionHandler, string text7, TimeSpan? timeout, string text9)
	{
		exceptionHandler = exceptionHandler ?? ((text9 != null) ? ExceptionHandler._exceptionHandler2 : ExceptionHandler._exceptionHandler);
		if (developmentUnsignedService == null)
		{
			throw new ArgumentNullException("package");
		}
		if (!developmentUnsignedService.Validate())
		{
			throw new CustomBoosterXException2("The StresserX worker is not available: " + developmentUnsignedService.GetReason());
		}
		if (items != null && items.Count != 0)
		{
			if (timeSpanManager == null)
			{
				throw new ArgumentNullException("policy");
			}
			if (text9 != null)
			{
				throw new CustomBoosterXException("Fault injection is unavailable in this client build.");
			}
			CoreController31 coreController = timeSpanManager.GetCoreController31() ?? TimeSpanHelper.ResolveCoreController31(integerMode, flag5);
			string text10 = text7 ?? developmentUnsignedService.GetText();
			string text11 = timeSpanManager.GetText2() ?? ("run-" + Guid.NewGuid().ToString("N"));
			string text12 = BuildText(string.IsNullOrWhiteSpace(timeSpanManager.GetText()) ? integerMode.ToString() : timeSpanManager.GetText());
			JobObjectGuard jobObjectGuard = null;
			Process process = null;
			IDisposable disposable = null;
			try
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				jobObjectGuard = JobObjectGuard.Create();
				process = LaunchProcess(text10, developmentUnsignedService.GetText2(), text9);
				if (!jobObjectGuard.TryAssign(process.Handle, out var win32Error))
				{
					throw new CustomBoosterXException6("The worker process could not be attached to its job object (Win32 error " + win32Error.ToString(CultureInfo.InvariantCulture) + ").");
				}
				stopwatch.Stop();
				process.PriorityClass = ProcessPriorityClass.BelowNormal;
				disposable = _stresserXService.ResolveDisposable(exceptionHandler);
				exceptionHandler.RunAction("[StresserX] worker priority=BelowNormal; host priority lease=" + (disposable != null));
				StresserXService stresserXService = new StresserXService(process, jobObjectGuard, new StreamWriter(process.StandardInput.BaseStream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false))
				{
					AutoFlush = true
				}, text11, text12, coreController.GetText(), items.Count, exceptionHandler, 5000);
				stresserXService._disposable = disposable;
				stresserXService._isEnabled5 = text9 != null;
				stresserXService.RunAction2();
				exceptionHandler.RunAction("[StresserX] owned_process pid=" + process.Id + "; path=" + text10 + "; package_source=" + developmentUnsignedService.GetText4() + "; job_attached=true; run_id=" + text11 + "; launch_job_ms=" + stopwatch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture));
				Stopwatch stopwatch2 = Stopwatch.StartNew();
				stresserXService.ApplyTimeSpan(timeout ?? TimeSpanHelper.GetTimeSpan2(), developmentUnsignedService);
				stopwatch2.Stop();
				if (timeSpanManager.GetFlag2() && ((int?)stresserXService._taskCompletionSource.Task.Result["capabilities"]?["desktop_contract"]).GetValueOrDefault() != 2)
				{
					throw new CustomBoosterXException("AutoCO requires desktop validation contract 2 before tuning writes.");
				}
				JObject jObject = new JObject
				{
					["v"] = 1,
					["type"] = "run_stage",
					["run_id"] = text11,
					["stage_id"] = text12,
					["kernel"] = coreController.GetText(),
					["isa"] = coreController.GetText2(),
					["seed"] = (uint)timeSpanManager.GetSeed(),
					["duration_ms"] = CalculateValueTimeSpan(timeSpanManager.GetTimeSpan(), timeSpanManager.GetNullable3()),
					["budget_blocks"] = 5000000000L,
					["working_set_kib"] = timeSpanManager.GetWorkingSetKib(),
					["mode"] = coreController.GetText3(),
					["targets"] = ResolveJArray(items)
				};
				if (timeSpanManager.GetFlag())
				{
					if (((int?)stresserXService._taskCompletionSource.Task.Result["capabilities"]?["desktop_contract"]).GetValueOrDefault() != 2)
					{
						throw new CustomBoosterXException("Worker does not support desktop validation contract 2.");
					}
					jObject["affinity"] = "scheduler_group";
				}
				if (coreController.GetText3() == "burst")
				{
					jObject["active_ms"] = CalculateValue8(timeSpanManager.GetTimeSpan4());
					jObject["idle_ms"] = CalculateValue8(timeSpanManager.GetTimeSpan4());
				}
				else if (coreController.GetText3() == "idle_wake")
				{
					jObject["active_ms"] = CalculateValue8(timeSpanManager.GetTimeSpan5());
					jObject["idle_ms"] = CalculateValue8(timeSpanManager.GetTimeSpan6());
				}
				stresserXService._items = items;
				stresserXService._length3 = (long)jObject["duration_ms"];
				stresserXService._jObject2 = (JObject)jObject.GetParentModel5();
				Stopwatch stopwatch3 = Stopwatch.StartNew();
				stresserXService.ApplyJObject5(jObject, flag: true);
				stresserXService.ApplyCancellationToken(cancellationToken);
				stopwatch3.Stop();
				if (timeSpanManager.GetText2() != null)
				{
					exceptionHandler.RunAction("[StresserX] startup_timing run_id=" + text11 + "; stage_id=" + text12 + "; handshake_ms=" + stopwatch2.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture) + "; stage_accept_ms=" + stopwatch3.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture));
				}
				return stresserXService;
			}
			catch (Exception)
			{
				try
				{
					jobObjectGuard?.Terminate();
				}
				catch (Exception)
				{
				}
				try
				{
					if (process != null && !process.HasExited)
					{
						process.Kill();
					}
				}
				catch (Exception)
				{
				}
				try
				{
					process?.Dispose();
				}
				catch (Exception)
				{
				}
				try
				{
					jobObjectGuard?.Dispose();
				}
				finally
				{
					disposable?.Dispose();
				}
				throw;
			}
		}
		throw new ArgumentException("At least one logical processor is required.", "processors");
	}

	internal bool CancelOperation(TimeSpan timeout)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		_cts.Cancel();
		if (Interlocked.Exchange(ref _count6, 1) == 0)
		{
			try
			{
				if (GetJObject() == null)
				{
					ApplyJObject5(new JObject
					{
						["v"] = 1,
						["type"] = "cancel",
						["run_id"] = _name,
						["stage_id"] = _name2
					}, flag: false);
				}
				ApplyJObject5(new JObject
				{
					["v"] = 1,
					["type"] = "shutdown"
				}, flag: false);
			}
			catch (Exception ex)
			{
				_exceptionHandler.SetIpc("[StresserX] stop request failed: " + ex.GetType().Name);
			}
		}
		RunAction5();
		_isEnabled = false;
		TimeSpan timeout2 = ((timeout <= TimeSpan.Zero) ? TimeSpanHelper.GetTimeSpan() : timeout);
		bool flag2;
		bool flag;
		if (flag2 = !(flag = IsValidTimeSpan(timeout2)))
		{
			_exceptionHandler.RunActionString("[StresserX] worker did not exit within " + timeout2.TotalSeconds.ToString("F1", CultureInfo.InvariantCulture) + "s; terminating the job object.", null);
			try
			{
				_jobObjectGuard.Terminate();
			}
			catch (Exception exception)
			{
				_exceptionHandler.RunActionString("[StresserX] owned job termination failed", exception);
			}
			flag = IsValidTimeSpan(TimeSpan.FromSeconds(5.0));
		}
		bool flag3;
		bool flag4 = (flag3 = flag && _thread2.Join(timeout2)) && GetJObject() != null;
		if (flag && _process.ExitCode != 0)
		{
			lock (_syncRoot)
			{
				if (_exception == null)
				{
					_exception = new CustomBoosterXException3("Worker exit code " + _process.ExitCode);
				}
			}
		}
		stopwatch.Stop();
		_exceptionHandler.RunAction("[StresserX] cleanup pid=" + _process.Id + "; run_id=" + _name + "; stdout_drained=" + flag3 + "; terminal_received=" + flag4 + "; exited=" + flag + "; exit_code=" + (flag ? _process.ExitCode.ToString(CultureInfo.InvariantCulture) : "pending") + "; cleanup_ms=" + stopwatch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture));
		if (flag && flag4 && !flag2)
		{
			return _process.ExitCode == 0;
		}
		return false;
	}

	private bool IsValidTimeSpan(TimeSpan timeout)
	{
		try
		{
			return _process.WaitForExit((int)Math.Max(1.0, timeout.TotalMilliseconds));
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void RunAction(int value)
	{
		int millisecondsTimeout = Math.Max(200, value / 3);
		JObject jObject = new JObject
		{
			["v"] = 1,
			["type"] = "keepalive",
			["lease_ms"] = value
		};
		try
		{
			while (!_cts.IsCancellationRequested && !_cts.Token.WaitHandle.WaitOne(millisecondsTimeout) && _count6 == 0 && _isEnabled)
			{
				ApplyJObject5(jObject, flag: false);
			}
		}
		catch (Exception)
		{
		}
	}

	private void RunAction2()
	{
		_thread2 = new Thread(RunAction6)
		{
			IsBackground = true,
			Name = "StresserX stdout reader"
		};
		Thread obj = new Thread(RunAction7)
		{
			IsBackground = true,
			Name = "StresserX stderr reader"
		};
		_thread2.Start();
		obj.Start();
	}

	private void RunAction3()
	{
		try
		{
			string value;
			while ((value = _process.StandardOutput.ReadLine()) != null)
			{
				RunActionString(value);
			}
		}
		catch (Exception ex)
		{
			lock (_syncRoot)
			{
				if (_exception == null)
				{
					_exception = ex;
				}
			}
			_exceptionHandler.RunActionString("[StresserX] stdout reader failed: " + ex.GetType().FullName + ": " + ex.Message, ex);
		}
		finally
		{
			_isEnabled = false;
		}
	}

	private void RunAction4()
	{
		try
		{
			string text;
			while ((text = _process.StandardError.ReadLine()) != null)
			{
				_exceptionHandler.SetIpc("[StresserX:stderr] " + text);
			}
		}
		catch (Exception)
		{
		}
	}

	private void RunActionString(string value)
	{
		JObject jObject;
		try
		{
			jObject = JObject.CreateString(value);
		}
		catch (BoosterXException3)
		{
			_exceptionHandler.RunActionString("[StresserX] ignoring an unparsable protocol line of " + value.Length.ToString(CultureInfo.InvariantCulture) + " characters.", null);
			return;
		}
		string text = (string)jObject["type"];
		_exceptionHandler.SetIpc("[StresserX] ipc=" + value);
		switch (text)
		{
		case "stage_started":
		case "progress":
		case "stage_result":
			if ((string)jObject["run_id"] != _name || (string)jObject["stage_id"] != _name2)
			{
				break;
			}
			goto default;
		default:
			switch (text)
			{
			case "stopped":
				_isEnabled = false;
				break;
			case "error":
				ApplyJObject4(jObject);
				break;
			case "stage_result":
				ApplyJObject3(jObject);
				break;
			case "progress":
				ApplyJObject2(jObject);
				break;
			case "stage_started":
				ApplyJObject(jObject);
				break;
			case "ready":
				_taskCompletionSource.TrySetResult(jObject);
				break;
			}
			return;
		}
		lock (_syncRoot)
		{
			if (_exception == null)
			{
				_exception = new CustomBoosterXException("Mismatched native stage identity.");
			}
		}
	}

	private void ApplyJObject(JObject jObject)
	{
		lock (_syncRoot)
		{
			_count5 = ((jObject["threads"] is JArray jArray) ? jArray.Count : ((int?)jObject["threads"]).GetValueOrDefault());
			if (_count5 != _items.Count)
			{
				_exception = new CustomBoosterXException("Worker started with an unexpected target count.");
			}
			string text = FormatText2(jObject, _jObject2, flag2: false, flag3: false);
			if (text != null)
			{
				_exception = new CustomBoosterXException(text);
			}
		}
		_isEnabled2 = true;
		_exceptionHandler.RunAction("[StresserX] stage_started kernel=" + (string)jObject["kernel"] + "; isa=" + (string)jObject["isa"] + "; mode=" + (string)jObject["mode"] + "; threads=" + CalculateValue().ToString(CultureInfo.InvariantCulture) + "; duration_ms=" + (string)jObject["duration_ms"] + "; mxcsr=" + (string)jObject["mxcsr"] + "; mxcsr_uniform=" + (string)jObject["mxcsr_uniform"]);
	}

	private void ApplyJObject2(JObject jObject)
	{
		lock (_syncRoot)
		{
			_list2 = ((jObject["threads"] as JArray) ?? new JArray()).Where(delegate(ParentModel parentModel11)
			{
				if (((bool?)parentModel11["active"]).GetValueOrDefault())
				{
					int? num = (int?)parentModel11["observed_logical_processor"];
					if (num.HasValue)
					{
						int valueOrDefault = num.GetValueOrDefault();
						if (valueOrDefault >= 0)
						{
							return valueOrDefault < 64;
						}
					}
					return false;
				}
				return false;
			}).Select((ParentModel parentModel12) => new GroupModel
			{
				Group = (ushort)parentModel12["processor_group"],
				Index = (byte)parentModel12["observed_logical_processor"]
			}).GroupBy((GroupModel groupModel13) => groupModel13.Label)
				.Select((IGrouping<string, GroupModel> grouping14) => grouping14.First())
				.ToArray();
			_length = ((long?)jObject["total_verified"]) ?? _length;
			_length2 = ((long?)jObject["total_blocks"]) ?? _length2;
			_count = ((int?)jObject["errors"]) ?? _count;
		}
	}

	private void ApplyJObject3(JObject jObject)
	{
		lock (_syncRoot)
		{
			_jObject = jObject;
			_list2 = Array.Empty<GroupModel>();
			_text = (string)jObject["status"];
			_text3 = (string)jObject["reason"];
			_length = ((long?)jObject["total_verified"]) ?? _length;
			_length2 = ((long?)jObject["total_blocks"]) ?? _length2;
			_count = ((int?)jObject["errors"]) ?? _count;
			_count2 = ((int?)jObject["transitions"]) ?? _count2;
			_count3 = ((int?)jObject["load_phases"]) ?? _count3;
			_count4 = ((int?)jObject["idle_phases"]) ?? _count4;
			_text2 = FormatText(_text);
			string text = ((_text == "Passed") ? (FormatText2(jObject, _jObject2, flag2: true, ((bool?)_taskCompletionSource.Task.Result["capabilities"]?["isa"]?["avx2_usable"]).GetValueOrDefault()) ?? FormatTextJObject(jObject, _items, _length3)) : null);
			if (text != null && _exception == null)
			{
				_exception = new CustomBoosterXException(text);
			}
			JObject jObject2 = jObject["first_mismatch"] as JObject;
			if (jObject2 != null && _workerIndexModel == null)
			{
				_workerIndexModel = new WorkerIndexModel
				{
					WorkerIndex = _items.ToList().FindIndex((GroupModel groupModel23) => groupModel23.Group == (int?)jObject2["processor_group"] && groupModel23.Index == (int?)jObject2["logical_processor"]),
					VerifiedLogicalProcessor = ((!_isEnabled2 || _exception != null) ? null : ResolveGroupModel(jObject, _jObject2)),
					BlockIndex = ((long?)jObject2["block"]).GetValueOrDefault(),
					Expected = CalculateValue9(jObject2["expected_bits"]),
					Actual = CalculateValue9(jObject2["actual_bits"]),
					Pattern = (string)jObject2["kernel"] + "#chain" + (string)jObject2["chain"] + ".lane" + (string)jObject2["lane"] + ".width" + (string)jObject2["width"]
				};
			}
			if (!ValidateString(_text) && _exception == null)
			{
				_exception = ResolveBoosterXException(_text, _text3);
			}
		}
		_isEnabled = false;
		string value;
		lock (_syncRoot)
		{
			value = "[StresserX] stage_result kernel=" + _name3 + "; status=" + _text + "; reason=" + (_text3 ?? "-") + "; verified=" + _length.ToString(CultureInfo.InvariantCulture) + "; attempted=" + _length2.ToString(CultureInfo.InvariantCulture) + "; errors=" + _count.ToString(CultureInfo.InvariantCulture) + "; transitions=" + _count2.ToString(CultureInfo.InvariantCulture);
		}
		_exceptionHandler.RunAction(value);
	}

	private void ApplyJObject4(JObject jObject)
	{
		string text = (string)jObject["code"];
		string text2 = (string)jObject["message"];
		lock (_syncRoot)
		{
			if (!_isEnabled2)
			{
				_exception = ResolveBoosterXExceptionString(text, text2);
			}
			else if (_exception == null)
			{
				_exception = ResolveBoosterXExceptionString(text, text2);
			}
		}
		_exceptionHandler.RunActionString("[StresserX] worker error " + text + ": " + text2, null);
	}

	private static BoosterXException ResolveBoosterXException(string value, string text)
	{
		string value2 = "StresserX reported stage status " + value + ": " + (text ?? "no reason given");
		switch (value)
		{
		default:
			return new CustomBoosterXException3(value2);
		case "ProtocolError":
			return new CustomBoosterXException(value2);
		case "Unsupported":
		case "AffinityFailure":
			return new CustomBoosterXException8(value2);
		case "CalculationMismatch":
		case "NonFinite":
			return new CustomBoosterXException7(value2);
		}
	}

	private static BoosterXException ResolveBoosterXExceptionString(string value, string text)
	{
		string value2 = "StresserX reported " + value + ": " + text;
		switch (value)
		{
		case "StageRejected":
		case "InvalidRunStage":
			return new CustomBoosterXException8(value2);
		case "UnsupportedProtocolVersion":
		case "InvalidField":
		case "UnknownCommand":
		case "MalformedMessage":
		case "OversizedMessage":
			return new CustomBoosterXException(value2);
		case "Busy":
			return new CustomBoosterXException(value2);
		default:
			return new CustomBoosterXException3(value2);
		}
	}

	private static string FormatText(string value)
	{
		return value switch
		{
			"Passed" => null,
			"NonFinite" => "NonFinite",
			"Cancelled" => "Cancelled",
			"NoProgress" => "NoProgress",
			"Unsupported" => "Unsupported",
			"ProtocolError" => "ProtocolError",
			"InternalError" => "WorkerCrashed",
			"AffinityFailure" => "AffinityFailure",
			"CalculationMismatch" => "CalculationMismatch",
			"WorkingSetCorruption" => "WorkingSetCorruption",
			_ => "WorkerFailure",
		};
	}

	private static bool ValidateString(string value)
	{
		return value == "Passed";
	}

	internal static string FormatTextJObject(JObject jObject, IReadOnlyList<GroupModel> items, long count2)
	{
		if (!((string)jObject["status"] != "Passed"))
		{
			long? num = (long?)jObject["errors"];
			long num2 = 0L;
			if (num == 0L && !(jObject["first_mismatch"] is JObject))
			{
				if ((long?)jObject["requested_duration_ms"] == count2 && !((long?)jObject["elapsed_ms"] < count2) && jObject["elapsed_ms"] != null && !((string)jObject["reason"] != "requested duration reached"))
				{
					if (jObject["threads"] is JArray jArray && jArray.Count == items.Count)
					{
						long num3 = 0L;
						foreach (GroupModel groupModel in items)
						{
							ParentModel[] array = jArray.Where((ParentModel parentModel2) => (int?)parentModel2["processor_group"] == groupModel.Group && (int?)parentModel2["logical_processor"] == groupModel.Index).ToArray();
							if (array.Length == 1)
							{
								num = (long?)array[0]["errors"];
								num2 = 0L;
								if (num == 0L && ((long?)array[0]["verified"]).GetValueOrDefault() > 0L && (long?)array[0]["blocks"] == (long?)array[0]["verified"])
								{
									num3 += (long)array[0]["verified"];
									continue;
								}
							}
							return "A required native thread has missing, failed or unverified computation.";
						}
						if ((long?)jObject["total_verified"] == num3 && (long?)jObject["total_blocks"] == num3)
						{
							return null;
						}
						return "Native aggregate counters disagree with required thread evidence.";
					}
					return "Native terminal result is missing required threads.";
				}
				return "Native terminal result does not prove the requested computation duration.";
			}
		}
		return "Native terminal result is not error-free Passed.";
	}

	internal static string FormatText2(JObject jObject, JObject jObject2, bool flag2, bool flag3)
	{
		if (jObject2 == null)
		{
			return "Missing native request contract.";
		}
		string[] array = new string[6] { "kernel", "isa", "seed", "mode", "working_set_kib", "budget_blocks" };
		int num = 0;
		string text;
		while (true)
		{
			if (num < array.Length)
			{
				text = array[num];
				if (!ParentModel.IsValidParentModel4(jObject[text], jObject2[text]))
				{
					break;
				}
				num++;
				continue;
			}
			if (!((string)jObject["kernel_set"] != "ks3") && !((string)jObject["affinity"] != (((string)jObject2["affinity"]) ?? "pinned")) && ParentModel.IsValidParentModel4(jObject["targets"], jObject2["targets"]))
			{
				if (!flag2)
				{
					return null;
				}
				if (((int?)jObject["coverage_contract"]).GetValueOrDefault() != 1)
				{
					return "Native coverage contract is unavailable.";
				}
				if (!(jObject["threads"] is JArray jArray))
				{
					return "Native coverage threads missing.";
				}
				foreach (ParentModel item in jArray)
				{
					JObject jObject3 = item["kernel_blocks"] as JObject;
					bool flag4;
					string[] array2 = ((!(flag4 = (string)jObject2["kernel"] == "mixed.wholecpu")) ? new string[1] { (string)jObject2["kernel"] } : new string[5] { "integer.a", "integer.b", "fp32.sse2", "fp64.sse2", "highboost.sse2" });
					if (flag4 && flag3)
					{
						array2 = array2.Concat(new string[2] { "fma32.avx2", "fma64.avx2" }).ToArray();
					}
					if (jObject3 != null && !array2.Any((string value6) => ((long?)jObject3[value6]).GetValueOrDefault() <= 0L) && !jObject3.GetNameModel4().Any((NameModel4 nameModel415) => (long)nameModel415.Value <= 0L) && jObject3.GetNameModel4().Sum((NameModel4 nameModel416) => (long)nameModel416.Value) == (long?)item["verified"] && ((long?)item["memory_passes"]).GetValueOrDefault() > 0L)
					{
						ulong num2 = CalculateValueParentModel(item["actual_affinity_mask"]);
						ulong num3 = CalculateValueParentModel(item["observed_processors_mask"]);
						if ((int?)item["actual_group"] == (int?)item["processor_group"] && num2 != 0L && num3 != 0L && (num3 & ~num2) == 0L && (!((string)jObject2["affinity"] != "scheduler_group") || num2 == (ulong)(1L << (int)item["logical_processor"])))
						{
							if ((string)jObject2["mode"] != "continuous" && (((long?)item["transitions"]).GetValueOrDefault() < 2L || ((long?)item["idle_ms"]).GetValueOrDefault() < (long)jObject2["idle_ms"] || ((long?)item["load_phases"]).GetValueOrDefault() == 0L))
							{
								return "Native idle/wake coverage incomplete.";
							}
							continue;
						}
						return "Native actual affinity coverage mismatch.";
					}
					return "Native verified kernel/memory coverage incomplete.";
				}
				return null;
			}
			return "Native target, affinity or kernel-set contract mismatch.";
		}
		return "Native executed contract mismatch:" + text;
	}

	internal static GroupModel ResolveGroupModel(JObject jObject, JObject jObject2)
	{
		JObject jObject3 = jObject?["first_mismatch"] as JObject;
		bool flag;
		if (!(flag = jObject3 == null))
		{
			bool flag2;
			switch ((string)jObject["status"])
			{
			default:
				flag2 = false;
				break;
			case "CalculationMismatch":
			case "WorkingSetCorruption":
			case "NonFinite":
				flag2 = true;
				break;
			}
			flag = !flag2;
		}
		if (!flag && ((long?)jObject["errors"]).GetValueOrDefault() > 0L && ((int?)jObject["coverage_contract"]).GetValueOrDefault() == 1 && FormatText2(jObject, jObject2, flag2: false, flag3: false) == null && !((string)jObject["affinity"] != "pinned") && ParentModel.IsValidParentModel4(jObject3["seed"], jObject2["seed"]))
		{
			int? count = (int?)jObject3["processor_group"];
			int? count2 = (int?)jObject3["logical_processor"];
			if (count.HasValue)
			{
				int valueOrDefault = count.GetValueOrDefault();
				if (valueOrDefault >= 0 && valueOrDefault <= 65535 && count2.HasValue)
				{
					switch (count2.GetValueOrDefault())
					{
					case 0:
					case 1:
					case 2:
					case 3:
					case 4:
					case 5:
					case 6:
					case 7:
					case 8:
					case 9:
					case 10:
					case 11:
					case 12:
					case 13:
					case 14:
					case 15:
					case 16:
					case 17:
					case 18:
					case 19:
					case 20:
					case 21:
					case 22:
					case 23:
					case 24:
					case 25:
					case 26:
					case 27:
					case 28:
					case 29:
					case 30:
					case 31:
					case 32:
					case 33:
					case 34:
					case 35:
					case 36:
					case 37:
					case 38:
					case 39:
					case 40:
					case 41:
					case 42:
					case 43:
					case 44:
					case 45:
					case 46:
					case 47:
					case 48:
					case 49:
					case 50:
					case 51:
					case 52:
					case 53:
					case 54:
					case 55:
					case 56:
					case 57:
					case 58:
					case 59:
					case 60:
					case 61:
					case 62:
					case 63:
					{
						ParentModel parentModel30 = jObject["threads"];
						JArray jArray = parentModel30 as JArray;
						if (jArray != null && jObject2["targets"] is JArray jArray2 && jArray.Count == jArray2.Count && jArray2.Count((ParentModel parentModel27) => (int?)parentModel27["processor_group"] == count && (int?)parentModel27["logical_processor"] == count2) == 1 && !jArray2.Any((ParentModel parentModel28) => jArray.Count((ParentModel parentModel25) => ParentModel.IsValidParentModel4(parentModel25["processor_group"], parentModel28["processor_group"]) && ParentModel.IsValidParentModel4(parentModel25["logical_processor"], parentModel28["logical_processor"])) != 1) && !jArray.Any(delegate(ParentModel parentModel17)
						{
							long? num3 = (long?)parentModel17["errors"];
							return (!num3.HasValue || num3.GetValueOrDefault() < 0L) ? true : false;
						}) && jArray.Sum((ParentModel parentModel18) => (long)parentModel18["errors"]) == (long?)jObject["errors"])
						{
							ParentModel parentModel31 = jArray.Single((ParentModel parentModel29) => (int?)parentModel29["processor_group"] == count && (int?)parentModel29["logical_processor"] == count2);
							ulong num = (ulong)(1L << count2.Value);
							long? num2 = (long?)parentModel31["errors"];
							if (num2.HasValue && num2.GetValueOrDefault() > 0L && (int?)parentModel31["actual_group"] == count && CalculateValueParentModel(parentModel31["actual_affinity_mask"]) == num && CalculateValueParentModel(parentModel31["observed_processors_mask"]) == num)
							{
								return new GroupModel
								{
									Group = (ushort)count.Value,
									Index = (byte)count2.Value
								};
							}
							return null;
						}
						break;
					}
					}
				}
			}
			return null;
		}
		return null;
	}

	private static ulong CalculateValueParentModel(ParentModel parentModel)
	{
		if (!ulong.TryParse(((string)parentModel)?.Replace("0x", string.Empty), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return 0uL;
		}
		return result;
	}

	private void ApplyTimeSpan(TimeSpan timeout, DevelopmentUnsignedService developmentUnsignedService)
	{
		if (!_taskCompletionSource.Task.Wait(timeout))
		{
			throw new CustomBoosterXException("StresserX did not report ready within " + timeout.TotalSeconds.ToString("F0", CultureInfo.InvariantCulture) + "s.");
		}
		JObject result = _taskCompletionSource.Task.Result;
		string text = (string)result["product"];
		int valueOrDefault = ((int?)result["protocol_major"]).GetValueOrDefault();
		string text2 = (string)result["kernel_set"];
		if (((bool?)result["capabilities"]?["self_test_only"]).GetValueOrDefault() != _isEnabled5)
		{
			throw new CustomBoosterXException("Self-test worker cannot be admitted to production validation.");
		}
		if (((int?)result["capabilities"]?["coverage_contract"]).GetValueOrDefault() != 1)
		{
			throw new CustomBoosterXException("Worker lacks measured coverage contract 1.");
		}
		if (!string.Equals(text, "StresserX", StringComparison.Ordinal))
		{
			throw new CustomBoosterXException("The worker identified itself as '" + text + "' instead of StresserX.");
		}
		if (valueOrDefault != 1)
		{
			throw new CustomBoosterXException("The worker speaks protocol major " + valueOrDefault.ToString(CultureInfo.InvariantCulture) + " but this client requires " + 1.ToString(CultureInfo.InvariantCulture) + ".");
		}
		if (!string.Equals(text2, "ks3", StringComparison.Ordinal))
		{
			throw new CustomBoosterXException("The worker kernel set is '" + text2 + "' but this client expects 'ks3'.");
		}
		_exceptionHandler.RunAction("[StresserX] ready product=" + text + "; worker_version=" + (string)result["worker_version"] + "; protocol=" + (string)result["protocol"] + "; kernel_set=" + text2 + "; executable=" + developmentUnsignedService.GetText() + "; sha256=" + developmentUnsignedService.GetSha256() + "; payload=" + developmentUnsignedService.GetPayload());
	}

	private void ApplyCancellationToken(CancellationToken cancellationToken)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		while (true)
		{
			if (stopwatch.Elapsed < TimeSpanHelper.GetTimeSpan2())
			{
				cancellationToken.ThrowIfCancellationRequested();
				if (_isEnabled2)
				{
					break;
				}
				lock (_syncRoot)
				{
					if (_exception != null)
					{
						throw _exception;
					}
				}
				Thread.Sleep(10);
				continue;
			}
			throw new CustomBoosterXException("StresserX did not start the requested stage in time.");
		}
	}

	private static JArray ResolveJArray(IReadOnlyList<GroupModel> items)
	{
		JArray jArray = new JArray();
		foreach (GroupModel item in items)
		{
			jArray.Add(new JObject
			{
				["processor_group"] = (int)item.Group,
				["logical_processor"] = (int)item.Index
			});
		}
		return jArray;
	}

	internal static long CalculateValueTimeSpan(TimeSpan timeout, TimeSpan? timeout2)
	{
		double num = Math.Ceiling(timeout.TotalMilliseconds);
		if (num < 1.0 || num > 3600000.0 || (timeout2.HasValue && num > timeout2.Value.TotalMilliseconds))
		{
			throw new ArgumentOutOfRangeException("timeout");
		}
		return (long)num;
	}

	private static int CalculateValue8(TimeSpan timeout)
	{
		return (int)Math.Min(Math.Max(1.0, Math.Ceiling(timeout.TotalMilliseconds)), 60000.0);
	}

	private static string BuildText(string value)
	{
		StringBuilder stringBuilder = new StringBuilder(value.Length);
		foreach (char c in value)
		{
			bool flag = (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '-' || c == '_' || c == '.';
			stringBuilder.Append(flag ? c : '_');
			if (stringBuilder.Length >= 64)
			{
				break;
			}
		}
		if (stringBuilder.Length != 0)
		{
			return stringBuilder.ToString();
		}
		return "stage";
	}

	private static uint CalculateValue9(ParentModel parentModel)
	{
		string text = (string)parentModel;
		if (string.IsNullOrWhiteSpace(text))
		{
			return 0u;
		}
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			text = text.Substring(2);
		}
		if (ulong.TryParse(text, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var result))
		{
			return (uint)result;
		}
		return 0u;
	}

	private void ApplyJObject5(JObject jObject, bool flag)
	{
		if (!_isEnabled3 && !_isEnabled4)
		{
			try
			{
				ApplyStreamWriter(_writer, JsonConvert.FormatText13(jObject, (JsonSerializerResult3)0), TimeSpanHelper.GetTimeSpan());
				return;
			}
			catch (Exception ex) when (((ex is IOException || ex is ObjectDisposedException || ex is InvalidOperationException || ex is TimeoutException) ? 1 : 0) != 0)
			{
				_isEnabled4 = true;
				_exceptionHandler?.RunActionString("[StresserX] command pipe unavailable", ex);
				if (flag)
				{
					throw new CustomBoosterXException("Writing to the StresserX worker failed: " + ex.Message, ex);
				}
				return;
			}
		}
		if (flag)
		{
			throw new ObjectDisposedException("StresserXWorkerSession");
		}
	}

	internal static void ApplyStreamWriter(StreamWriter writer, string text, TimeSpan timeout)
	{
		if (!IsValidTask(Task.Run(delegate
		{
			lock (writer)
			{
				writer.Write(text + "\n");
				writer.Flush();
			}
		}), timeout))
		{
			throw new TimeoutException("StresserX did not consume its command pipe within the deadline.");
		}
	}

	private static bool IsValidTask(Task task, TimeSpan timeout)
	{
		task.ContinueWith(delegate(Task task19)
		{
			_ = task19.Exception;
		}, CancellationToken.None, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously, TaskScheduler.Default);
		if (Task.WhenAny(task, Task.Delay(timeout)).GetAwaiter().GetResult() != task)
		{
			return false;
		}
		task.GetAwaiter().GetResult();
		return true;
	}

	private void RunAction5()
	{
		try
		{
			if (!IsValidTask(Task.Run((Action)CleanupResources), TimeSpanHelper.GetTimeSpan()))
			{
				_exceptionHandler.SetIpc("[StresserX] command pipe close timed out; owned process cleanup continues.");
			}
		}
		catch (Exception ex)
		{
			_exceptionHandler.SetIpc("[StresserX] command pipe close failed: " + ex.GetType().Name);
		}
	}

	private static Process LaunchProcess(string value, string text, string text2)
	{
		ProcessStartInfo processStartInfo = new ProcessStartInfo
		{
			FileName = value,
			Arguments = "--worker",
			WorkingDirectory = (text ?? Path.GetDirectoryName(value)),
			UseShellExecute = false,
			CreateNoWindow = true,
			RedirectStandardInput = true,
			RedirectStandardOutput = true,
			RedirectStandardError = true,
			StandardOutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false),
			StandardErrorEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)
		};
		processStartInfo.EnvironmentVariables.Remove("STRESSERX_SELF_TEST_FAULT");
		try
		{
			return Process.Start(processStartInfo) ?? throw new CustomBoosterXException6("Process.Start returned no process for " + value + ".");
		}
		catch (Exception ex) when (((ex is Win32Exception || ex is InvalidOperationException || ex is FileNotFoundException) ? 1 : 0) != 0)
		{
			throw new CustomBoosterXException6("The StresserX worker could not be launched: " + ex.Message, ex);
		}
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
			_cts.Cancel();
		}
		catch (Exception)
		{
		}
		try
		{
			_thread.Join(TimeSpan.FromSeconds(1.0));
		}
		catch (Exception)
		{
		}
		try
		{
			_cts.Dispose();
		}
		catch (Exception)
		{
		}
		try
		{
			_jobObjectGuard?.Dispose();
		}
		catch (Exception)
		{
		}
		try
		{
			if (!_process.HasExited)
			{
				_process.Kill();
			}
		}
		catch (Exception)
		{
		}
		RunAction5();
		try
		{
			_process?.Dispose();
		}
		catch (Exception)
		{
		}
		Interlocked.Exchange(ref _disposable, null)?.Dispose();
	}

	void IDisposable.Dispose()
	{

		this.Dispose();
	}

	private void RunAction6()
	{
		RunAction3();
	}

	private void RunAction7()
	{
		RunAction4();
	}

	private void CleanupResources()
	{
		lock (_writer)
		{
			_writer.Dispose();
		}
	}
}
