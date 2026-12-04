using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class TitleModel15
{
	private readonly CoreController2 _coreController2;

	private readonly LowMode _lowMode;

	private readonly SourcesKind? _sourcesKind;

	private readonly ReasonKind2? _nullable2;

	public string Id { get; }

	public LocalizedText Title { get; }

	public LocalizedText Value { get; }

	public LocalizedText Detail { get; }

	public IReadOnlyList<LocalizedText> Sources { get; }

	public TitleModel15(string value, LocalizedText localizedText, LocalizedText localizedText2, LocalizedText localizedText3 = null, CoreController2 coreController2 = null, LowMode lowMode = LowMode.Unknown, IReadOnlyList<LocalizedText> items = null, SourcesKind? sourcesKind = null, ReasonKind2? reasonKind2 = null)
	{
		Id = value;
		Title = localizedText;
		Value = localizedText2;
		Detail = localizedText3;
		_coreController2 = coreController2 ?? CoreController2.GetInstance();
		_lowMode = lowMode;
		Sources = items ?? Array.Empty<LocalizedText>();
		_sourcesKind = sourcesKind;
		_nullable2 = reasonKind2;
	}

	public CoreController2 GetCoreController2()
	{
		return _coreController2;
	}

	public LowMode GetLowMode()
	{
		return _lowMode;
	}

	public SourcesKind? GetNullable()
	{
		return _sourcesKind;
	}

	public ReasonKind2? GetNullable2()
	{
		return _nullable2;
	}
}
