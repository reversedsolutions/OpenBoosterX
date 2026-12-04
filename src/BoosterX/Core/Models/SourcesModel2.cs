using System;
using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class SourcesModel2
{
	private SourcesKind _sourcesKind;

	private SourcesKind _sourcesKind2;

	private SourcesKind _sourcesKind3;

	private SourcesKind _sourcesKind4;

	private ReasonKind2 _reasonKind2;

	private ReasonModel17 _reasonModel17;

	private ReasonModel13 _reasonModel13;

	private ReasonModel20 _reasonModel20;

	private ReasonModel3 _reasonModel3;

	private ReasonModel8 _reasonModel8;

	private DateTimeOffset? _timestamp;

	private DateTimeOffset? _nullable2;

	public IReadOnlyList<ReasonModel11> Sources { get; set; } = Array.Empty<ReasonModel11>();


	public SourcesKind GetSourcesKind()
	{
		return _sourcesKind;
	}

	public void SetSourcesKind(SourcesKind sourcesKind)
	{
		_sourcesKind = sourcesKind;
	}

	public SourcesKind GetSourcesKind2()
	{
		return _sourcesKind2;
	}

	public void SetSourcesKind2(SourcesKind sourcesKind)
	{
		_sourcesKind2 = sourcesKind;
	}

	public SourcesKind GetSourcesKind3()
	{
		return _sourcesKind3;
	}

	public void SetSourcesKind3(SourcesKind sourcesKind)
	{
		_sourcesKind3 = sourcesKind;
	}

	public SourcesKind GetSourcesKind4()
	{
		return _sourcesKind4;
	}

	public void SetSourcesKind4(SourcesKind sourcesKind)
	{
		_sourcesKind4 = sourcesKind;
	}

	public ReasonKind2 GetReasonKind2()
	{
		return _reasonKind2;
	}

	public void SetReasonKind2(ReasonKind2 reasonKind2)
	{
		_reasonKind2 = reasonKind2;
	}

	public ReasonModel17 GetReasonModel17()
	{
		return _reasonModel17;
	}

	public void SetReasonModel17(ReasonModel17 reasonModel17)
	{
		_reasonModel17 = reasonModel17;
	}

	public ReasonModel13 GetReasonModel13()
	{
		return _reasonModel13;
	}

	public void SetReasonModel13(ReasonModel13 reasonModel13)
	{
		_reasonModel13 = reasonModel13;
	}

	public ReasonModel20 GetReasonModel20()
	{
		return _reasonModel20;
	}

	public void SetReasonModel20(ReasonModel20 reasonModel20)
	{
		_reasonModel20 = reasonModel20;
	}

	public ReasonModel3 GetReasonModel3()
	{
		return _reasonModel3;
	}

	public void SetReasonModel3(ReasonModel3 reasonModel3)
	{
		_reasonModel3 = reasonModel3;
	}

	public ReasonModel8 GetReasonModel8()
	{
		return _reasonModel8;
	}

	public void SetReasonModel8(ReasonModel8 reasonModel8)
	{
		_reasonModel8 = reasonModel8;
	}

	public DateTimeOffset? GetNullable()
	{
		return _timestamp;
	}

	public void SetDateTimeOffset(DateTimeOffset? timestamp)
	{
		_timestamp = timestamp;
	}

	public DateTimeOffset? GetNullable2()
	{
		return _nullable2;
	}

	public void SetDateTimeOffset2(DateTimeOffset? timestamp)
	{
		_nullable2 = timestamp;
	}
}
