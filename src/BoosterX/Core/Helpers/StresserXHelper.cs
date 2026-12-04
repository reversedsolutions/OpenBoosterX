using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using BoosterX.Internal.Json;
using BoosterX.Modules.AppFeatures.Modules.AmdPboTuner;
using BoosterX.Modules.AppFeatures.Modules.StresserX;
using BoosterX.Modules.Common.Utils.Hardware;
using BoosterX.UI;

namespace BoosterX.Core;

internal static class StresserXHelper
{
	[CompilerGenerated]
	internal sealed class ClosureScope_1_0
	{
		public string text;

		public long length;

		public int count;

		public CancellationTokenSource cts;

		public Exception exception;

		public CancellationTokenSource cts2;

		public LocalClosure2 localClosure2;

		internal bool IsValidParentModel(ParentModel parentModel6)
		{
			return (string)parentModel6["name"] == text;
		}

		internal async Task CancelOperationAsync()
		{
			try
			{
				using CpuSetTopologyService cpuSetTopologyService = CpuSetTopologyService.Create(localClosure2._value);
				if (!cpuSetTopologyService.Validate())
				{
					throw new InvalidOperationException("PresentationTelemetry:" + cpuSetTopologyService.GetText());
				}
				while (!cts.IsCancellationRequested)
				{
					long timestamp = Stopwatch.GetTimestamp();
					IReadOnlyDictionary<int, DateTimeManager5> readOnlyDictionary = cpuSetTopologyService.ResolveReadOnlyDictionary(localClosure2._value);
					length += Stopwatch.GetTimestamp() - timestamp;
					if (count++ > 0 && (readOnlyDictionary.Count != localClosure2._value.GetReadOnlyList().Count || readOnlyDictionary.Values.Any((DateTimeManager5 dateTimeManage22) => !IsValidDateTimeManager5(dateTimeManage22))))
					{
						throw new InvalidOperationException("PresentationTelemetryIncomplete");
					}
					await Task.Delay(1000, cts.Token).ConfigureAwait(continueOnCapturedContext: false);
				}
			}
			catch (OperationCanceledException) when (cts.IsCancellationRequested)
			{
			}
			catch (Exception ex2)
			{
				exception = ex2;
				cts2.Cancel();
			}
		}
	}

	[CompilerGenerated]
	internal sealed class LocalClosure
	{
		public object State;

		public StreamWriter Writer;

		public string Text;

		public long Length;

		public int Count;

		public JObject JObject;

		public Int64Handler Int64Handler;

		public bool IsEnabled;

		public CancellationToken CancellationToken;

		public ExceptionHandler ExceptionHandler;

		public IProgress<string> Progress;

		public Action Callback;

		internal void SerializeJson(object value11)
		{
			lock (State)
			{
				long timestamp = Stopwatch.GetTimestamp();
				try
				{
					Writer.WriteLine(JsonConvert.SerializeObject2(new
					{
						run_id = Text,
						utc = DateTime.UtcNow,
						evidence = value11
					}));
				}
				finally
				{
					Length += Stopwatch.GetTimestamp() - timestamp;
					Count++;
				}
			}
		}

		internal void RunAction(string value12)
		{
			SerializeJson(new
			{
				type = "worker",
				message = value12
			});
			AppLogger.InfoInternal(value12);
		}

		internal void RunActionString(string value13, Exception exception13P1)
		{
			SerializeJson(new
			{
				type = "error",
				message = value13,
				error = exception13P1?.ToString()
			});
		}

		internal void RunAction2(string value14)
		{
			SerializeJson(new
			{
				type = "worker_detail",
				message = value14
			});
			if (value14.StartsWith("[StresserX] ipc=", StringComparison.Ordinal))
			{
				JObject jObject = JObject.CreateString(value14.Substring(16));
				if ((string)jObject["type"] == "ready")
				{
					JObject = jObject["capabilities"] as JObject;
				}
			}
		}

		internal void RunAction3(string value15, Int64Handler.SubEntry subEntry15P1)
		{
			if (Int64Handler != null)
			{
				Int64Handler.SubEntry subEntry = Int64Handler.GetSubEntry();
				SerializeJson(new
				{
					type = "producer_timing",
					phase = value15,
					completed_refreshes = subEntry.GetNumber() - (subEntry15P1?.GetNumber() ?? 0L),
					all_hardware_refreshes = subEntry.GetNumber2() - (subEntry15P1?.GetNumber2() ?? 0L),
					cpu_only_refreshes = subEntry.GetNumber3() - (subEntry15P1?.GetNumber3() ?? 0L),
					hardware_update_ms = subEntry.GetAmount() - (subEntry15P1?.GetAmount() ?? 0.0),
					snapshot_publication_ms = subEntry.GetAmount2() - (subEntry15P1?.GetAmount2() ?? 0.0),
					notification_and_first_log_ms = subEntry.GetAmount3() - (subEntry15P1?.GetAmount3() ?? 0.0),
					scope = "Refreshes completed inside wrapper; includes partial telemetry, excludes failed/in-flight refreshes, startup, waits, timing recorder and async UI rendering"
				});
			}
		}

