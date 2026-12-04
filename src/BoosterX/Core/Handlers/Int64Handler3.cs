using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using BoosterX.Internal.Json;
using BoosterX.UI;
using PcBenchmark.Policy;

namespace BoosterX.Core;

internal sealed class Int64Handler3
{
	private readonly string _name;

	private readonly string _text;

	private readonly string _text2;

	private readonly long _number;

	private Int64Handler3(string value, string text, string text2, long count3)
	{
		_text = value;
		_name = text;
		_text2 = text2;
		_number = count3;
	}

	internal string GetText()
	{
		return _text;
	}

	internal string GetText2()
	{
		return _text2;
	}

	internal long GetNumber()
	{
		return _number;
	}

	internal BenchmarkPolicyDocument GetBenchmarkPolicyDocument()
	{
		return JsonConvert.DeserializeObject<BenchmarkPolicyDocument>(_name);
	}

	internal string GetText3()
	{
		return "mp-" + FormatText(CreateBenchmarkMeasurementProfile("candidate")).ToLowerInvariant();
	}

	internal BenchmarkMeasurementProfile CreateBenchmarkMeasurementProfile(string value)
	{
		return GetBenchmarkPolicyDocument().Profiles.Single((BenchmarkMeasurementProfile input13) => input13.Kind == value);
	}

	internal static string SetDurationsMs(BenchmarkMeasurementProfile input)
	{
		return string.Join(",", input.DurationsMs.Select((int value5) => value5.ToString(CultureInfo.InvariantCulture)));
	}

	internal static string FormatText(BenchmarkMeasurementProfile input)
	{
		return FormatTextString("execution_profile_version=execution-profile-v1\nenabled_tests=cpu,gpu_geometry,gpu_shader,gpu_compute,combined,latency_baseline,latency_loaded\ndurations_ms=" + SetDurationsMs(input) + "\n");
	}

