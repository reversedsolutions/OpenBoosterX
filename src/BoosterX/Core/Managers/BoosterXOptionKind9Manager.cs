using System;
using System.Collections.Generic;
using System.Net.Http;

namespace BoosterX.Core;

internal sealed class BoosterXOptionKind9Manager
{
	private BoosterXOptionKind9 _boosterXOptionKind9;

	private PcBenchmarkOption2 _pcBenchmarkOption2;

	private PcBenchmarkOption _pcBenchmarkOption;

	private TimeSpan? _timeout;

	private HttpCompletionOption _httpCompletionOption;

	private IReadOnlyDictionary<string, string> _readOnlyDictionary;

	internal BoosterXOptionKind9Manager(BoosterXOptionKind9 boosterXOptionKind9, PcBenchmarkOption2 pcBenchmarkOption2, PcBenchmarkOption pcBenchmarkOption = (PcBenchmarkOption)0, TimeSpan? timeout = null, HttpCompletionOption httpCompletionOption = HttpCompletionOption.ResponseContentRead, IReadOnlyDictionary<string, string> map = null)
	{
		CtorInitHelper_1(boosterXOptionKind9, pcBenchmarkOption2, pcBenchmarkOption, timeout, httpCompletionOption, map);
	}

	internal BoosterXOptionKind9 GetBoosterXOptionKind9()
	{
		return _boosterXOptionKind9;
	}

	internal PcBenchmarkOption2 GetPcBenchmarkOption2()
	{
		return _pcBenchmarkOption2;
	}

	internal PcBenchmarkOption GetPcBenchmarkOption()
	{
		return _pcBenchmarkOption;
	}

	internal TimeSpan? GetNullable()
	{
		return _timeout;
	}

	internal HttpCompletionOption GetHttpCompletionOption()
	{
		return _httpCompletionOption;
	}

	internal IReadOnlyDictionary<string, string> GetReadOnlyDictionary()
	{
		return _readOnlyDictionary;
	}

	private void CtorInitHelper_1(BoosterXOptionKind9 boosterXOptionKind9, PcBenchmarkOption2 pcBenchmarkOption2, PcBenchmarkOption pcBenchmarkOption, TimeSpan? timeout, HttpCompletionOption httpCompletionOption, IReadOnlyDictionary<string, string> map)
	{
		_boosterXOptionKind9 = boosterXOptionKind9;
		_pcBenchmarkOption2 = pcBenchmarkOption2;
		_pcBenchmarkOption = pcBenchmarkOption;
		_timeout = timeout;
		_httpCompletionOption = httpCompletionOption;
		_readOnlyDictionary = map;
	}
}
