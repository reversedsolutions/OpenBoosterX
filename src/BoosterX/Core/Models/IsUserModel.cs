using System.Collections.Generic;

namespace BoosterX.Core;

internal sealed class IsUserModel
{
	public bool IsUser { get; set; }

	public bool IsSystemMessage { get; set; }

	public string Message { get; set; } = string.Empty;


	public string Reasoning { get; set; } = string.Empty;


	public string ImageData { get; set; } = string.Empty;


	public List<IsEditableDto> Tweaks { get; set; } = new List<IsEditableDto>();

}
