using System;

namespace PIManagerX.Audio;

public sealed class AudioEffectInfo
{
	public Guid Id { get; set; }

	public string Name { get; set; }

	public bool CanSetState { get; set; }

	public bool Enabled { get; set; }
}
