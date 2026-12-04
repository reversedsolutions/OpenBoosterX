using System.Collections.Generic;

namespace PIManagerX.Audio;

public sealed class AudioOperationResult
{
	public bool Succeeded => Errors.Count == 0;

	public IList<string> Errors { get; } = new List<string>();

}