		internal async Task UpdateAsync(string value16)
		{
			for (int i = 0; i < 4; i++)
			{
				DateTimeManager4 dateTimeManager = await LibreHardwareService.ResolveDateTimeManager4Async(LibreHardwareService.GetDateTimeManager4, delegate
				{
					if (!LibreHardwareService.Validate())
					{
						IsEnabled = true;
					}
					if (IsEnabled)
					{
						LibreHardwareService.RunAction3(500);
					}
				}, TimeSpanManager._duration, TimeSpan.FromSeconds(20.0), CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				SerializeJson(new
				{
					type = "observation",
					phase = value16,
					producer_scope = LibreHardwareService.GetPrimaryMode().ToString(),
					gpu_telemetry_present = (dateTimeManager.GetNullable6().HasValue || dateTimeManager.GetNullable7().HasValue || dateTimeManager.GetNullable8().HasValue || dateTimeManager.GetNullable9().HasValue),
					sample = WorkerStopTimeoutService.ResolveDateTimeManager2DateTimeManager4(dateTimeManager, DateTime.UtcNow)
				});
				if (dateTimeManager.GetNullable2() >= 80f)
				{
					throw new InvalidOperationException("ThermalPreflightStop");
				}
			}
		}

		internal void RunAction4()
		{
			if (!LibreHardwareService.Validate())
			{
				IsEnabled = true;
			}
			if (IsEnabled)
			{
				LibreHardwareService.RunAction3(500);
			}
		}
	}

	[CompilerGenerated]
	internal sealed class LocalClosure2
	{
		public XmlService3 XmlService3;

		public BaselineModel BaselineModel;

		public NormalizedCoreIndexModelManager _value;

		public KindModel7 KindModel7;

		public BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel NameModel;

		public LocalClosure LocalClosure;

		internal async Task<bool> CancelOperationAsync(string value26, string text26P1, int count226P2, bool flag326P3, bool flag426P4, bool flag526P5)
		{
			ClosureScope_1_0 closure0 = new ClosureScope_1_0
			{
				localClosure2 = this,
				text = value26
			};
			LocalClosure.CancellationToken.ThrowIfCancellationRequested();
			ParentModel parentModel7 = (LocalClosure.JObject?["kernels"] as JArray)?.FirstOrDefault((ParentModel parentModel6) => (string)parentModel6["name"] == closure0.text);
			if (parentModel7 == null || (bool?)parentModel7["supported"] != false)
			{
				if (XmlService3.ResolveEventIdModel(BaselineModel.Baseline, DateTime.UtcNow, _value).Count > 0)
				{
					throw new InvalidOperationException("NewWheaBeforeStage");
				}
				CoreController31 coreController = new CoreController31(closure0.text, closure0.text.Contains("avx2") ? "avx2" : (flag326P3 ? "mixed" : "sse2"), text26P1);
				closure0.cts2 = CancellationTokenSource.CreateLinkedTokenSource(LocalClosure.CancellationToken);
				try
				{
					if (flag426P4)
					{
						closure0.cts2.CancelAfter(TimeSpan.FromSeconds(2.0));
					}
					long num;
					int num2;
					lock (LocalClosure.State)
					{
						num = LocalClosure.Length;
						num2 = LocalClosure.Count;
					}
					Int64Handler.SubEntry subEntry15P = LocalClosure.Int64Handler?.GetSubEntry();
					closure0.cts = CancellationTokenSource.CreateLinkedTokenSource(closure0.cts2.Token);
					try
					{
						closure0.count = 0;
						closure0.length = 0L;
						closure0.exception = null;
						Task task = (flag526P5 ? Task.Run(async delegate
						{
							try
							{
								using CpuSetTopologyService cpuSetTopologyService = CpuSetTopologyService.Create(closure0.localClosure2._value);
								if (!cpuSetTopologyService.Validate())
								{
									throw new InvalidOperationException("PresentationTelemetry:" + cpuSetTopologyService.GetText());
								}
								while (!closure0.cts.IsCancellationRequested)
								{
									long timestamp2 = Stopwatch.GetTimestamp();
									IReadOnlyDictionary<int, DateTimeManager5> readOnlyDictionary = cpuSetTopologyService.ResolveReadOnlyDictionary(closure0.localClosure2._value);
									closure0.length += Stopwatch.GetTimestamp() - timestamp2;
									if (closure0.count++ > 0 && (readOnlyDictionary.Count != closure0.localClosure2._value.GetReadOnlyList().Count || readOnlyDictionary.Values.Any((DateTimeManager5 dateTimeManage22) => !IsValidDateTimeManager5(dateTimeManage22))))
									{
										throw new InvalidOperationException("PresentationTelemetryIncomplete");
									}
									await Task.Delay(1000, closure0.cts.Token).ConfigureAwait(continueOnCapturedContext: false);
								}
							}
							catch (OperationCanceledException) when (closure0.cts.IsCancellationRequested)
							{
							}
							catch (Exception exception)
							{
								closure0.exception = exception;
								closure0.cts2.Cancel();
							}
						}) : Task.CompletedTask);
						PassedModeManager passedModeManager;
						try
						{
							passedModeManager = await ResolvePassedModeManagerAsync(_value, flag326P3 ? KindModel7.GetInstance2() : KindModel7, (text26P1 == "burst") ? IntegerMode.Burst : ((text26P1 == "idle_wake") ? IntegerMode.IdleWake : IntegerMode.CalculationVerified), TimeSpan.FromSeconds(count226P2), closure0.cts2.Token, NameModel, LocalClosure.ExceptionHandler, coreController, LocalClosure.Text, delegate(object value11)
							{
								lock (LocalClosure.State)
								{
									long timestamp = Stopwatch.GetTimestamp();
									try
									{
										LocalClosure.Writer.WriteLine(JsonConvert.SerializeObject2(new
										{
											run_id = LocalClosure.Text,
											utc = DateTime.UtcNow,
											evidence = value11
										}));
									}
									finally
									{
										LocalClosure.Length += Stopwatch.GetTimestamp() - timestamp;
										LocalClosure.Count++;
									}
								}
							}, flag10: true).ConfigureAwait(continueOnCapturedContext: false);
						}
						finally
						{
							closure0.cts.Cancel();
							await task.ConfigureAwait(continueOnCapturedContext: false);
							LocalClosure.RunAction3("stage:" + closure0.text + ":" + text26P1, subEntry15P);
						}
						if (closure0.exception != null)
						{
							throw new InvalidOperationException("PresentationSamplerFailed", closure0.exception);
						}
						lock (LocalClosure.State)
						{
							num = LocalClosure.Length - num;
							num2 = LocalClosure.Count - num2;
						}
						LocalClosure.SerializeJson(new
						{
							type = "stage",
							kernel = closure0.text,
							mode = text26P1,
							cancel = flag426P4,
							Accepted = passedModeManager.GetFlag(),
							EngineStatus = passedModeManager.GetNullable().ToString(),
							presentation = flag526P5,
							presentation_reads = closure0.count,
							presentation_read_ms = (double)closure0.length * 1000.0 / (double)Stopwatch.Frequency,
							record_count = num2,
							serialize_write_flush_ms = (double)num * 1000.0 / (double)Stopwatch.Frequency,
							host_reason = (passedModeManager.GetText4() ?? (flag426P4 ? "ExplicitCancel" : "NativeCompleted")),
							Failure = passedModeManager.GetText4(),
							BlockReason = passedModeManager.GetText(),
							VerifiedBlocks = passedModeManager.GetNumber2(),
							Threads = passedModeManager.GetNumber(),
							Telemetry = passedModeManager.GetExpectedSamplesModel(),
							WheaEvents = passedModeManager.GetNumber5(),
							TransitionCount = passedModeManager.GetNumber6()
						});
						LocalClosure.Progress?.Report(closure0.text + ": " + (passedModeManager.GetText4() ?? passedModeManager.GetText() ?? passedModeManager.GetNullable().ToString()));
						if (passedModeManager.GetNumber5() <= 0 && passedModeManager.GetNumber4() <= 0)
						{
							int result;
							if (passedModeManager.GetNullable() == (PassedMode2?)(flag426P4 ? 6 : 0) && passedModeManager.GetNumber2() > 0L)
							{
								ExpectedSamplesModel expectedSamplesModel = passedModeManager.GetExpectedSamplesModel();
								result = ((expectedSamplesModel != null && expectedSamplesModel.TargetActivitySamples > 0) ? 1 : 0);
							}
							else
							{
								result = 0;
							}
							return (byte)result != 0;
						}
						return false;
					}
					finally
					{
						if (closure0.cts != null)
						{
							((IDisposable)closure0.cts).Dispose();
						}
					}
				}
				finally
				{
					if (closure0.cts2 != null)
					{
						((IDisposable)closure0.cts2).Dispose();
					}
				}
			}
			LocalClosure.SerializeJson(new
			{
				type = "unsupported",
				kernel = closure0.text,
				status = "Unsupported"
			});
			return true;
		}
	}

