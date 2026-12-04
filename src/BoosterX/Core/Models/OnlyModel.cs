using System;

namespace BoosterX.Core;

internal sealed class OnlyModel
{
	public string Id { get; set; } = Guid.NewGuid().ToString("N");


	public string Name { get; set; }

	public string Only { get; set; } = "all";


	public TransitionModel Durations { get; set; } = new TransitionModel();

}