	internal static string FormatTextString(string value)
	{
		MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(value));
		try
		{
			return CryptoHelper9.ComputeHash(memoryStream);
		}
		finally
		{
			((IDisposable)memoryStream).Dispose();
		}
	}

	internal static Int64Handler3 Create(string value, Func<string, string, bool> selector)
	{
		object obj;
		if (value != null && Encoding.UTF8.GetByteCount(value) <= 65536)
		{
			JObject jObject2 = ResolveJObject(value);
			ApplyJObject(jObject2, new string[3] { "payloadJson", "sha256", "signature" });
			if (jObject2.GetNameModel4().Any((NameModel4 nameModel46) => nameModel46.Value.Type != BoosterX.UI.ObjectMode.String))
			{
				throw new InvalidDataException("Invalid envelope values.");
			}
			string text = jObject2.Compute<string>("payloadJson");
			string text2 = jObject2.Compute<string>("sha256");
			string arg = jObject2.Compute<string>("signature");
			if (text != null && !(text2 != FormatTextString(text)) && (selector ?? new Func<string, string, bool>(CryptoHelper8.Validate))(text, arg))
			{
				JObject jObject3 = ResolveJObject(text);
				ApplyJObject(jObject3, new string[5] { "format", "revision", "algorithm", "score", "profiles" });
				bool flag;
				if (flag = jObject3.Compute<string>("algorithm") == "cpu-gpu-latency-v1")
				{
					ApplyJObject(jObject3["score"] as JObject, new string[9] { "cpuGpu", "scale", "groupWeights", "performanceWeights", "latencyWeights", "consistencyWeights", "performanceReferences", "latencyReferences", "consistencyReferences" });
				}
				else
				{
					ApplyJObject(jObject3["score"] as JObject, new string[8] { "scale", "groupWeights", "performanceWeights", "latencyWeights", "consistencyWeights", "performanceReferences", "latencyReferences", "consistencyReferences" });
				}
				JObject jObject4 = (JObject)jObject3["score"];
				if (IsValidParentModel(jObject4["scale"]) && !jObject4.GetNameModel4().Where((NameModel4 nameModel47) => nameModel47.Name != "scale" && nameModel47.Name != "cpuGpu").Any((NameModel4 nameModel48) => !(nameModel48.Value is JArray source3) || source3.Any((ParentModel parentModel9) => !IsValidParentModel(parentModel9))))
				{
					if (flag)
					{
						JObject jObject = jObject4["cpuGpu"] as JObject;
						ApplyJObject(jObject, new string[3] { "cpuWeights", "gpuWeights", "cpuP99ReferenceMs" });
						if (!IsValidParentModel(jObject["cpuP99ReferenceMs"]) || new string[2] { "cpuWeights", "gpuWeights" }.Any((string value15) => !(jObject[value15] is JArray source2) || source2.Any((ParentModel parentModel10) => !IsValidParentModel(parentModel10))))
						{
							throw new InvalidDataException("Invalid CPU/GPU score values.");
						}
					}
					ParentModel parentModel12 = jObject3["format"];
					if (parentModel12 != null && parentModel12.Type == BoosterX.UI.ObjectMode.String)
					{
						ParentModel parentModel13 = jObject3["algorithm"];
						if (parentModel13 != null && parentModel13.Type == BoosterX.UI.ObjectMode.String)
						{
							ParentModel parentModel14 = jObject3["revision"];
							if (parentModel14 != null && parentModel14.Type == BoosterX.UI.ObjectMode.Integer && jObject3["profiles"] is JArray jArray)
							{
								foreach (ParentModel item in jArray)
								{
									if (item is JObject jObject5)
									{
										ApplyJObject(jObject5, new string[5] { "kind", "enabled", "durationsMs", "minimumFrameSamples", "minimumLatencySamples" });
										ParentModel parentModel15 = jObject5["kind"];
										if (parentModel15 != null && parentModel15.Type == BoosterX.UI.ObjectMode.String)
										{
											ParentModel parentModel16 = jObject5["enabled"];
											if (parentModel16 != null && parentModel16.Type == BoosterX.UI.ObjectMode.Boolean)
											{
												ParentModel parentModel17 = jObject5["minimumFrameSamples"];
												if (parentModel17 != null && parentModel17.Type == BoosterX.UI.ObjectMode.Integer)
												{
													ParentModel parentModel18 = jObject5["minimumLatencySamples"];
													if (parentModel18 != null && parentModel18.Type == BoosterX.UI.ObjectMode.Integer && jObject5["durationsMs"] is JArray source && !source.Any((ParentModel parentModel11) => parentModel11.Type != BoosterX.UI.ObjectMode.Integer))
													{
														continue;
													}
												}
											}
										}
										throw new InvalidDataException("Invalid benchmark profile values.");
									}
									throw new InvalidDataException("Invalid profile object.");
								}
								BenchmarkPolicyDocument benchmarkPolicyDocument = jObject3.Compute3<BenchmarkPolicyDocument>();
								if (benchmarkPolicyDocument == null || benchmarkPolicyDocument.Revision <= 0L || benchmarkPolicyDocument.Validate() != null)
								{
									if (benchmarkPolicyDocument != null)
									{
										obj = benchmarkPolicyDocument.Validate();
										if (obj != null)
										{
											goto IL_051c;
										}
									}
									obj = "Invalid benchmark policy.";
									goto IL_051c;
								}
								return new Int64Handler3(value, text, text2, benchmarkPolicyDocument.Revision);
							}
							throw new InvalidDataException("Invalid benchmark policy revision or profiles.");
						}
					}
					throw new InvalidDataException("Invalid policy identifiers.");
				}
				throw new InvalidDataException("Invalid score values.");
			}
			throw new InvalidDataException("Benchmark policy signature or hash is invalid.");
		}
		throw new InvalidDataException("Benchmark policy exceeds size limit.");
		IL_051c:
		throw new InvalidDataException((string)obj);
	}

	private static JObject ResolveJObject(string value)
	{
		TextReaderJsonTextReader textReaderJsonTextReader = new TextReaderJsonTextReader(new StringReader(value));
		textReaderJsonTextReader.RunActionInt32(32);
		textReaderJsonTextReader.ApplyJsonTextReaderKind3((JsonTextReaderKind3)0);
		using TextReaderJsonTextReader textReaderJsonTextReader2 = textReaderJsonTextReader;
		BoosterXOptionKindManager boosterXOptionKindManager = new BoosterXOptionKindManager();
		boosterXOptionKindManager.ApplyBoosterXOptionKind6((BoosterXOptionKind6)2);
		JObject result = JObject.CreateJsonTextReader(textReaderJsonTextReader2, boosterXOptionKindManager);
		if (textReaderJsonTextReader2.Validate())
		{
			throw new InvalidDataException("Trailing policy content.");
		}
		return result;
	}

	private static void ApplyJObject(JObject jObject, string[] values)
	{
		if (jObject == null || jObject.Count != values.Length || values.Any((string value2) => jObject[value2] == null))
		{
			throw new InvalidDataException("Unknown or missing benchmark policy fields.");
		}
	}

	internal static Int64Handler3 ReadFile(string value)
	{
		FileInfo fileInfo = new FileInfo(value);
		if (fileInfo.Length > 65536L || (fileInfo.Attributes & FileAttributes.ReparsePoint) != 0)
		{
			throw new InvalidDataException("Unsafe benchmark policy file.");
		}
		return Create(File.ReadAllText(value, Encoding.UTF8), null);
	}

	internal static bool IsValidParentModel(ParentModel parentModel)
	{
		BoosterX.UI.ObjectMode type = parentModel.Type;
		if ((uint)(type - 6) <= 1u)
		{
			return true;
		}
		return false;
	}
}