	internal static readonly TimeSpan _duration = TimeSpan.FromSeconds(30.0);

	internal static Task<bool> ValidateAsync(string value, CancellationToken cancellationToken, IProgress<string> progress, bool flag3, bool flag4)
	{
		return EnsureDirectoryAsync(value, cancellationToken, progress, flag3, flag4, flag5: false, flag6: false);
	}

	internal static Task<bool> ValidateAsyncString(string value, CancellationToken cancellationToken)
	{
		return EnsureDirectoryAsync(value, cancellationToken, null, flag3: false, flag4: false, flag5: true, flag6: false);
	}

	internal static Task<bool> ValidateAsync2(string value, CancellationToken cancellationToken)
	{
		return EnsureDirectoryAsync(value, cancellationToken, null, flag3: false, flag4: false, flag5: false, flag6: true);
	}

	private static async Task<bool> EnsureDirectoryAsync(string value, CancellationToken cancellationToken, IProgress<string> progress, bool flag3, bool flag4, bool flag5, bool flag6)
	{
		LocalClosure closure0 = new LocalClosure();
		closure0.Progress = progress;
		using CancellationTokenSource cancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
		cancellationTokenSource.CancelAfter(TimeSpan.FromMinutes(5.0));
		closure0.CancellationToken = cancellationTokenSource.Token;
		closure0.Text = Guid.NewGuid().ToString("N");
		Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(value)));
		closure0.Writer = new StreamWriter(new FileStream(value, System.IO.FileMode.CreateNew, FileAccess.Write, FileShare.Read));
		try
		{
			closure0.Writer.AutoFlush = true;
			closure0.State = new object();
			closure0.Length = 0L;
			closure0.Count = 0;
			closure0.JObject = null;
			closure0.ExceptionHandler = new ExceptionHandler(delegate(string value12)
			{
				closure0.SerializeJson(new
				{
					type = "worker",
					message = value12
				});
				AppLogger.InfoInternal(value12);
			}, delegate(string value13, Exception exception13P1)
			{
				closure0.SerializeJson(new
				{
					type = "error",
					message = value13,
					error = exception13P1?.ToString()
				});
			}, delegate(string value14)
			{
				closure0.SerializeJson(new
				{
					type = "worker_detail",
					message = value14
				});
				if (value14.StartsWith("[StresserX] ipc=", StringComparison.Ordinal))
				{
					JObject jObject = JObject.CreateString(value14.Substring(16));
					if ((string)jObject["type"] == "ready")
					{
						closure0.JObject = jObject["capabilities"] as JObject;
					}
				}
			});
			closure0.IsEnabled = !LibreHardwareService.Validate();
			using IDisposable disposable = AmdOperationHelper.RunSynchronized("AmdStresserXDiagnostic", null);
			if (disposable != null)
			{
				Int64Handler int64Handler = LibreHardwareService.GetInt64Handler();
				closure0.Int64Handler = (flag6 ? new Int64Handler() : null);
				if (closure0.Int64Handler != null)
				{
					LibreHardwareService.ApplyInt64Handler(closure0.Int64Handler);
				}
				try
				{
					LocalClosure2 localClosure = new LocalClosure2();
					localClosure.LocalClosure = closure0;
					Assembly assembly = typeof(StresserXHelper).Assembly;
					localClosure.LocalClosure.SerializeJson(new
					{
						type = "identity",
						client_version = assembly.GetName().Version.ToString(),
						cpu = CpuPerformanceStackHelper4.GetErrorModel2(),
						client_path = assembly.Location,
						client_sha256 = CryptoHelper9.FormatText(assembly.Location),
						boot = AmdCpuStabilityHelper.QueryWmi(),
						baseline = "CurrentBootNotStock",
						tuning_setter_attempts = 0,
						temperature_limit_celsius = 80,
						active_budget_seconds = 120
					});
					localClosure.NameModel = BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel.Create(new BoosterX.Modules.AppFeatures.Modules.StresserX.StresserXService2(new BoosterX.Modules.AppFeatures.Modules.AmdPboTuner.StresserXService2(null, null, null, flag3: false), null, null, localClosure.LocalClosure.ExceptionHandler));
					DevelopmentUnsignedService developmentUnsignedService = localClosure.NameModel.GetDevelopmentUnsignedService();
					localClosure.LocalClosure.SerializeJson(new
					{
						type = "package",
						StatusToken = developmentUnsignedService.GetPayload(),
						PackageSource = developmentUnsignedService.GetText4(),
						ExecutablePath = developmentUnsignedService.GetText(),
						Sha256 = developmentUnsignedService.GetSha256(),
						EmbeddedSha256 = developmentUnsignedService.GetText5(),
						ExtractedSha256 = developmentUnsignedService.GetText6(),
						WorkerVersion = developmentUnsignedService.GetText3(),
						KernelSet = developmentUnsignedService.GetKernelSet(),
						Reason = developmentUnsignedService.GetReason()
					});
					if (!developmentUnsignedService.Validate())
					{
						localClosure.LocalClosure.Progress?.Report(developmentUnsignedService.GetReason());
						return false;
					}
					localClosure._value = await Task.Run((Func<NormalizedCoreIndexModelManager>)AmdTopologyHelper.GetNormalizedCoreIndexModelManager, localClosure.LocalClosure.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					localClosure.LocalClosure.SerializeJson(new
					{
						type = "topology",
						topology = localClosure._value
					});
					localClosure.XmlService3 = new XmlService3();
					localClosure.BaselineModel = localClosure.XmlService3.GetBaselineModel();
					localClosure.LocalClosure.SerializeJson(new
					{
						type = "whea_baseline",
						baseline = localClosure.BaselineModel
					});
					if (!localClosure.BaselineModel.Validate())
					{
						localClosure.LocalClosure.Progress?.Report(localClosure.BaselineModel.GetText());
						return false;
					}
					await localClosure.LocalClosure.UpdateAsync("before").ConfigureAwait(continueOnCapturedContext: false);
					localClosure.KindModel7 = KindModel7.Create(localClosure._value.GetReadOnlyList().First().NormalizedCoreIndex, (ThreadMode)0);
					using (CpuSetTopologyService cpuSetTopologyService = CpuSetTopologyService.Create(null))
					{
						if (!cpuSetTopologyService.Validate())
						{
							throw new InvalidOperationException("TargetTelemetry:" + cpuSetTopologyService.GetText());
						}
						GroupModel groupModel = AmdTopologyHelper.ResolveGroupModel(localClosure._value, localClosure.KindModel7).First();
						cpuSetTopologyService.ResolveDateTimeManager5(groupModel);
						await Task.Delay(500, localClosure.LocalClosure.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
						DateTimeManager5 dateTimeManager = cpuSetTopologyService.ResolveDateTimeManager5(groupModel);
						localClosure.LocalClosure.SerializeJson(new
						{
							type = "target_preflight",
							processor = groupModel,
							sample = dateTimeManager
						});
						if (!IsValidDateTimeManager5(dateTimeManager))
						{
							throw new InvalidOperationException("TargetTelemetry:" + dateTimeManager.GetText7());
						}
					}
					string[] array = new string[7] { "integer.a", "integer.b", "fp32.sse2", "fp64.sse2", "fma32.avx2", "fma64.avx2", "highboost.sse2" };
					if (!flag3)
					{
						string[] array2;
						if (flag5)
						{
							localClosure.LocalClosure.SerializeJson(new
							{
								type = "impact_contract",
								order = "ABBA",
								stages = 8,
								maximum_stage_seconds = 52,
								presentation_period_ms = 1000,
								note = "Incremental physical snapshots; safety producer stays enabled; no WPF rendering or CO comparison"
							});
							array2 = new string[2] { "continuous", "idle_wake" };
							foreach (string text in array2)
							{
								bool[] array3 = new bool[4] { false, true, true, false };
								foreach (bool flag526P in array3)
								{
									if (!(await localClosure.CancelOperationAsync("integer.a", text, (text == "continuous") ? 5 : 8, flag326P3: false, flag426P4: false, flag526P).ConfigureAwait(continueOnCapturedContext: false)))
									{
										return false;
									}
								}
							}
							await localClosure.LocalClosure.UpdateAsync("after-impact").ConfigureAwait(continueOnCapturedContext: false);
							IReadOnlyList<EventIdModel> readOnlyList = localClosure.XmlService3.ResolveEventIdModel(localClosure.BaselineModel.Baseline, DateTime.UtcNow, localClosure._value);
							localClosure.LocalClosure.SerializeJson(new
							{
								type = "impact_complete",
								newWhea = readOnlyList,
								tuning_setter_attempts = 0
							});
							return readOnlyList.Count == 0;
						}
						if (flag6)
						{
							localClosure.LocalClosure.SerializeJson(new
							{
								type = "producer_timing_contract",
								stages = 2,
								maximum_stage_seconds = 13,
								producer_period_ms = LibreHardwareService.CalculateValue(),
								producer_scope = LibreHardwareService.GetPrimaryMode().ToString(),
								note = "CPU-only if owned; broader borrowed producer retained; no presentation reader, WPF rendering or CO comparison"
							});
							if (!(await localClosure.CancelOperationAsync("integer.a", "continuous", 5, flag326P3: false, flag426P4: false, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
							{
								return false;
							}
							if (!(await localClosure.CancelOperationAsync("integer.a", "idle_wake", 8, flag326P3: false, flag426P4: false, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
							{
								return false;
							}
							await localClosure.LocalClosure.UpdateAsync("after-producer-timing").ConfigureAwait(continueOnCapturedContext: false);
							if (localClosure.LocalClosure.IsEnabled)
							{
								LibreHardwareService.CancelOperation2();
								await localClosure.LocalClosure.UpdateAsync("producer-restart").ConfigureAwait(continueOnCapturedContext: false);
							}
							IReadOnlyList<EventIdModel> readOnlyList2 = localClosure.XmlService3.ResolveEventIdModel(localClosure.BaselineModel.Baseline, DateTime.UtcNow, localClosure._value);
							localClosure.LocalClosure.SerializeJson(new
							{
								type = "producer_timing_complete",
								newWhea = readOnlyList2,
								tuning_setter_attempts = 0
							});
							return readOnlyList2.Count == 0;
						}
						array2 = array;
						foreach (string value15 in array2)
						{
							if (!(await localClosure.CancelOperationAsync(value15, "continuous", 5, flag326P3: false, flag426P4: false, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
							{
								return false;
							}
						}
						if (!(await localClosure.CancelOperationAsync("fp32.sse2", "burst", 10, flag326P3: false, flag426P4: false, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
						{
							return false;
						}
						if (!(await localClosure.CancelOperationAsync("integer.a", "idle_wake", 10, flag326P3: false, flag426P4: false, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
						{
							return false;
						}
						if (!(await localClosure.CancelOperationAsync("mixed.wholecpu", "continuous", 15, flag326P3: true, flag426P4: false, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
						{
							return false;
						}
						if (!(await localClosure.CancelOperationAsync("integer.a", "continuous", 5, flag326P3: false, flag426P4: true, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
						{
							return false;
						}
						if (!(await localClosure.CancelOperationAsync("integer.a", "continuous", 3, flag326P3: false, flag426P4: false, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false)))
						{
							return false;
						}
						await localClosure.LocalClosure.UpdateAsync("after").ConfigureAwait(continueOnCapturedContext: false);
						IReadOnlyList<EventIdModel> readOnlyList3 = localClosure.XmlService3.ResolveEventIdModel(localClosure.BaselineModel.Baseline, DateTime.UtcNow, localClosure._value);
						localClosure.LocalClosure.SerializeJson(new
						{
							type = "complete",
							newWhea = readOnlyList3,
							tuning_setter_attempts = 0
						});
						return readOnlyList3.Count == 0;
					}
					bool flag7 = await localClosure.CancelOperationAsync("integer.a", "continuous", 3, flag326P3: false, flag4, flag526P5: false).ConfigureAwait(continueOnCapturedContext: false);
					await localClosure.LocalClosure.UpdateAsync("after-software-fix").ConfigureAwait(continueOnCapturedContext: false);
					if (localClosure.LocalClosure.IsEnabled)
					{
						LibreHardwareService.CancelOperation2();
						await localClosure.LocalClosure.UpdateAsync("producer-restart").ConfigureAwait(continueOnCapturedContext: false);
					}
					localClosure.LocalClosure.SerializeJson(new
					{
						type = "smoke_complete",
						passed = flag7,
						tuning_setter_attempts = 0
					});
					return flag7;
				}
				catch (Exception ex)
				{
					closure0.Progress?.Report(ex.Message);
					closure0.SerializeJson(new
					{
						type = "stopped",
						reason = ex.ToString(),
						tuning_setter_attempts = 0
					});
					return false;
				}
				finally
				{
					if (closure0.IsEnabled)
					{
						LibreHardwareService.CancelOperation2();
					}
					if (closure0.Int64Handler != null)
					{
						LibreHardwareService.ApplyInt64Handler(int64Handler);
						closure0.RunAction3("plan_cleanup", null);
					}
					closure0.SerializeJson(new
					{
						type = "plan_cleanup",
						ownsProducer = closure0.IsEnabled,
						tuning_setter_attempts = 0
					});
					lock (closure0.State)
					{
						closure0.SerializeJson(new
						{
							type = "record_timing",
							count = closure0.Count,
							serialize_write_flush_ms = (double)closure0.Length * 1000.0 / (double)Stopwatch.Frequency,
							excludes = "lock_wait, Logger.InfoAlways, this_summary"
						});
					}
				}
			}
			closure0.SerializeJson(new
			{
				type = "blocked",
				reason = "AnotherAmdOperationIsRunning"
			});
			return false;
		}
		finally
		{
			if (closure0.Writer != null)
			{
				((IDisposable)closure0.Writer).Dispose();
			}
		}
	}

	internal static bool IsValidDateTimeManager5(DateTimeManager5 dateTimeManager5)
	{
		float? num = dateTimeManager5?.GetNullable();
		if (num.HasValue)
		{
			float valueOrDefault = num.GetValueOrDefault();
			if (valueOrDefault >= 0f && !float.IsNaN(valueOrDefault) && !float.IsInfinity(valueOrDefault))
			{
				return string.IsNullOrEmpty(dateTimeManager5.GetText7());
			}
		}
		return false;
	}

	internal static async Task<PassedModeManager> ResolvePassedModeManagerAsync(NormalizedCoreIndexModelManager input, KindModel7 kindModel7, IntegerMode integerMode, TimeSpan timeout, CancellationToken cancellationToken, BoosterX.Modules.AppFeatures.Modules.StresserX.NameModel nameModel, ExceptionHandler exceptionHandler, CoreController31 coreController31, string text8, Action<object> callback, bool flag10)
	{
		exceptionHandler = exceptionHandler ?? ExceptionHandler._exceptionHandler;
		if (nameModel == null)
		{
			nameModel = NameModelHelper.GetNameModel();
		}
		if (input == null)
		{
			return ResolvePassedModeManager("TopologyUnavailable", null);
		}
		if (kindModel7 == null)
		{
			return ResolvePassedModeManager("TargetUnavailable", null);
		}
		DevelopmentUnsignedService developmentUnsignedService = nameModel.GetDevelopmentUnsignedService();
		if (developmentUnsignedService != null && developmentUnsignedService.Validate())
		{
			TimeSpan timeSpan = ((timeout <= TimeSpan.Zero) ? TimeSpan.FromSeconds(5.0) : ((timeout > _duration) ? _duration : timeout));
			using IDisposable disposable = (flag10 ? null : AmdOperationHelper.RunSynchronized("AmdStresserXDiagnostic", null));
			if (!flag10 && disposable == null)
			{
				return ResolvePassedModeManager("AnotherAmdOperationIsRunning", developmentUnsignedService);
			}
			IReadOnlyList<GroupModel> list;
			try
			{
				list = AmdTopologyHelper.ResolveGroupModel(input, kindModel7);
			}
			catch (Exception ex)
			{
				return ResolvePassedModeManager("TargetResolutionFailed:" + ex.GetType().Name, developmentUnsignedService);
			}
			if (list.Count == 0)
			{
				return ResolvePassedModeManager("TargetResolvedToNoProcessors", developmentUnsignedService);
			}
			TimeSpanManager timeSpanManager = new TimeSpanManager();
			timeSpanManager.SetText("StresserXDiagnostic-" + Guid.NewGuid().ToString("N"));
			timeSpanManager.SetIntegerMode(integerMode);
			timeSpanManager.SetTimeSpan(timeSpan);
			timeSpanManager.SetTimeSpan2(TimeSpan.FromMilliseconds(500.0));
			timeSpanManager.SetSingle2(80f);
			timeSpanManager.SetSingle(78f);
			timeSpanManager.SetCoreController31(coreController31);
			timeSpanManager.SetTextString(text8);
			timeSpanManager.SetTimeSpan4((coreController31 == null) ? null : new TimeSpan?(timeSpan));
			timeSpanManager.SetTimeSpan5(TimeSpan.FromMilliseconds(250.0));
			timeSpanManager.SetTimeSpan6(TimeSpan.FromMilliseconds(250.0));
			timeSpanManager.SetTimeSpan7(TimeSpan.FromMilliseconds(750.0));
			TimeSpanManager timeSpanManager2 = timeSpanManager;
			CoreController31 coreController32 = coreController31 ?? TimeSpanHelper.ResolveCoreController31(integerMode, flag: true);
			string text9 = BoosterX.Modules.AppFeatures.Modules.StresserX.StresserXService2.BuildText(developmentUnsignedService, coreController32, list, null);
			Stopwatch stopwatch = Stopwatch.StartNew();
			AppLogger.InfoInternal("[StresserX] diagnostic starting; hardware_writes=0; co_writes=0; payload=" + developmentUnsignedService.GetPayload() + "; worker_version=" + developmentUnsignedService.GetText3() + "; kernel_set=" + developmentUnsignedService.GetKernelSet() + "; sha256=" + developmentUnsignedService.GetSha256() + "; path=" + developmentUnsignedService.GetText() + "; kernel=" + coreController32.GetText() + "; isa=" + coreController32.GetText2() + "; mode=" + coreController32.GetText3() + "; targets=" + list.Count.ToString(CultureInfo.InvariantCulture) + "; duration_ms=" + timeSpan.TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture) + "; workload_signature=" + text9);
			long length = 0L;
			long length2 = 0L;
			int count = 0;
			int count2 = 0;
			WorkloadPerformanceModel workloadPerformanceModel;
			try
			{
				CpuSetTopologyService cpuSetTopologyService = CpuSetTopologyService.Create(null);
				try
				{
					if (callback != null)
					{
						if (!cpuSetTopologyService.Validate())
						{
							throw new InvalidOperationException("TargetTelemetry:" + cpuSetTopologyService.GetText());
						}
						foreach (GroupModel item in list)
						{
							cpuSetTopologyService.ResolveDateTimeManager5(item);
						}
						await Task.Delay(500, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					}
					WorkerStopTimeoutService workerStopTimeoutService = new WorkerStopTimeoutService(input, new XmlService3(), delegate
					{
						long num3 = ((callback == null) ? 0L : Stopwatch.GetTimestamp());
						DateTimeManager2 dateTimeManager3;
						try
						{
							dateTimeManager3 = WorkerStopTimeoutService.ResolveDateTimeManager2(TimeSpanManager._duration, null);
						}
						finally
						{
							if (callback != null)
							{
								length += Stopwatch.GetTimestamp() - num3;
								count++;
							}
						}
						callback?.Invoke(new
						{
							type = "aggregate",
							sample = dateTimeManager3
						});
						return dateTimeManager3;
					}, nameModel.GetFunc(), null, ActiveSessionService.GetInstance(), null, delegate(GroupModel groupModel30)
					{
						DateTimeManager5 dateTimeManager = null;
						IReadOnlyList<GroupModel> readOnlyList;
						if (callback != null)
						{
							readOnlyList = list;
						}
						else
						{
							IReadOnlyList<GroupModel> readOnlyList2 = new GroupModel[1] { groupModel30 };
							readOnlyList = readOnlyList2;
						}
						foreach (GroupModel item2 in readOnlyList)
						{
							long num = ((callback == null) ? 0L : Stopwatch.GetTimestamp());
							DateTimeManager5 dateTimeManager2;
							try
							{
								dateTimeManager2 = cpuSetTopologyService.ResolveDateTimeManager5(item2);
							}
							finally
							{
								if (callback != null)
								{
									length2 += Stopwatch.GetTimestamp() - num;
									int num2 = count2;
									count2 = num2 + 1;
								}
							}
							callback?.Invoke(new
							{
								type = "target",
								processor = item2,
								sample = dateTimeManager2
							});
							if (callback != null && !IsValidDateTimeManager5(dateTimeManager2))
							{
								throw new InvalidOperationException("TargetTelemetry:" + dateTimeManager2.GetText7());
							}
							if (dateTimeManager == null)
							{
								dateTimeManager = dateTimeManager2;
							}
						}
						return dateTimeManager;
					}, null, callback != null);
					workloadPerformanceModel = await workerStopTimeoutService.RunSynchronizedAsync(kindModel7, timeSpanManager2, cancellationToken, null).ConfigureAwait(continueOnCapturedContext: false);
					callback?.Invoke(new
					{
						type = "engine_timing",
						kernel = coreController32.GetText(),
						mode = coreController32.GetText3(),
						timing = workerStopTimeoutService.GetDoubleHandler4(),
						note = "wall time; poll excludes waits; WHEA overlaps poll; excludes startup/cleanup/background producer"
					});
				}
				finally
				{
					if (cpuSetTopologyService != null)
					{
						((IDisposable)cpuSetTopologyService).Dispose();
					}
				}
			}
			catch (Exception ex2)
			{
				stopwatch.Stop();
				exceptionHandler.RunActionString("[StresserX] diagnostic failed: " + ex2.GetType().Name + ": " + ex2.Message, ex2);
				PassedModeManager passedModeManager = new PassedModeManager();
				passedModeManager.SetFlag(enabled: true);
				passedModeManager.SetText3(ex2.GetType().Name + ": " + ex2.Message);
				passedModeManager.SetText2(ex2.GetType().Name);
				passedModeManager.SetText5(developmentUnsignedService.GetPayload());
				passedModeManager.SetText6(developmentUnsignedService.GetText3());
				passedModeManager.SetText7(developmentUnsignedService.GetKernelSet());
				passedModeManager.SetText8(developmentUnsignedService.GetText());
				passedModeManager.SetText9(developmentUnsignedService.GetSha256());
				passedModeManager.SetText10(coreController32.GetText());
				passedModeManager.SetText11(coreController32.GetText2());
				passedModeManager.SetText12(coreController32.GetText3());
				passedModeManager.SetNumber(list.Count);
				passedModeManager.SetText4(text9);
				passedModeManager.SetTimeSpan(stopwatch.Elapsed);
				return passedModeManager;
			}
			stopwatch.Stop();
			callback?.Invoke(new
			{
				type = "telemetry_timing",
				kernel = coreController32.GetText(),
				mode = coreController32.GetText3(),
				aggregate_reads = count,
				aggregate_read_ms = (double)length * 1000.0 / (double)Stopwatch.Frequency,
				target_reads = count2,
				target_read_ms = (double)length2 * 1000.0 / (double)Stopwatch.Frequency,
				excludes = "warmup, producer_background, evidence_sink, WHEA, engine_wait"
			});
			callback?.Invoke(new
			{
				type = "engine_result",
				engine_status = workloadPerformanceModel.Status.ToString(),
				host_reason = (workloadPerformanceModel.Failure ?? workloadPerformanceModel.Status.ToString()),
				result = workloadPerformanceModel
			});
			string text10 = FormatText(workloadPerformanceModel.Status);
			PassedModeManager passedModeManager2 = new PassedModeManager();
			passedModeManager2.SetFlag(enabled: true);
			passedModeManager2.SetGuid(workloadPerformanceModel.SessionId);
			passedModeManager2.SetPassedMode2(workloadPerformanceModel.Status);
			passedModeManager2.SetText3(workloadPerformanceModel.Failure);
			passedModeManager2.SetText2(text10);
			passedModeManager2.SetText5(developmentUnsignedService.GetPayload());
			passedModeManager2.SetText6(developmentUnsignedService.GetText3());
			passedModeManager2.SetText7(developmentUnsignedService.GetKernelSet());
			passedModeManager2.SetText8(developmentUnsignedService.GetText());
			passedModeManager2.SetText9(developmentUnsignedService.GetSha256());
			passedModeManager2.SetText10(coreController32.GetText());
			passedModeManager2.SetText11(coreController32.GetText2());
			passedModeManager2.SetText12(coreController32.GetText3());
			passedModeManager2.SetNumber(workloadPerformanceModel.WorkerCount);
			passedModeManager2.SetNumberInt64(workloadPerformanceModel.CalculationBlocksCompleted);
			passedModeManager2.SetNumberInt32(workloadPerformanceModel.CalculationErrorCount);
			passedModeManager2.SetTimeSpan(stopwatch.Elapsed);
			passedModeManager2.SetExpectedSamplesModel(workloadPerformanceModel.Telemetry);
			passedModeManager2.SetNumber3(workloadPerformanceModel.WheaEvents?.Count ?? 0);
			passedModeManager2.SetNumber4(workloadPerformanceModel.TransitionCount);
			passedModeManager2.SetNumber5(workloadPerformanceModel.LoadPhaseCount);
			passedModeManager2.SetNumber6(workloadPerformanceModel.IdlePhaseCount);
			passedModeManager2.SetText4(text9);
			PassedModeManager result = passedModeManager2;
			string[] obj = new string[27]
			{
				"[StresserX] diagnostic finished; session=",
				workloadPerformanceModel.SessionId.ToString(),
				"; engine_status=",
				workloadPerformanceModel.Status.ToString(),
				"; failure_category=",
				text10 ?? "-",
				"; reason=",
				workloadPerformanceModel.Failure ?? "-",
				"; verified=",
				workloadPerformanceModel.CalculationBlocksCompleted.ToString(CultureInfo.InvariantCulture),
				"; errors=",
				workloadPerformanceModel.CalculationErrorCount.ToString(CultureInfo.InvariantCulture),
				"; threads=",
				workloadPerformanceModel.WorkerCount.ToString(CultureInfo.InvariantCulture),
				"; transitions=",
				workloadPerformanceModel.TransitionCount.ToString(CultureInfo.InvariantCulture),
				"; load_phases=",
				workloadPerformanceModel.LoadPhaseCount.ToString(CultureInfo.InvariantCulture),
				"; idle_phases=",
				workloadPerformanceModel.IdlePhaseCount.ToString(CultureInfo.InvariantCulture),
				"; temp_max=",
				null,
				null,
				null,
				null,
				null,
				null
			};
			ExpectedSamplesModel telemetry = workloadPerformanceModel.Telemetry;
			object obj2;
			if (telemetry != null)
			{
				float? maximumTemperatureCelsius = telemetry.MaximumTemperatureCelsius;
				if (maximumTemperatureCelsius.HasValue)
				{
					obj2 = maximumTemperatureCelsius.GetValueOrDefault().ToString("F1", CultureInfo.InvariantCulture);
					if (obj2 != null)
					{
						goto IL_0c58;
					}
				}
			}
			obj2 = "-";
			goto IL_0c58;
			IL_0c58:
			obj[21] = (string)obj2;
			obj[22] = "; whea_new=";
			obj[23] = (workloadPerformanceModel.WheaEvents?.Count ?? 0).ToString(CultureInfo.InvariantCulture);
			obj[24] = "; elapsed_ms=";
			obj[25] = stopwatch.Elapsed.TotalMilliseconds.ToString("F0", CultureInfo.InvariantCulture);
			obj[26] = "; hardware_writes=0; co_writes=0";
			AppLogger.InfoInternal(string.Concat(obj));
			return result;
		}
		string text11 = nameModel.GetText() ?? "AmdWorkloadBackendUnavailable";
		ExceptionHandler exceptionHandler2 = exceptionHandler;
		object obj3;
		if (developmentUnsignedService != null)
		{
			obj3 = developmentUnsignedService.GetReason();
			if (obj3 != null)
			{
				goto IL_0ce9;
			}
		}
		obj3 = "no preflight result";
		goto IL_0ce9;
		IL_0ce9:
		exceptionHandler2.RunActionString("[StresserX] diagnostic refused: " + text11 + "; detail=" + (string)obj3, null);
		return ResolvePassedModeManager(text11, developmentUnsignedService);
	}

	private static string FormatText(PassedMode2 passedMode2)
	{
		return passedMode2 switch
		{
			PassedMode2.Passed => null, 
			PassedMode2.WheaError => "WheaError", 
			PassedMode2.WorkerFailure => "WorkerCrashed", 
			PassedMode2.WorkloadStoppedUnexpectedly => "NoProgress", 
			PassedMode2.ThermalAbort => "ThermalAbort", 
			PassedMode2.Cancelled => "Cancelled", 
			PassedMode2.TelemetryInsufficient => "TelemetryInsufficient", 
			PassedMode2.EvidenceInsufficient => "Unsupported", 
			PassedMode2.CalculationMismatch => "CalculationMismatch", 
			_ => passedMode2.ToString(), 
		};
	}

	private static PassedModeManager ResolvePassedModeManager(string value, DevelopmentUnsignedService developmentUnsignedService)
	{
		PassedModeManager passedModeManager = new PassedModeManager();
		passedModeManager.SetFlag(enabled: false);
		passedModeManager.SetText(value);
		passedModeManager.SetText5(developmentUnsignedService?.GetPayload());
		passedModeManager.SetText6(developmentUnsignedService?.GetText3());
		passedModeManager.SetText7(developmentUnsignedService?.GetKernelSet());
		passedModeManager.SetText8(developmentUnsignedService?.GetText());
		passedModeManager.SetText9(developmentUnsignedService?.GetSha256());
		return passedModeManager;
	}
}
